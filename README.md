# Araç Kiralama Yönetim Sistemi (C# WinForms + ADO.NET + SQL Server)

Nesne Yönelimli Programlama (OOP - Kalıtım) ve SQL Server veritabanı entegrasyonu kullanılarak geliştirilmiş C# Windows Forms masaüstü araç kiralama otomasyonu.

## Özellikler

- **OOP & Kalıtım Yapısı:** `Arac` ana sınıfından türetilen `Otomobil` ve `Kamyon` alt sınıfları (`base(...)` ve `this` kullanımı).
- **Sınıf İçi Ücret Hesaplama:** `Otomobil.KiralamaUcretiHesapla(int gun)` metodu üzerinden günlük ücret hesabı, **Elektrikli araçlarda %5 indirim** ve **7 gün ve üzeri kiralamalarda %10 indirim**.
- **SQL Server & ADO.NET Entegrasyonu:** `SqlConnection`, `SqlCommand`, `SqlDataAdapter`, `SqlTransaction` ve parametreli sorgular ile güvenli CRUD işlemleri.
- **Durum Takibi:** Kiralanan araçların durumu otomatik olarak `Kirada`, teslim alınan araçların durumu `Müsait` yapılır.
- **Arama, Filtreleme ve Raporlama:**
  - Marka/model adına göre arama
  - Sadece `Müsait` araçları filtreleme
  - `INNER JOIN` ile detaylı kiralama geçmişi listeleme
  - Günlük toplam kiralama geliri takibi
  - Kiralama geçmişi olan araçların silinmesini engelleme

## Proje Yapısı

```text
AracKiralamaSistemi/
├── Database/
│   └── AracKiralamaDB.sql      # Veritabanı ve tablo oluşturma betiği
├── Screenshots/                # Uygulama ekran görüntüleri
├── Arac.cs                     # Ana sınıf (Base class)
├── Otomobil.cs                 # Otomobil alt sınıfı (Derived class)
├── Kamyon.cs                   # Kamyon alt sınıfı (Derived class)
├── Form1.cs                    # Form iş mantığı ve veritabanı işlemleri
├── Form1.Designer.cs           # WinForms arayüz bileşenleri
├── Program.cs                  # Uygulama giriş noktası
├── AracKiralamaSistemi.csproj  # Proje yapılandırma dosyası
├── AracKiralamaSistemi.sln     # Visual Studio çözüm dosyası
├── .gitignore                  # Visual Studio & .NET ignore kuralları
├── README.md                   # GitHub proje dokümantasyonu
└── README.txt                  # Teslim açıklama dosyası
```

## Kurulum ve Çalıştırma

1. **Veritabanını Oluşturun:**
   - SQL Server Management Studio (SSMS) uygulamasını açın.
   - `Database/AracKiralamaDB.sql` dosyasını çalıştırarak `AracKiralamaDB` veritabanını, `Araclar` ve `Kiralamalar` tablolarını oluşturun.
2. **Bağlantı Cümlesini Düzenleyin:**
   - `Form1.cs` dosyasındaki `baglantiCumlesi` değişkenini kendi SQL Server sunucu adınıza göre güncelleyin:
     ```csharp
     private readonly string baglantiCumlesi =
         @"Server=.; Database=AracKiralamaDB; Trusted_Connection=True; TrustServerCertificate=True;";
     ```
3. **Uygulamayı Başlatın:**
   - `AracKiralamaSistemi.sln` dosyasını Visual Studio ile açın.
   - `F5` tuşuna basarak projeyi derleyip çalıştırın.
