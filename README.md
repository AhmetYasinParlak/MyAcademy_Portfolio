# Portfolyo — Dinamik Portfolyo Sitesi ve Yönetim Paneli

![.NET](https://img.shields.io/badge/.NET-9-512BD4)
![EF Core](https://img.shields.io/badge/EF%20Core-9-6A5ACD)
![SQL Server](https://img.shields.io/badge/SQL%20Server-Express-CC2927)
![Bootstrap](https://img.shields.io/badge/Bootstrap-5.3-7952B3)
![License](https://img.shields.io/badge/License-MIT-green)

ASP.NET Core MVC ile geliştirilmiş, **içeriği bir yönetim paneli üzerinden yönetilebilen**, veritabanı destekli kişisel portfolyo uygulaması. Ziyaretçi tarafındaki bölümlerin çoğu (ana sayfa, hakkımda, eğitim, deneyim, yetenekler, projeler, iletişim) veritabanından beslenir; içerik değişikliği için kod değiştirmek gerekmez.

> Bu proje M&Y Yazılım Eğitim Akademi eğitimi kapsamında, _12. Dönem Akşam Grubu 1. Proje — Portfolyo Case_ olarak geliştirilmiştir.

![Ana sayfa](docs/screenshots/anasayfa-hero.png)

---

## İçindekiler

- [Ekran Görüntüleri](#ekran-görüntüleri)
- [Özellikler](#özellikler)
- [Kullanılan Teknolojiler](#kullanılan-teknolojiler)
- [Mimari ve Klasör Yapısı](#mimari-ve-klasör-yapısı)
- [Veri Modeli](#veri-modeli)
- [Kurulum](#kurulum)
- [Yönetim Paneli](#yönetim-paneli)
- [CV Nasıl Çalışır?](#cv-nasıl-çalışır)
- [Doğrulama ve Güvenlik](#doğrulama-ve-güvenlik)
- [Bilinen Sınırlamalar](#bilinen-sınırlamalar)
- [Lisans](#lisans)

---

## Ekran Görüntüleri

### Ziyaretçi arayüzü

|              Karşılama (Hero)               |                  Hakkımda                  |
| :-----------------------------------------: | :----------------------------------------: |
| ![Hero](docs/screenshots/anasayfa-hero.png) | ![Hakkımda](docs/screenshots/hakkimda.png) |

|                   Yetenekler                   |                  Projeler                  |
| :--------------------------------------------: | :----------------------------------------: |
| ![Yetenekler](docs/screenshots/yetenekler.png) | ![Projeler](docs/screenshots/projeler.png) |

|               İletişim formu               |
| :----------------------------------------: |
| ![İletişim](docs/screenshots/iletisim.png) |

### Yönetim paneli

|                     Dashboard                      |         Mesajlar (arama, filtre, modal)          |
| :------------------------------------------------: | :----------------------------------------------: |
| ![Dashboard](docs/screenshots/admin-dashboard.png) | ![Mesajlar](docs/screenshots/admin-mesajlar.png) |

|               Ana Sayfa (görsel yükleme)               |              Ayarlar (CV yükleme)              |
| :----------------------------------------------------: | :--------------------------------------------: |
| ![Ana Sayfa yönetimi](docs/screenshots/admin-hero.png) | ![Ayarlar](docs/screenshots/admin-ayarlar.png) |

|            Silme onayı (SweetAlert2)             |
| :----------------------------------------------: |
| ![Silme onayı](docs/screenshots/silme-onayi.png) |

---

## Özellikler

### Ziyaretçi arayüzü

- **Hero:** Ad, rozet metni, kısa tanıtım, sosyal bağlantılar ve profil görseli veritabanından gelir.
- **Hakkımda:** Kişisel bilgiler (ad, unvan, konum, uzmanlık, e-posta), yazı ve "çalışmaya açık" mesajı panelden yönetilir. Yazıdaki boş satırlar paragraf olur.
- **Eğitim ve Deneyim:** Zaman çizelgesi olarak listelenir. Pasif kayıtlar sitede görünmez.
- **Yetenekler:** Gruplara ayrılmış kartlar. Grubun başlığı, ikonu ve rengi panelden seçilir.
- **Projeler:** Kategori rozetli kartlar, GitHub bağlantısı ve kapak görseli.
- **İletişim:** İletişim bilgileri ve sosyal bağlantılar panelden gelir. Form mesajı doğrulayıp veritabanına kaydeder.
- **CV indirme:** Menüdeki "CV İndir" butonu yüklenen PDF'i indirir. CV yüklenmemişse buton görünmez.
- **Menü:** Kaydırdıkça bulunulan bölüm menüde vurgulanır (Bootstrap ScrollSpy). Ad ve marka harfi Ayarlar'dan gelir.

### Yönetim paneli

- **Dashboard:** Proje / mesaj / deneyim / eğitim / yetenek sayıları, son 5 mesaj, son 3 proje, kategori bazlı proje özeti ve hızlı işlemler (`DashboardViewModel`).
- **Ana Sayfa (Hero) ve Hakkımda:** Tek kayıtlı sayfalar. Kayıt yoksa ilk kayıtta oluşturulur. Hero'da profil görseli bilgisayardan yüklenir.
- **Eğitim, Deneyim, Yetenek Grubu, Yetenek, Kategori, Proje, Sosyal Medya:** Tam CRUD. Eğitim, deneyim, yetenek, proje ve sosyal medya kayıtlarında aktif / pasif durumu renkli etiketle gösterilir.
- **Mesajlar:** Arama, okundu / okunmadı filtresi, tarihe göre sıralama, okunmamış mesaj sayacı, Bootstrap Modal ile mesaj görüntüleme (açılınca okundu işaretlenir, içerik düzenlenemez), SweetAlert2 ile silme onayı.
- **Sosyal Medya:** Platform adı, adres, ikon ve aktif / pasif. Hero, İletişim ve Footer'daki bağlantılar bu listeden gelir.
- **Ayarlar:** Site sahibi adı ve CV (PDF) yükleme.

---

## Kullanılan Teknolojiler

| Katman       | Teknoloji                                                                           |
| ------------ | ----------------------------------------------------------------------------------- |
| Çatı         | ASP.NET Core MVC, .NET 9                                                            |
| Dil          | C# (nullable reference types açık)                                                  |
| Veri erişimi | Entity Framework Core 9 (Code First, Migrations), LINQ (`Include`, `GroupBy`)       |
| Veritabanı   | Microsoft SQL Server                                                                |
| Arayüz       | Razor, ViewComponent, Bootstrap 5.3, Bootstrap Icons, JavaScript (ES6), SweetAlert2 |

---

## Mimari ve Klasör Yapısı

Ziyaretçi arayüzü **ViewComponent**'lere bölünmüştür; her bölüm kendi veri sorgusunu ve view'ını taşır. Yönetim paneli **Areas** yapısıyla ayrı tutulur.

```
MyAcademy_Portfolio/
├── Areas/Admin/
│   ├── Controllers/        # Tüm yönetim controller'ları (Project, Skill, Message, Setting, ...)
│   ├── Models/             # DashboardViewModel
│   └── Views/              # Modül başına liste / oluştur / düzenle sayfaları, AdminLayout
├── Controllers/            # Ziyaretçi tarafı (ana sayfa, mesaj gönderme, CV indirme)
├── ViewComponents/         # Ana sayfa bölümleri (Hero, About, Education, Skills, Project, ...)
├── Views/                  # Ana sayfa ve bölüm view'ları (Shared/Components/...)
├── Entities/               # EF Core varlıkları (Data Annotations ile)
├── Context/                # PortfolioContext (DbContext)
├── Migrations/             # EF Core migration'ları
└── wwwroot/                # Statik dosyalar, yüklenen görseller (img/) ve CV (cv/)
```

---

## Veri Modeli

```mermaid
erDiagram
    Category ||--o{ Project : icerir
    SkillGroup ||--o{ Skill : icerir

    Category {
        int CategoryId PK
        string CategoryName
    }
    Project {
        int ProjectId PK
        int CategoryId FK
        string Title
        string Description
        string GithubUrl
        string CoverImageUrl
        bool IsActive
    }
    SkillGroup {
        int SkillGroupId PK
        string Title
        string Description
        string IconClass
        string ColorClass
        bool IsActive
    }
    Skill {
        int SkillId PK
        int SkillGroupId FK
        string Name
        bool IsActive
    }
```

Bağımsız tablolar: `About`, `HeroSection`, `Setting` (tek kayıtlı), `Education`, `Experience`, `Message`, `SocialMedia`.

---

## Kurulum

### Gereksinimler

- [.NET 9 SDK](https://dotnet.microsoft.com/download/dotnet/9.0)
- SQL Server (Express veya LocalDB)
- Visual Studio 2022 (önerilir)

### Adımlar

1. Depoyu klonlayın ve çözümü açın:

   ```bash
   git clone https://github.com/AhmetYasinParlak/MyAcademy_Portfolio
   ```

   `MyAcademy_Portfolio.sln` dosyasını Visual Studio'da açın.

2. **Bağlantı dizesini kendi SQL Server'ınıza göre değiştirin.** Bağlantı dizesi `MyAcademy_Portfolio/Context/PortfolioContext.cs` içindeki `OnConfiguring` metodundadır:

   ```csharp
   optionsBuilder.UseSqlServer("Server=SUNUCU_ADINIZ;Database=PortfolioDbNight;integrated security=true;trust server certificate=true;");
   ```

3. Veritabanını oluşturun (migration'ları uygular). Visual Studio'da **Tools → NuGet Package Manager → Package Manager Console**:

   ```
   Update-Database
   ```

   Komut satırından: proje klasöründe `dotnet ef database update`.

4. Uygulamayı çalıştırın (**F5** veya `dotnet run`).

### İlk veri girişi

Veritabanı boş oluşturulur. Ana sayfa boş tablolarla da hatasız açılır. İçeriği yönetim panelinden girin:

1. **Ayarlar:** Site sahibi adı ve CV (PDF).
2. **Ana Sayfa** ve **Hakkımda:** Kişisel bilgiler ve görsel.
3. **Sosyal Medya:** GitHub, LinkedIn vb. hesaplar.
4. **Kategori → Proje**, **Yetenek Grubu → Yetenek**, **Eğitim**, **Deneyim**.

---

## Yönetim Paneli

Panel `/Admin` altındadır. Giriş sayfası yoktur (bkz. [Bilinen Sınırlamalar](#bilinen-sınırlamalar)).

| Sayfa              | Adres                                |
| ------------------ | ------------------------------------ |
| Dashboard          | `/Admin/Dashboard/Index`             |
| Ana Sayfa (Hero)   | `/Admin/Hero/HeroList`               |
| Hakkımda           | `/Admin/About/AboutList`             |
| Eğitim             | `/Admin/Education/EducationList`     |
| Deneyimler         | `/Admin/Experience/ExperienceList`   |
| Yetenek Grupları   | `/Admin/SkillGroup/SkillGroupList`   |
| Yetenekler         | `/Admin/Skill/SkillList`             |
| Projeler           | `/Admin/Project/ProjectList`         |
| Kategoriler        | `/Admin/Category/CategoryList`       |
| Mesajlar           | `/Admin/Message/MessageList`         |
| Sosyal Medya       | `/Admin/SocialMedia/SocialMediaList` |
| Ayarlar (ad ve CV) | `/Admin/Setting/Index`               |

---

## CV Nasıl Çalışır?

Ana sayfadaki **"CV İndir"** butonu `/Default/DownloadCv` adresine gider.

1. **Ayarlar** sayfasından yüklenen PDF dosyası `wwwroot/cv/` altına rastgele (GUID) bir adla kaydedilir. Dosya yolu `Settings` tablosundaki `CvUrl` alanında tutulur.
2. Dosya indirilirken adı `Ad-Soyad-CV.pdf` olur.
3. Yeni CV yüklendiğinde eski dosya diskten silinir.
4. Hiç CV yüklenmemişse buton menüde görünmez.

Yükleme yalnızca `.pdf` kabul eder, en fazla 10 MB'tır ve dosya içeriğinin gerçekten PDF olduğu (`%PDF` imzası) kontrol edilir.

---

## Doğrulama ve Güvenlik

- **Data Annotations** (`[Required]`, `[Url]`, `[EmailAddress]`, `[Range]`, `[MinLength]`) entity'ler üzerindedir. Sunucu tarafında `ModelState.IsValid` kontrol edilir, hatalar `asp-validation-for` ile gösterilir.
- **Silme işlemleri** yalnızca `POST` ve `[ValidateAntiForgeryToken]` korumasıyla yapılır. Mesaj silmede SweetAlert2 onayı kullanılır.
- **Mesaj gönderme** (`[Bind]` ile yalnızca dört alan kabul edilir): tarih ve okundu bilgisi sunucuda atanır, ziyaretçi bunları belirleyemez.
- **Dosya yükleme:** Uzantı beyaz listesi, boyut sınırı, rastgele (GUID) dosya adı. CV için ayrıca PDF imza kontrolü. Eski dosyalar yalnızca kendi klasörlerinden silinir.
- Kullanıcı girdileri Razor tarafından HTML olarak kodlanır.

---

## Bilinen Sınırlamalar

- Yönetim paneli **kimlik doğrulaması içermez** (case kapsamında istenmedi). Canlıya almadan önce ASP.NET Core Identity veya benzeri bir yetkilendirme eklenmelidir.
- Hero'daki yazılıp silinen unvan cümleleri, teknoloji şeridi, çalışma yaklaşımı ve sertifika bölümleri ile proje kartlarındaki teknoloji etiketleri view / script içinde sabittir.
- Eğitim ve deneyim kayıtları tarihe göre değil, en son eklenen üstte olacak şekilde sıralanır.
- Bağlantı dizesi yapılandırma dosyasında değil, `PortfolioContext.cs` içindedir.
- Yönetim formlarındaki doğrulama yalnızca sunucu tarafındadır (anlık istemci tarafı doğrulama eklenmemiştir).
- Kullanılmayan `Contact` entity'si ilk tasarımdan kalmıştır.

---

## Lisans

Bu proje MIT lisansı ile dağıtılmaktadır. Ayrıntılar için [LICENSE](LICENSE) dosyasına bakın.
