# YMH219-NotepadApp

Nesne Tabanlı Programlama (YMH219) dersi kapsamında geliştirilen, notları JSON dosyasına serileştirerek kalıcı saklayan Windows Forms not defteri uygulaması.

## Kullanılan Teknolojiler
- C# / .NET 10
- Windows Forms
- System.Text.Json (serileştirme)
- Visual Studio 2026

## Kurulum ve Çalıştırma
1. `git clone https://github.com/Aylin-akagndz/YMH219-NotepadApp.git`
2. `YMH219-NotepadApp.slnx` dosyasını Visual Studio ile açın.
3. Yeşil ▶ düğmesi ile çalıştırın.

## Temel Özellikler
- Başlık ve içerikle not ekleme, listeleme, düzenleme, silme
- Notlar `List<Note>` koleksiyonunda tutulur ve JSON olarak serileştirilir
- Uygulama açılışında notlar otomatik yüklenir
- Seçili not .txt olarak dışa aktarılır
- Her notun oluşturma ve son düzenleme tarihi tutulur
- Bozuk veya okunamayan dosya durumunda hata mesajı verilir, dosya yedeklenir
- Başlık/içeriğe göre arama ve her işlemden sonra otomatik kaydetme

## Sınıf Yapısı
- `Note`: not verisi (başlık, içerik, tarihler)
- `NoteStorage`: JSON okuma/yazma, .txt dışa aktarma
- `Form1`: arayüz ve olaylar

## Ekran Görüntüleri
![Tek not kaldığında liste](screenshots/not1.png)
![İki notlu liste ve düzenleme](screenshots/not2.png)

## Bilinen Sınırlamalar
- Kategori/etiket desteği yok
- Zengin metin biçimlendirme yok

## Öğrenci
Aylin Akagündüz — 250541011