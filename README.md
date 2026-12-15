# VetKlinik Yönetim Sistemi (ASP.NET Core MVC + REST API + MCP)

Sakarya Üniversitesi Web Programlama dersi kapsamında geliştirilmiş; rol tabanlı yetkilendirme, IDOR koruması, randevu çakışma kontrolü, RESTful API ve Yapay Zeka Model Context Protocol (MCP) entegrasyonuna sahip veteriner klinik yönetim uygulaması.

## Kullanılan Teknolojiler
- **Backend:** ASP.NET Core MVC (.NET), Entity Framework Core, SQL Server
- **Kimlik Doğrulama & Yetkilendirme:** ASP.NET Core Identity (`Admin`, `Veteriner`, `Uye` rolleri)
- **API & Yapay Zeka Entegrasyonu:** RESTful API (`ClinicApiController`), Model Context Protocol (`VetClinicMcpTools`)

## Varsayılan Test Hesapları (Şifre: `sau`)
- **Admin:** `b241200370@sakarya.edu.tr`
- **Veteriner Hekim 1:** `vet1@sakarya.edu.tr`
- **Veteriner Hekim 2:** `vet2@sakarya.edu.tr`
- **Üye 1:** `uye@sakarya.edu.tr`
- **Üye 2:** `uye2@sakarya.edu.tr`

## Sistem Mimarisi ve Güvenlik Özellikleri
- **Tam CRUD & IDOR Koruması:** Admin, Veteriner ve Üye rolleri için tüm varlıklarda CRUD işlemleri uygulanmıştır. Üye işlemlerinde (`EditPet`, `DeletePet`, `CancelAppointment`) `OwnerId` doğrulaması yapılarak başka kullanıcıların kayıtlarına erişim engellenmiştir.
- **Randevu Çakışma Kontrolü:** Aynı veteriner hekimin aynı tarih ve saat aralığına çift randevu alması servis katmanında (`ClinicService`) engellenir.
- **REST API & LINQ Sorguları:** `ClinicApiController` üzerinden LINQ filtrelemeli API uç noktaları sunulmaktadır.
- **MCP Yetkilendirme & Veri İzolasyonu:** `/mcp` uç noktası `.RequireAuthorization()` ile korunur; `VetClinicMcpTools` araçları `IHttpContextAccessor` üzerinden giriş yapan kullanıcının rolüne göre veri izolasyonu sağlar.
