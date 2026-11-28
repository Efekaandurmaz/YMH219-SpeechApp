using System.Speech.Recognition;
using System.Speech.Synthesis;

namespace SpeechApp;

public class SpeechForm : Form
{
    private readonly RichTextBox _txtTts, _txtStt;
    private readonly Button _btnSpeak, _btnPause, _btnStopSpeak;
    private readonly Button _btnListen, _btnStopListen;
    private readonly ComboBox _cmbVoice;
    private readonly TrackBar _trkRate;
    private readonly Label _lblStatus, _lblRecognizer;

    private SpeechSynthesizer? _synth;
    private SpeechRecognitionEngine? _recognizer;
    private bool _isSpeaking, _isPaused, _isListening;

    public SpeechForm()
    {
        Text = "Speech-to-Text / Text-to-Speech";
        ClientSize = new Size(780, 540);
        StartPosition = FormStartPosition.CenterScreen;

        _lblStatus = new Label { AutoSize = true, Location = new Point(10, 12), Font = new Font("Segoe UI", 12, FontStyle.Bold) };
        _lblRecognizer = new Label { AutoSize = true, Location = new Point(400, 16) };

        // ---- Text-to-Speech bölümü ----
        var gbTts = new GroupBox { Text = "Metni sese çevir (Text-to-Speech)", Location = new Point(10, 45), Size = new Size(370, 480) };
        _txtTts = new RichTextBox { Location = new Point(10, 25), Size = new Size(350, 300), Text = "Merhaba, bu bir deneme metnidir." };
        gbTts.Controls.Add(_txtTts);

        gbTts.Controls.Add(new Label { Text = "Ses:", AutoSize = true, Location = new Point(10, 343) });
        _cmbVoice = new ComboBox { Location = new Point(55, 339), Width = 300, DropDownStyle = ComboBoxStyle.DropDownList };
        gbTts.Controls.Add(_cmbVoice);

        gbTts.Controls.Add(new Label { Text = "Hız:", AutoSize = true, Location = new Point(10, 383) });
        _trkRate = new TrackBar { Location = new Point(55, 375), Width = 300, Minimum = -5, Maximum = 5, Value = 0 };
        gbTts.Controls.Add(_trkRate);

        _btnSpeak = CreateButton(gbTts, "Başlat", 10, 425, 85, (s, e) => Speak());
        _btnPause = CreateButton(gbTts, "Duraklat", 100, 425, 85, (s, e) => TogglePause());
        _btnStopSpeak = CreateButton(gbTts, "Durdur", 190, 425, 85, (s, e) => StopSpeaking());
        CreateButton(gbTts, "Temizle", 280, 425, 80, (s, e) => _txtTts.Clear());

        // ---- Speech-to-Text bölümü ----
        var gbStt = new GroupBox { Text = "Konuşmayı yazıya çevir (Speech-to-Text)", Location = new Point(395, 45), Size = new Size(375, 480) };
        _txtStt = new RichTextBox { Location = new Point(10, 25), Size = new Size(355, 340) };
        gbStt.Controls.Add(_txtStt);

        _btnListen = CreateButton(gbStt, "Dinlemeyi Başlat", 10, 385, 170, (s, e) => StartListening());
        _btnStopListen = CreateButton(gbStt, "Dinlemeyi Durdur", 190, 385, 170, (s, e) => StopListening());
        CreateButton(gbStt, "Temizle", 10, 425, 170, (s, e) => _txtStt.Clear());
        CreateButton(gbStt, "Kaydet (.txt)", 190, 425, 170, (s, e) => SaveText());

        Controls.AddRange(new Control[] { _lblStatus, _lblRecognizer, gbTts, gbStt });

        InitSynthesizer();
        UpdateUi();
    }

    private static Button CreateButton(Control parent, string text, int x, int y, int w, EventHandler onClick)
    {
        var btn = new Button { Text = text, Location = new Point(x, y), Size = new Size(w, 32) };
        btn.Click += onClick;
        parent.Controls.Add(btn);
        return btn;
    }

    // ---------- Text-to-Speech ----------

    private void InitSynthesizer()
    {
        try
        {
            _synth = new SpeechSynthesizer();
            _synth.SpeakCompleted += (s, e) => BeginInvoke(new Action(() =>
            {
                if (e.Error != null)
                    MessageBox.Show("Okuma sırasında hata oluştu: " + e.Error.Message, "Hata");
                if (!e.Cancelled)
                {
                    _isSpeaking = false;
                    _isPaused = false;
                    UpdateUi();
                }
            }));

            var voices = _synth.GetInstalledVoices().Where(v => v.Enabled).ToList();
            foreach (var v in voices) _cmbVoice.Items.Add(v.VoiceInfo.Name);

            if (_cmbVoice.Items.Count == 0)
            {
                MessageBox.Show("Bilgisayarda yüklü bir ses bulunamadı.", "Uyarı");
                return;
            }

            var turkish = voices.FirstOrDefault(v => v.VoiceInfo.Culture.Name.StartsWith("tr", StringComparison.OrdinalIgnoreCase));
            _cmbVoice.SelectedItem = turkish?.VoiceInfo.Name ?? _cmbVoice.Items[0];
        }
        catch (Exception ex)
        {
            _synth = null;
            MessageBox.Show("Ses sentezleyici başlatılamadı: " + ex.Message, "Hata");
        }
    }

