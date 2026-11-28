# 🚁 İHA Envanter ve Filo Yönetim Sistemi | UAV Inventory & Fleet Management System

**[TR]** ASP.NET Core 8.0 MVC ve Entity Framework Core (Code First) kullanılarak geliştirilmiş; **Generic Repository Design Pattern**, **Dependency Injection** ve **SHGM SHT-İHA** mevzuat sınıflandırması (`İHA-0` – `İHA-3`) üzerine kurulu modern, koyu temalı (Tactical Dark) web tabanlı envanter ve filo yönetim uygulamasıdır.

**[EN]** A modern, dark-themed (Tactical Dark) web-based UAV inventory and fleet management system built with ASP.NET Core 8.0 MVC and Entity Framework Core (Code First), featuring **Generic Repository Design Pattern**, **Dependency Injection**, and **SHGM SHT-İHA** regulatory classification (`İHA-0` – `İHA-3`).

---

## ✨ Öne Çıkan Özellikler | Key Features

* **[TR] Çift Boyutlu Sınıflandırma & Çoklu Filtreleme:** Hava araçlarını hem aerodinamik/görev türüne (`Taktik İHA`, `Taarruzi İHA`, `Döner Kanatlı`, `FPV` vb.) hem de SHGM yasal kalkış ağırlığı sınıfına (`İHA-0`, `İHA-1`, `İHA-2`, `İHA-3`) göre aynı anda arama ve filtreleme.
* **[EN] Dual-Criteria Classification & Multi-Filtering:** Simultaneous search and filtering by both mission/platform type and SHGM legal takeoff weight class (`İHA-0` through `İHA-3`).
* **[TR] Referans Bütünlüğü Koruması (Foreign Key Guard):** İçinde aktif İHA kaydı bulunan bir kategorinin silinmesini engelleyen repository tabanlı iş kuralı kontrolü.
* **[EN] Referential Integrity Protection:** Repository-level validation preventing deletion of categories that still contain active UAV records.
* **[TR] Sunucu Taraflı Görsel Yönetimi:** `IFormFile` ve `IWebHostEnvironment` ile `Guid` tabanlı benzersiz dosya isimlendirme, görsel güncelleme ve kayıt silindiğinde eski dosyanın otomatik temizlenmesi.
* **[EN] Server-Side Media Management:** Unique `Guid`-based image uploads via `IFormFile` and `IWebHostEnvironment` with automatic cleanup of orphaned files upon update or deletion.
* **[TR] Teknik Künye Modalı & Canlı Dashboard:** Sayfa yenilenmeden açılan Bootstrap 5 teknik detay modalı ve LINQ sorgularıyla beslenen anlık filo istatistik kartları.
* **[EN] Technical Dossier Modal & Live Dashboard:** Client-side Bootstrap 5 detail modals and real-time fleet KPI cards powered by LINQ queries.

---

## 🏗️ Mimari ve Teknoloji Yığını | Architecture & Tech Stack

| Katman / Bileşen (Component) | Teknoloji / Desen (Technology / Pattern) |
| :--- | :--- |
| **Framework** | ASP.NET Core 8.0 MVC (.NET 8) |
| **ORM & Veritabanı** | Entity Framework Core (Code First) & MS SQL Server (LocalDB) |
| **Tasarım Desenleri** | Generic Repository Pattern (`IRepository<T>`), Dependency Injection |
| **Ön Yüz (Frontend)** | Razor Views, HTML5, CSS3 (Custom Tactical Dark UI), Bootstrap 5, Bootstrap Icons |
| **Doğrulama (Validation)** | Data Annotations + jQuery Unobtrusive Client-Side Validation |

---

## 📂 Proje Klasör Yapısı | Project Structure

```
IhaEnvanterSistemi/
├── Controllers/          # DroneController, DroneTuruController, HomeController
├── Migrations/           # EF Core Code First veritabanı geçişleri (Migrations)
├── Models/               # Entity sınıfları (Drone, DroneTuru) ve Generic Repository katmanı
├── Utility/              # UygulamaDbContext (EF Core DbContext yapılandırması)
├── Views/                # Razor görünümleri (Dashboard, Envanter, Tür Yönetimi, Mevzuat)
├── wwwroot/              # Tactical Dark site.css, JS kütüphaneleri ve örnek İHA görselleri
└── Program.cs            # DI Container ve Middleware yapılandırması
```

## 🚀 Kurulum ve Çalıştırma | Setup & Installation

1) Repoyu Klonlayın / Clone the Repository:

```
git clone [https://github.com/AysenurKrkck/Iha-Envanter-Yonetim-Sistemi.git](https://github.com/AysenurKrkck/Iha-Envanter-Yonetim-Sistemi.git)
cd Iha-Envanter-Yonetim-Sistemi
```

2)Veritabanını Oluşturun / Apply EF Core Migrations:

Visual Studio Package Manager Console üzerinden veya terminalden aşağıdaki komutu çalıştırın:
```
update-database
```

3)Uygulamayı Başlatın / Run the Application:

```
dotnet run
```

Tarayıcınızda https://localhost:<port> adresine giderek uygulamayı görüntüleyebilirsiniz.

# 📜 Lisans | License
Bu proje MIT Lisansı altında lisanslanmıştır. Detaylar için LICENSE dosyasına göz atabilirsiniz

## 📸 Ekran Görüntüleri | Screenshots

<img width="1400" height="917" alt="anasayfa" src="https://github.com/user-attachments/assets/dc798c34-2ef6-4154-88ff-c2f4a03cffc3" />
<img width="1347" height="547" alt="droneturleri" src="https://github.com/user-attachments/assets/3867afa2-e4a2-4d11-8263-37a20cf51cb1" />
<img width="1347" height="860" alt="droneenvanteri" src="https://github.com/user-attachments/assets/64fa0c2e-11f9-4784-9649-b64b15950db8" />
<img width="1348" height="702" alt="djı" src="https://github.com/user-attachments/assets/32a39c0b-e4a6-421c-86c5-ca5b52e3a314" />
<img width="1331" height="920" alt="mevzuat" src="https://github.com/user-attachments/assets/a7f62147-8edb-4430-b164-2143b7c8fcd0" />


