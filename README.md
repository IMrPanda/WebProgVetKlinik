# Veteriner Kliniği Randevu ve Hasta Takip Sistemi

Öğrenci No: B241210076
Ad Soyad: Sinan ULUSINAN
Ders Grubu: 2A
GitHub Bağlantısı: https://github.com/IMrPanda/WebProgVetKlinik

## Proje Hakkında
2026-2027 Güz Dönemi Web Programlama dersi kapsamında ASP.NET Core MVC kullanılarak geliştirilen bir Veteriner Kliniği Randevu ve Hasta Takip Sistemidir. 
Uygulama; klinik hizmetlerinin, veteriner hekimlerin, evcil hayvanların aşı/muayene kayıtlarının ve randevu süreçlerinin yönetimini sağlar. 
Ayrıca REST API raporlama uçları ve yapay zekâ asistanlarının doğrudan erişebileceği bir MCP sunucusu içerir.
Bir nevi "Veteriner Kliniği Yönetim Sistemi" olarak işlev görür. 
Projede kullanıcı dilediği zaman randevu alabilir, mevcut randevularını görüntüleyebilir ve iptal edebilir. Klinik personeli ise hasta kayıtlarını, veteriner hekimleri ve randevu takvimini yönetebilir.

## Kullanılan Teknolojiler
* ASP.NET Core MVC 
* C#
* Entity Framework Core
* LINQ
* ASP.NET Core Identity 
* ModelContextProtocol.AspNetCore 
* Bootstrap 5, HTML5, CSS3, JavaScript, jQuery

## Geliştirme Durumu
- [x] **Kurulum ve Temel**: `WebProgVetKlinik` , klasör mimarisi, `README.md` ve ilk Public GitHub push
- [x] **Veritabanı Modelleri**: Entity sınıfları (`Clinic`, `Service`, `Veterinarian`, `VetAvailability`, `Pet`, `VaccineRecord`, `Appointment`), `DbContext` ve ilk Migration.
- [x] **Identity ve Roller**: `Admin`, `Veteriner`, `Uye` rolleri, özel `ApplicationUser`, `sau` şifreli Admin Seed Data, Login/Register sayfaları.
- [x] **Klinik ve Hizmet CRUD**: Klinik çalışma saatleri, hizmetler (süre, ücret) için Admin CRUD işlemleri ve Client/Server Validation.
- [ ] **Veteriner ve Müsaitlik Yönetimi**: Veteriner hekim CRUD, uzmanlık alanları, verebildiği hizmetler (çoka-çok ilişki) ve müsaitlik saatleri.
- [ ] **Hayvan ve Aşı Takibi**: Üyelerin kendi evcil hayvanlarını eklemesi, aşı kayıtları CRUD ve IDOR (başkasının verisini görememe) koruması.
- [ ] **Servis Katmanı ve Randevu Sistemi**: `AppointmentService` içinde hizmet süresi bazlı çakışma kontrolü ve randevu alma ekranı (`Bekliyor` durumu).
- [ ] **Onay Mekanizması ve Muayene Notu**: Veteriner/Admin panelinde randevu Onayla/Reddet akışı ve tamamlanan randevulara muayene notu ekleme.
- [ ] **REST API ve LINQ Raporlama**: `ApiControllers/` altında DTO dönen, doğru HTTP durum kodlarını (200/201/400/404) kullanan LINQ filtreli uçlar.
- [ ] **MCP Sunucusu Entegrasyonu**: `ModelContextProtocol.AspNetCore` kurulumu, aynı servis katmanını kullanan 3 yetkilendirilmiş araç (`uygun_saatler`, `asi_takvimi`, `randevu_olustur`).
- [ ] **Arayüz ve Final Raporu**: Bootstrap 5 düzenlemeleri, MCP Inspector testi, ER diyagramı ve ekran görüntüleriyle `README.md` raporunun tamamlanması.
    
## Detaylı durum raporu
- [X]  Her şeyi tek klasöre yığmak yerine sorumlulukları baştan ayırmak için klasör iskeletini (Controllers, ApiControllers, McpTools, Services, Models, DTOs, Data, Views) oluşturduk.
- [X]  SQL yazıp tablo oluşturmak yerine Entity Framework Core kullanarak C# sınıflarından otomatik veritabanı üretmek ve sistemin temel varlıklarını (Klinik, Hizmet, Veteriner, Müsaitlik, Hayvan, Aşı, Randevu) birbirine bağlamak için. Model sınıfları eklendi. Data sınıfında Dbset içinde tablolar tanımlandı.
