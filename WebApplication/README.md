# VetKlinik Yönetim Sistemi (ASP.NET Core MVC + REST API + MCP)

Sakarya Üniversitesi Web Programlama dersi kapsamında geliştirilmiş, rol tabanlı yetkilendirme ve Yapay Zeka Model Context Protocol (MCP) entegrasyonuna sahip veteriner klinik yönetim uygulaması.

## Kullanılan Teknolojiler
- **Backend:** ASP.NET Core MVC (.NET), Entity Framework Core, SQL Server
- **Kimlik Doğrulama & Yetkilendirme:** ASP.NET Core Identity (Rol bazlı erişim: `Admin`, `Veteriner`, `Uye`)
- **API & Yapay Zeka Entegrasyonu:** RESTful API (`ClinicApiController`), Model Context Protocol (`VetClinicMcpTools`)

## Varsayılan Test Hesapları (Şifre: `sau`)
- **Admin:** `b241200370@sakarya.edu.tr`
- **Veteriner Hekim 1:** `vet1@sakarya.edu.tr`
- **Veteriner Hekim 2:** `vet2@sakarya.edu.tr`
- **Üye 1:** `uye@sakarya.edu.tr`
- **Üye 2:** `uye2@sakarya.edu.tr`

## Güvenlik ve Mimari Özellikler
- **Tam CRUD & IDOR Koruması:** Tüm varlıklar için CRUD işlemleri uygulanmış; üye işlemlerinde `OwnerId` doğrulaması ile yetkisiz kayıt erişimi engellenmiştir.
- **Randevu Çakışma Kontrolü:** Aynı veteriner hekimin aynı tarih ve saat aralığına çift randevu alması servis katmanında engellenir.
- **MCP Yetkilendirme & Veri İzolasyonu:** `/mcp` uç noktası `.RequireAuthorization()` ile korunur; MCP araçları `IHttpContextAccessor` üzerinden kullanıcı rolüne göre veri filtrelemesi yapar.