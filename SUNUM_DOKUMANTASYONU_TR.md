# e-Sınav Yönetim Sistemi - Teknik Dokümantasyon

## 📋 Sistem Genel Bakış

e-Sınav Yönetim Sistemi, eğitim kurumlarının sınavları, dersleri, öğrencileri, öğretmenleri, notları ve devamsızlıkları dijital ortamda yönetmelerini sağlayan **ASP.NET Core MVC** ile geliştirilmiş web tabanlı bir uygulamadır.

---

## 🏗️ Mimari

### Teknoloji Yığını

| Bileşen | Teknoloji |
|---------|-----------|
| **Backend Framework** | ASP.NET Core 9.0 MVC |
| **Veritabanı** | Microsoft SQL Server (LocalDB) |
| **ORM** | Entity Framework Core 9.0 |
| **Kimlik Doğrulama** | ASP.NET Core Identity |
| **Frontend** | Razor Views (HTML + C#), CSS |
| **Dosya Depolama** | Yerel dosya sistemi (wwwroot/uploads) |

### MVC (Model-View-Controller) Deseni

```
┌─────────────────────────────────────────────────────────────┐
│                    KULLANICI İSTEĞİ                          │
└─────────────────────────────────────────────────────────────┘
                              │
                              ▼
┌─────────────────────────────────────────────────────────────┐
│                      CONTROLLER                              │
│  (AccountController, ExamsController, GradesController...)   │
│  - HTTP isteklerini alır                                     │
│  - İş mantığını işler                                        │
│  - Entity Framework ile veritabanına erişir                  │
│  - View ile birlikte veriyi döndürür                         │
└─────────────────────────────────────────────────────────────┘
                              │
              ┌───────────────┴───────────────┐
              ▼                               ▼
┌─────────────────────────┐     ┌─────────────────────────────┐
│        MODEL            │     │          VIEW               │
│  (Exam, Grade, Student) │     │  (*.cshtml Razor Sayfaları) │
│  - Veri yapısı          │     │  - Kullanıcıya veri gösterir│
│  - Doğrulama kuralları  │     │  - HTML + C# sözdizimi      │
└─────────────────────────┘     └─────────────────────────────┘
              │
              ▼
┌─────────────────────────────────────────────────────────────┐
│                 VERİTABANI (SQL Server)                      │
│  Tablolar: Students, Teachers, Courses, Exams, Grades, vb.  │
└─────────────────────────────────────────────────────────────┘
```

---

## 💾 Veritabanı

### Konum
```
Sunucu: (localdb)\MSSQLLocalDB
Veritabanı: EExamSystemDb
```

Veritabanı bilgisayarda şu konumda saklanır:
```
C:\Users\{kullanıcı_adı}\AppData\Local\Microsoft\Microsoft SQL Server Local DB\Instances\MSSQLLocalDB\
```

### Bağlantı Dizesi (appsettings.json dosyasından)
```json
"ConnectionStrings": {
    "DefaultConnection": "Server=(localdb)\\mssqllocaldb;Database=EExamSystemDb;Trusted_Connection=True;MultipleActiveResultSets=true"
}
```

### Veritabanı Tabloları

| Tablo | Açıklama |
|-------|----------|
| **AspNetUsers** | Kullanıcı hesapları (Identity) |
| **AspNetRoles** | Roller (Admin, Teacher, Student) |
| **AspNetUserRoles** | Kullanıcı-Rol eşleştirmesi |
| **Departments** | Akademik bölümler |
| **Teachers** | Öğretmen profilleri (Kullanıcılara bağlı) |
| **Students** | Öğrenci profilleri (Kullanıcılara bağlı) |
| **Courses** | Öğretmenler tarafından verilen dersler |
| **Enrollments** | Öğrenci-Ders kayıtları |
| **Exams** | Sınav tanımları ve PDF dosyaları |
| **Grades** | Öğrenci sınav notları ve gönderimleri |
| **Attendances** | Ders devam kayıtları |
| **Announcements** | Sistem duyuruları |

### Tablo İlişkileri

```
Bölüm (Department)
    │
    ├── Öğretmenler (1:N)
    │       └── Dersler (1:N)
    │               ├── Kayıtlar (1:N) ─── Öğrenciler (N:1)
    │               ├── Sınavlar (1:N)
    │               │       └── Notlar (1:N) ─── Öğrenciler (N:1)
    │               └── Devamsızlıklar (1:N) ─── Öğrenciler (N:1)
    │
    └── Öğrenciler (1:N)
```

---

## 🔐 Kimlik Doğrulama ve Yetkilendirme

### Kullanıcı Rolleri

| Rol | Yetkiler |
|-----|----------|
| **Admin** | Tam sistem erişimi, kullanıcı yönetimi, öğretmen onaylama |
| **Teacher (Öğretmen)** | Ders oluşturma, sınav oluşturma, not verme, devamsızlık |
| **Student (Öğrenci)** | Derslere kayıt, sınava girme, not/devamsızlık görüntüleme |

### Kimlik Doğrulama Akışı

1. Kullanıcı `/Account/Login` sayfasını ziyaret eder
2. E-posta ve şifre girer
3. ASP.NET Identity kimlik bilgilerini doğrular
4. Öğretmen ise: `IsApproved` (Onay) durumu kontrol edilir
5. Oturum çerezi (cookie) oluşturulur
6. Kullanıcı Ana Sayfaya yönlendirilir

### Öğretmen Onay Sistemi

```
Öğretmen Olarak Kayıt
        │
        ▼
IsApproved = false (giriş yapamaz)
        │
        ▼
Admin "Teacher Appeals" bölümünde inceler
        │
    ┌───┴───┐
    ▼       ▼
  Onayla   Reddet
(giriş yapabilir) (hesap silinir)
```

---

## 📁 Proje Yapısı

```
EExamSystem/
├── Controllers/           # İş mantığı
│   ├── AccountController.cs      (Giriş, Kayıt, Çıkış)
│   ├── AdminController.cs        (Kullanıcı yönetimi)
│   ├── AnnouncementsController.cs (Duyurular)
│   ├── AttendancesController.cs  (Devamsızlık)
│   ├── CoursesController.cs      (Dersler)
│   ├── EnrollmentsController.cs  (Ders kayıtları)
│   ├── ExamsController.cs        (Sınavlar)
│   ├── GradesController.cs       (Notlar)
│   ├── HomeController.cs         (Ana sayfa)
│   └── StudentExamsController.cs (Öğrenci sınavları)
│
├── Models/                # Veri modelleri
│   ├── Announcement.cs    (Duyuru)
│   ├── Attendance.cs      (Devamsızlık)
│   ├── Course.cs          (Ders)
│   ├── Department.cs      (Bölüm)
│   ├── Enrollment.cs      (Kayıt)
│   ├── Exam.cs            (Sınav)
│   ├── Grade.cs           (Not)
│   ├── Student.cs         (Öğrenci)
│   └── Teacher.cs         (Öğretmen)
│
├── Views/                 # Kullanıcı arayüzü şablonları
│   ├── Account/           (Hesap sayfaları)
│   ├── Admin/             (Yönetim paneli)
│   ├── Announcements/     (Duyurular)
│   ├── Attendances/       (Devamsızlık)
│   ├── Courses/           (Dersler)
│   ├── Enrollments/       (Kayıtlar)
│   ├── Exams/             (Sınavlar)
│   ├── Grades/            (Notlar)
│   ├── Home/              (Ana sayfa)
│   ├── Shared/
│   │   └── _Layout.cshtml  (Ana şablon - tüm sayfalarda ortak)
│   └── StudentExams/      (Öğrenci sınavları)
│
├── ViewModels/            # Form modelleri
│   ├── LoginViewModel.cs
│   └── RegisterViewModel.cs
│
├── Data/
│   ├── ApplicationDbContext.cs   (EF Core bağlamı)
│   └── SeedData.cs               (Başlangıç verileri)
│
├── Migrations/            # Veritabanı migration dosyaları
│
├── wwwroot/               # Statik dosyalar
│   ├── css/               (Stil dosyaları)
│   └── uploads/
│       ├── exams/         (Öğretmen PDF yüklemeleri)
│       └── submissions/   (Öğrenci PDF yüklemeleri)
│
├── Program.cs             # Uygulama giriş noktası
└── appsettings.json       # Yapılandırma dosyası
```

---

## 🔄 Temel İş Akışları

### 1. Sınav İş Akışı

```
ÖĞRETMEN                         ÖĞRENCİ
   │                                │
   │ Sınav Oluştur                  │
   │ + PDF Yükle                    │
   │ + Son Teslim Tarihi Belirle    │
   ▼                                │
 [Sınav Veritabanına Kaydedilir]    │
   │                                │
   │◄─────── Mevcut Sınavları Gör ──┤
   │                                │
   │                      Sınav PDF'ini İndir
   │                                │
   │                      Cevapla ve Cevap PDF'i Yükle
   │                                │
   │◄─────── Gönderim Kaydedilir ───┤
   │         (son tarihten önce)    │
   │                                │
   │ Öğrenci Cevaplarını İndir      │
   │ Not Ver                        │
   ▼                                │
 [Not Veritabanına Kaydedilir]      │
   │                                │
   │────────► Notunu Gör ───────────►
```

### 2. Devamsızlık İş Akışı

```
ÖĞRETMEN girer:
   Katıldığı Ders Sayısı: 40
   Toplam Ders Sayısı: 50
          │
          ▼
   Yüzde = 40/50 = %80
          │
          ▼
   >= %80? ─── EVET ───► GEÇTİ ✓
          │
         HAYIR
          │
          ▼
        KALDI ✗
```

---

## 🗃️ Dosya Depolama

### Konum
```
wwwroot/
├── uploads/
│   ├── exams/          # Sınav PDF dosyaları
│   │   └── SınavAdı2412345678.pdf
│   └── submissions/    # Öğrenci gönderim dosyaları
│       └── sub_1_5_2412345678.pdf
```

### Dosya İsimlendirme Kuralı
- **Sınav dosyaları**: `{SınavAdı}{ZamanDamgası}.pdf`
- **Gönderimler**: `sub_{ÖğrenciId}_{SınavId}_{ZamanDamgası}.pdf`

---

## 🚀 Uygulamayı Çalıştırma

### Gereksinimler
1. .NET 9.0 SDK
2. SQL Server LocalDB (Visual Studio ile birlikte gelir)

### Komutlar
```bash
# Proje klasörüne git
cd EExamSystem

# Veritabanı migration'larını uygula
dotnet ef database update

# Uygulamayı çalıştır
dotnet run
```

### Erişim
- URL: `https://localhost:5001` veya `http://localhost:5000`

### Varsayılan Hesaplar (SeedData'dan)
| Rol | E-posta | Şifre |
|-----|---------|-------|
| Admin | admin@exam.com | Admin123! |
| Öğretmen | teacher@exam.com | Teacher123! |
| Öğrenci | student@exam.com | Student123! |

---

## 📊 Özellikler Özeti

### Admin İçin
- ✅ Öğrenci Yönetimi (Oluştur, Görüntüle, Sil)
- ✅ Öğretmen Yönetimi (Oluştur, Görüntüle, Sil)
- ✅ Öğretmen Onay Sistemi
- ✅ Duyuru Yayınlama
- ✅ Tüm Dersleri Görüntüleme

### Öğretmen İçin
- ✅ Ders Oluşturma
- ✅ PDF yüklemeli ve Son Tarihli Sınav Oluşturma
- ✅ Öğrenci Gönderimlerini Notlandırma
- ✅ Ders Devamsızlığı Alma (Yüzde bazlı)
- ✅ Duyuru Yayınlama
- ✅ Kayıtlı Öğrencileri Görüntüleme

### Öğrenci İçin
- ✅ Mevcut Derslere Kayıt Olma
- ✅ Derslerimi Görüntüleme
- ✅ Sınavlarımı Görüntüleme (son tarihlerle)
- ✅ Sınav PDF'lerini İndirme
- ✅ Cevap PDF'lerini Yükleme
- ✅ Notlarımı Görüntüleme
- ✅ Devamsızlık Durumumu Görüntüleme
- ✅ Duyuruları Görüntüleme

---

## 🔧 Yapılandırma Dosyaları

### appsettings.json
Veritabanı bağlantı dizesi ve loglama ayarlarını içerir.

### Program.cs
Şunları yapılandırır:
- Bağımlılık Enjeksiyonu (Dependency Injection)
- Entity Framework
- Identity Kimlik Doğrulama
- Yönlendirme (Routing)
- Middleware boru hattı

---

## 📝 Notlar

1. **Güvenlik**: Tüm hassas işlemler kimlik doğrulama gerektirir. Öğretmen kaydı admin onayı gerektirir.
2. **Veritabanı**: Entity Framework Code-First yaklaşımı ve migration'lar kullanılır.
3. **Dosya Yükleme**: PDF dosyaları veritabanında değil, sunucu dosya sisteminde saklanır.
4. **Oturum**: ASP.NET Core Identity ile çerez tabanlı kimlik doğrulama kullanılır.

---

## 🎓 Nasıl Çalışır?

### Backend Akışı

1. **Kullanıcı bir sayfa açar** (örn: /Exams/Create)
2. **Router** isteği ilgili Controller'a yönlendirir (ExamsController)
3. **Controller** veritabanından veri çeker (Entity Framework ile)
4. **Model** verisi hazırlanır
5. **View** (.cshtml dosyası) model verisiyle doldurulur
6. **HTML** kullanıcıya gönderilir

### Veritabanı İşlemleri

```csharp
// Örnek: Tüm sınavları getir
var exams = await _context.Exams
    .Include(e => e.Course)  // İlişkili ders bilgisini de getir
    .ToListAsync();          // Listeye dönüştür
```

### Dosya Yükleme İşlemi

1. Kullanıcı form ile dosya seçer
2. `IFormFile` olarak Controller'a gelir
3. `wwwroot/uploads/` klasörüne kaydedilir
4. Dosya yolu veritabanına kaydedilir

---

*Bu döküman e-Sınav Yönetim Sistemi sunumu için hazırlanmıştır*
*Tarih: Aralık 2025*
