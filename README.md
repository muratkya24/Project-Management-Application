# ProjePilot: Proje ve görev yönetimi (okul projesi)

Ocak 2025'te okul projesi olarak yazdığım masaüstü uygulaması. Kullanıcı kayıt olup giriş yapıyor, projeler ve görevler tanımlıyor, görevleri çalışanlara atıyor ve başlangıç ile bitiş tarihlerini takip ediyor.

## Teknoloji

- C#, Windows Forms, .NET Framework 4.8
- MySQL / MariaDB (MySql.Data)

## Çalıştırma

1. `ProjcetLock/SQL/projectLock.sql` dosyasını MySQL ya da MariaDB'de çalıştırıp `vtys` veritabanını oluşturun.
2. Veritabanı şifresini ortam değişkeni olarak verin: `PROJEPILOT_DB_PASSWORD`. Gerekirse `PROJEPILOT_DB_SERVER` (varsayılan `localhost`), `PROJEPILOT_DB_NAME` (`vtys`) ve `PROJEPILOT_DB_USER` (`root`) da değiştirilebilir.
3. `ProjcetLock/ProjcetLock.sln` dosyasını Visual Studio ile açın. NuGet paketleri ilk derlemede otomatik indirilir.
