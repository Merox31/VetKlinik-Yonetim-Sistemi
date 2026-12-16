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
```

## 3. REST API Uç Noktaları ve Örnek İstek/Cevap
`ClinicApiController` üzerinden LINQ filtrelemeli RESTful servisler sunulmaktadır.

- `GET /api/clinic/veterinarians` — Tüm veteriner hekimleri, uzmanlık alanlarını ve verdikleri hizmetleri listeler.
- `GET /api/clinic/services` — Klinik hizmetlerini, sürelerini ve ücretlerini getirir.
- `GET /api/clinic/appointments?date=2026-12-18` — Belirtilen tarihteki randevuları filtreler.

**Örnek İstek:**
```http
GET /api/clinic/veterinarians HTTP/1.1
Host: localhost:7230
Accept: application/json
```

**Örnek Cevap (`200 OK`):**
```json
[
  {
    "id": 1,
    "fullName": "Dr. Ahmet Yılmaz",
    "specialty": "Küçük Hayvan & İç Hastalıkları",
    "clinicName": "Sakarya Pati Veteriner Kliniği",
    "services": [
      "Genel Muayene",
      "Aşı Uygulaması",
      "Diş Temizliği"
    ]
  },
  {
    "id": 2,
    "fullName": "Dr. Zeynep Kaya",
    "specialty": "Cerrahi & Egzotik Hayvan",
    "clinicName": "Sakarya Pati Veteriner Kliniği",
    "services": [
      "Genel Muayene",
      "Kısırlaştırma Operasyonu"
    ]
  }
]
```

### REST API Ekran Görüntüsü
<img width="1916" height="924" alt="image" src="https://github.com/user-attachments/assets/c0ba5522-58a2-4ee0-ac92-70337ca2b049" />

## 4. MCP (Model Context Protocol) Araçları
`/mcp` uç noktası `.RequireAuthorization()` ile korunmakta olup `VetClinicMcpTools` sınıfı üzerinden giriş yapan kullanıcının rolüne göre veri izolasyonu sağlar:
- `GetMyPets`: Giriş yapan üyenin kendi evcil hayvanlarını listeler.
- `GetMyAppointments`: Kullanıcının rolüne göre (Üye, Veteriner veya Admin) yetkili olduğu randevuları getirir.
- `GetAvailableVeterinarians`: Klinikteki aktif veteriner hekimleri ve hizmetleri sorgular.

### MCP İstemci Çağrısı Ekran Görüntüsü
<img width="366" height="832" alt="image" src="https://github.com/user-attachments/assets/f6665454-ef97-4d86-9a1b-7705a429ef14" />
## 5. Uygulama Ekran Görüntüleri
<img width="1882" height="988" alt="image" src="https://github.com/user-attachments/assets/a59a6503-8756-477e-85c9-ed1f205dfd9f" />
<img width="1893" height="985" alt="image" src="https://github.com/user-attachments/assets/f2f511db-1b43-4672-90e2-80a3325ffdd6" />
<img width="1879" height="987" alt="image" src="https://github.com/user-attachments/assets/d3d80804-0503-404d-82f1-6763a0a4e303" />
### Git Commit Geçmişi
<img width="1919" height="616" alt="image" src="https://github.com/user-attachments/assets/95303b30-b8c3-4b1c-baf5-15d75fc0e551" />






