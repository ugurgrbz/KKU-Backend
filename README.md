# KKÜ BUL - Sunucu API (Backend)

[cite_start]Bu proje, Kırıkkale Üniversitesi öğrencileri için geliştirilen "KKÜ BUL" mobil uygulamasının sunucu (backend) tarafını oluşturmaktadır[cite: 49, 84]. [cite_start]Mobil uygulamadan gelen tüm veri istekleri bu katman üzerinden güvenli ve kontrollü bir şekilde yönetilir[cite: 84].

## 🛠 Kullanılan Teknolojiler
* [cite_start]**Çerçeve (Framework):** ASP.NET Core Web API [cite: 62]
* [cite_start]**Veritabanı:** SQLite [cite: 65]
* [cite_start]**Veri İletişimi:** REST Mimarisi, JSON formatı (HTTP istekleri) [cite: 64]

## ⚙️ Sistem Mimarisi ve İşlevler
* [cite_start]**API Yönetimi:** Mobil uygulamadan gelen tüm istemci taleplerini karşılar ve işler[cite: 84].
* [cite_start]**Veritabanı İşlemleri:** Kullanıcı bilgileri, eşya kayıtları ve talepler hafif ve hızlı bir çözüm olan SQLite veritabanında saklanır[cite: 65, 66].
* [cite_start]**Dosya (Medya) Yönetimi:** Performans ve depolama verimliliği sağlamak amacıyla, kullanıcıların yüklediği fotoğraflar veritabanında değil, sunucu tarafında dosya sistemi üzerinde tutulur[cite: 67, 68]. [cite_start]Veritabanında yalnızca fotoğrafların dosya yolu (URL) saklanır[cite: 68].
* [cite_start]**Güvenlik ve Kontrol:** Mobil uygulama ile veritabanı arasında doğrudan bir bağlantı bulunmaz; tüm veri işlemleri sunucu katmanı üzerinden yapılarak sistemin kontrol edilebilirliği artırılmıştır[cite: 88, 89].