    private void Speak()
    {
        if (_synth == null || _cmbVoice.SelectedItem == null)
        {
            MessageBox.Show("Kullanılabilir bir ses yok.", "Hata");
            return;
        }

        string text = _txtTts.Text.Trim();
        if (text == "")
        {
            MessageBox.Show("Okutulacak bir metin yazın.", "Uyarı");
            return;
        }

        try
        {
            if (_isListening) StopListening();   // mikrofon, okunan sesi dinlemesin

            _synth.SelectVoice(_cmbVoice.SelectedItem.ToString()!);
            _synth.Rate = _trkRate.Value;
            _synth.SpeakAsyncCancelAll();
            _isSpeaking = true;
            _isPaused = false;
            _synth.SpeakAsync(text);
            UpdateUi();
        }
        catch (Exception ex)
        {
            _isSpeaking = false;
            UpdateUi();
            MessageBox.Show("Metin okutulamadı: " + ex.Message, "Hata");
        }
    }

    private void TogglePause()
    {
        if (_synth == null || !_isSpeaking) return;

        if (_isPaused) _synth.Resume();
        else _synth.Pause();

        _isPaused = !_isPaused;
        UpdateUi();
    }

    private void StopSpeaking()
    {
        if (_synth == null) return;

        if (_isPaused) _synth.Resume();   // duraklatılmışken iptal takılmasın
        _synth.SpeakAsyncCancelAll();
        _isSpeaking = false;
        _isPaused = false;
        UpdateUi();
    }

    // ---------- Speech-to-Text ----------

    private void StartListening()
    {
        SpeechRecognitionEngine? engine = null;
        try
        {
            if (_recognizer == null)
            {
                var recognizers = SpeechRecognitionEngine.InstalledRecognizers();
                var info = recognizers.FirstOrDefault(r => r.Culture.Name.StartsWith("tr", StringComparison.OrdinalIgnoreCase))
                           ?? recognizers.FirstOrDefault();

                if (info == null)
                {
                    MessageBox.Show(
                        "Bilgisayarda konuşma tanıma motoru bulunamadı.\n" +
                        "Ayarlar > Zaman ve dil > Konuşma bölümünden bir dil ve konuşma tanıma desteği ekleyin.",
                        "Konuşma tanıma yok");
                    return;
                }

                engine = new SpeechRecognitionEngine(info);
                engine.LoadGrammar(new DictationGrammar());
                engine.SetInputToDefaultAudioDevice();   // mikrofon yoksa hata verir
                engine.SpeechRecognized += OnSpeechRecognized;
                _recognizer = engine;
                _lblRecognizer.Text = "Tanıma dili: " + info.Culture.DisplayName;
            }

            _recognizer.RecognizeAsync(RecognizeMode.Multiple);
            _isListening = true;
            UpdateUi();
        }
        catch (Exception ex)
        {
            if (engine != null)
            {
                engine.Dispose();
                _recognizer = null;
            }
            _isListening = false;
            UpdateUi();
            MessageBox.Show(
                "Mikrofon veya konuşma servisine erişilemedi.\n" +
                "Mikrofonun takılı olduğunu ve Windows'ta mikrofon iznini kontrol edin.\n\nAyrıntı: " + ex.Message,
                "Mikrofon hatası");
        }
    }

    private void StopListening()
    {
        _recognizer?.RecognizeAsyncCancel();
        _isListening = false;
        UpdateUi();
    }

    private void OnSpeechRecognized(object? sender, SpeechRecognizedEventArgs e)
    {
        string text = e.Result.Text;
        // Tanıma arka plan iş parçacığında olur, arayüze BeginInvoke ile geçilir
        BeginInvoke(new Action(() =>
            _txtStt.AppendText($"[{DateTime.Now:HH:mm:ss}] {text}{Environment.NewLine}")));
    }

    private void SaveText()
    {
        if (_txtStt.TextLength == 0)
        {
            MessageBox.Show("Kaydedilecek metin yok.", "Bilgi");
            return;
        }

        using var dlg = new SaveFileDialog
        {
            Filter = "Metin dosyası (*.txt)|*.txt",
            FileName = $"konusma_{DateTime.Now:yyyyMMdd_HHmmss}.txt"
        };
        if (dlg.ShowDialog() != DialogResult.OK) return;

        try
        {
            File.WriteAllText(dlg.FileName, _txtStt.Text, System.Text.Encoding.UTF8);
            MessageBox.Show("Metin dosyaya kaydedildi.", "Bilgi");
        }
        catch (Exception ex)
        {
            MessageBox.Show("Dosya kaydedilemedi: " + ex.Message, "Hata");
        }
    }

    // ---------- Arayüz durumu ----------

    private void UpdateUi()
    {
        _btnSpeak.Enabled = !_isSpeaking;
        _btnPause.Enabled = _isSpeaking;
        _btnPause.Text = _isPaused ? "Devam Et" : "Duraklat";
        _btnStopSpeak.Enabled = _isSpeaking;
        _btnListen.Enabled = !_isListening && !_isSpeaking;
        _btnStopListen.Enabled = _isListening;

        if (_isListening)
        {
            _lblStatus.Text = "● MİKROFON DİNLENİYOR";
            _lblStatus.ForeColor = Color.Green;
        }
        else if (_isPaused)
        {
            _lblStatus.Text = "● OKUMA DURAKLATILDI";
            _lblStatus.ForeColor = Color.DarkOrange;
        }
        else if (_isSpeaking)
        {
            _lblStatus.Text = "● METİN OKUNUYOR";
            _lblStatus.ForeColor = Color.RoyalBlue;
        }
        else
        {
            _lblStatus.Text = "● BOŞTA";
            _lblStatus.ForeColor = Color.Gray;
        }
    }

    protected override void OnFormClosing(FormClosingEventArgs e)
    {
        _synth?.SpeakAsyncCancelAll();
        _synth?.Dispose();
        _recognizer?.RecognizeAsyncCancel();
        _recognizer?.Dispose();
        base.OnFormClosing(e);
    }
}