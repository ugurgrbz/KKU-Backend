KKÜ BUL - API Servisi (Backend)
Bu depo, KKÜ BUL mobil uygulamasının tüm veri trafiğini ve iş mantığını yöneten merkezi sunucu katmanıdır. Sistem, modern bir istemci-sunucu mimarisi üzerine inşa edilmiştir.

🚀 Teknik Altyapı:

Çerçeve: ASP.NET Core Web API.

Veritabanı: Veri depolama işlemleri için hafif ve performanslı SQLite tercih edilmiştir.

Medya Yönetimi: Fotoğraflar sunucu tarafındaki dosya sisteminde tutulmakta, veritabanında ise sadece erişim yolları (URL) saklanmaktadır.

Haberleşme: Mobil uygulama ile iletişim, REST mimarisi ve JSON formatı kullanılarak sağlanmaktadır.

🐋 Docker ve Deployment:

Konteynırlaştırma: Uygulama ve veritabanı bağımlılıkları Docker kullanılarak izole edilmiştir.

VPS Dağıtımı: Sistem, Hetzner VPS sunucusu üzerinde Docker konteynırları aracılığıyla 7/24 aktif olarak çalışmaktadır.

Erişilebilirlik: API katmanı, mobil uygulamanın dünyanın her yerinden gerçek zamanlı veri çekebilmesine imkan tanır.

⚙️ Sistem Güvenliği:

Mobil uygulama ile veritabanı arasında doğrudan bir bağlantı bulunmamaktadır.

Tüm veri işlemleri sunucu katmanı üzerinden gerçekleştirilerek veri bütünlüğü ve kontrol edilebilirliği sağlanmıştır.
