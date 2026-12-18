# VetKlinik — Veteriner Klinik Yönetim ve Randevu Sistemi

## 1. Proje Hakkında
**VetKlinik**, evcil hayvan sahiplerinin veteriner kliniklerinden kolayca randevu alabilmesini, veteriner hekimlerin kendilerine atanan randevuları yönetebilmesini ve klinik yöneticilerinin (Admin) sistemdeki tüm klinik, hizmet, hekim ve kullanıcı süreçlerini tek merkezden kontrol edebilmesini sağlayan web tabanlı bir yönetim ve randevu sistemidir.

## 2. Kullanılan Teknolojiler
- **Backend:** ASP.NET Core MVC (.NET)
- **Veritabanı & ORM:** SQLite, Entity Framework Core (Code-First & Migrations)
- **Kimlik Doğrulama & Yetkilendirme:** ASP.NET Core Identity (Rol Tabanlı Erişim Kontrolü)
- **API & Entegrasyon:** RESTful Web API, Model Context Protocol (MCP) Server (`ModelContextProtocol.AspNetCore`)
- **Frontend:** Razor Views, Bootstrap 5, Bootstrap Icons, özel Frutiger Aero (Glassmorphism) CSS teması

## 3. Sistem Rolleri ve Özellikler

### Admin
- **Klinik Yönetimi:** Klinik ekleme, düzenleme, silme ve çalışma saatlerini (açılış/kapanış) belirleme.
- **Hizmet Yönetimi:** Kliniklere bağlı muayene, aşı ve bakım hizmetlerini (süre ve ücret bilgisiyle) yönetme.
- **Veteriner Yönetimi:** Veteriner hekim ekleme, uzmanlık alanı tanımlama ve haftalık müsaitlik saatlerini belirleme.
- **Kullanıcı & Hekim Atama:** Sisteme kayıtlı kullanıcı hesaplarını ilgili veteriner hekimlerle eşleştirme ve otomatik olarak `Veteriner` rolü atama.
- **Randevu Yönetimi:** Sistemdeki tüm randevuları görüntüleme, onaylama, tamamlama veya iptal etme.

### Veteriner
- Yalnızca kendi hesabına bağlı hekime alınmış randevuları görüntüleme.
- Bekleyen randevuları **Onaylama**, onaylananları **Tamamlama** veya gerektiğinde **İptal Etme**.

### Üye (Kullanıcı)
- Kendi evcil hayvanlarını sisteme ekleme, düzenleme ve listeleme.
- Klinik, hizmet, veteriner ve tarih/saat seçerek çakışma kontrolüne tabi **Randevu Alma**.
- Kendi randevularının durumunu (Bekliyor, Onaylandı, Tamamlandı, İptal Edildi) takip etme ve iptal etme.

## 4. İş Kuralları ve Doğrulamalar
- Geçmiş tarih ve saatlere randevu alınması engellenir.
- Seçilen randevu saati, kliniğin çalışma saatleri ve veteriner hekimin ilgili gündeki müsaitlik aralığı ile karşılaştırılır.
- Aynı veteriner hekim için aynı tarih ve saat aralığında çakışan randevu oluşturulması engellenir.

## 5. REST API ve MCP Sunucusu
Sistem, verilerini dış uygulamalara ve yapay zekâ istemcilerine açmak amacıyla hem REST API hem de MCP (Model Context Protocol) sunucusu barındırır:

### REST API Uç Noktaları
- `GET /api/clinics` — Tüm klinikleri listeler.
- `GET /api/services?clinicId={id}` — Hizmetleri (isteğe bağlı klinik filtresiyle) listeler.
- `GET /api/veterinerler?clinicId={id}` — Veteriner hekimleri ve müsaitlik saatlerini listeler.
- `GET /api/randevular?date={yyyy-MM-dd}&veterinerId={id}` — Randevuları filtreli olarak listeler.

### MCP Sunucusu (`/mcp`)
Streamable HTTP üzerinden çalışan MCP sunucusu aşağıdaki araçları (tools) sunar ve MCP Inspector ile test edilmiştir:
- `KlinikleriListele`
- `HizmetleriListele`
- `VeterinerleriListele`
- `RandevulariListele`

## 6. Kurulum ve Çalıştırma
1. Depoyu bilgisayarınıza klonlayın:
   ```bash
   git clone [https://github.com/IMrPanda/WebProgVetKlinik.git](https://github.com/IMrPanda/WebProgVetKlinik.git)
