# VetKlinik Yönetim Sistemi (ASP.NET Core MVC + REST API + MCP)

- **Öğrenci Numarası / Adı Soyadı:** b241200370 - Efe Meriç Güler
- **Ders Grubu:** Web Programlama A Grubu
- **GitHub Bağlantısı:** https://github.com/Merox31/VetKlinik-Yonetim-Sistemi

## 1. Proje Tanıtımı
Sakarya Üniversitesi Web Programlama dersi kapsamında geliştirilmiş; rol tabanlı yetkilendirme, IDOR koruması, randevu çakışma kontrolü, RESTful API ve Yapay Zeka Model Context Protocol (MCP) entegrasyonuna sahip veteriner klinik yönetim uygulamasıdır.

### Kullanılan Teknolojiler
- **Backend:** ASP.NET Core MVC (.NET), Entity Framework Core, SQL Server
- **Kimlik Doğrulama & Yetkilendirme:** ASP.NET Core Identity (`Admin`, `Veteriner`, `Uye` rolleri)
- **API & Yapay Zeka Entegrasyonu:** RESTful API (`ClinicApiController`), Model Context Protocol (`VetClinicMcpTools`)

### Varsayılan Test Hesapları (Şifre: `sau`)
- **Admin:** `b241200370@sakarya.edu.tr`
- **Veteriner Hekim 1:** `vet1@sakarya.edu.tr`
- **Veteriner Hekim 2:** `vet2@sakarya.edu.tr`
- **Üye 1:** `uye@sakarya.edu.tr`
- **Üye 2:** `uye2@sakarya.edu.tr`

## 2. Veritabanı Modeli (ER Diyagramı)

```mermaid
erDiagram
    ApplicationUser ||--o{ Pet : "sahip olur"
    ApplicationUser ||--o| Veterinarian : "hesabi"
    Clinic ||--o{ Veterinarian : "calistirir"
    Clinic ||--o{ ServiceItem : "sunar"
    Veterinarian ||--o{ VeterinarianSchedule : "calisma saati"
    Veterinarian ||--o{ Appointment : "bakar"
    Pet ||--o{ Appointment : "randevu alir"
    Pet ||--o{ VaccinationRecord : "asi kaydi"
    ServiceItem ||--o{ Appointment : "hizmet turu"
