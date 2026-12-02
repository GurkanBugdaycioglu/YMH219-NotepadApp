## Proje Hakkında
Nesne Tabanlı Programlama (YMH 219) dersi kapsamında C# ve Windows Forms kullanılarak geliştirilmiş; notların oluşturulmasını, düzenlenmesini, kategorize edilmesini ve `System.Text.Json` ile yerel disk üzerinde kalıcı olarak saklanmasını sağlayan masaüstü not defteri uygulamasıdır.

## Kullanılan Teknolojiler
- C# / .NET 8.0
- Windows Forms
- `System.IO` (`StreamReader`, `StreamWriter`, `File`)
- `System.Text.Json` (JSON serileştirme ve geri yükleme)
- Visual Studio 2022

## Kurulum ve Çalıştırma Adımları
1. Depoyu klonlayın:
   ```bash
   git clone https://github.com/GurkanBugdaycioglu/YMH219-NotepadApp.git
2. YMH219-NotepadApp.sln dosyasını Visual Studio ile açın.
3. Projeyi F5 ile derleyip çalıştırın. Uygulama ilk açılışta Data/notes.json dosyasını otomatik oluşturur ve sonraki açılışlarda mevcut kayıtları geri yükler.

## Ekran Görüntüleri
| Uygulama Açıldığında | Not Kaydedip txt dosyası olarak çıkarttığında |
| :---: | :---: |
| ![Uygulama Açıldığında](Screenshots/1.PNG) | ![Not Kaydedip txt dosyası olarak çıkarttığında](Screenshots/2.PNG) |

## Geliştirici Bilgileri
- **Adı Soyadı:** Gürkan Buğdaycıoğlu
- **Öğrenci Numarası:** 200541048