# YMH219-SpeechApp

Metni sesli okutan (Text-to-Speech) ve mikrofondan alınan konuşmayı yazıya çeviren (Speech-to-Text) bir Windows Forms uygulaması. Nesne Tabanlı Programlama (YMH 219) dersi uygulama ödevidir.

**Öğrenci:** EfeKaan Durmaz - 2500541106

## Kullanılan Teknolojiler
- C#
- .NET (Windows Forms)
- NuGet paketi: `System.Speech` (`SpeechSynthesizer` ve `SpeechRecognitionEngine`)

## Kurulum ve Çalıştırma
1. Depoyu klonlayın: `git clone https://github.com/Efekaandurmaz/YMH219-SpeechApp.git`
2. `.slnx` dosyasını Visual Studio ile açın. NuGet paketi otomatik geri yüklenir.
3. **F5** ile çalıştırın.

## Temel Özellikler
### Text-to-Speech
- Metin kutusundaki yazıyı sesli okutma
- Başlat, Duraklat / Devam Et, Durdur ve Temizle işlevleri
- Yüklü seslerden seçim (Türkçe ses varsa otomatik seçilir)
- Konuşma hızı ayarı

### Speech-to-Text
- Mikrofondan alınan konuşmanın metne çevrilmesi
- Her sonucun zaman damgasıyla listelenmesi
- Metni `.txt` dosyasına kaydetme
- Temizle işlevi

### Genel
- Hangi işlemin aktif olduğunu gösteren durum göstergesi (Boşta / Okunuyor / Duraklatıldı / Dinleniyor)
- Mikrofon veya konuşma tanıma motoru bulunamazsa anlaşılır hata mesajı (uygulama kapanmaz)

## Ekran Görüntüleri
Metin okuma:

![Metin okuma](screenshots/metin-okuma.png)

Konuşma tanıma:

![Konuşma tanıma](screenshots/konusma-tanima.png)

## Bilinen Sınırlamalar
- Konuşma tanıma, bilgisayarda yüklü tanıma motoruna bağlıdır. Test edilen bilgisayarda yalnızca İngilizce (ABD) motoru bulunduğu için tanıma İngilizce çalışmaktadır.
- Metin okuma Türkçe ses ile çalışır (Microsoft Tolga).
- Mikrofon yoksa veya erişim izni kapalıysa dinleme başlatılamaz.
- Yalnızca Windows'ta çalışır.
