# Gratis Otomasyonu (WinForms)

Gratis mağazası/ürün yönetimi için geliştirilmiş basit bir **C# Windows Forms (.NET Framework 4.7.2)** masaüstü uygulamasıdır. Uygulama, SQL Server üzerindeki `GratisOtomasyonDB` veritabanına bağlanarak ürünlerin yönetilmesini sağlar.

## Özellikler

- **Ürün CRUD işlemleri (parametreli SQL ile):**
  - Ekle, Güncelle, Sil, Listele
  - `Urunler` tablosu üzerinden `System.Data.SqlClient` kullanır
- **Arama:** Barkod veya Ürün Adına göre anlık arama (`txtAra` / `btnAra`), Marka varsa markada da arar.
- **Aynı barkod kontrolü:** Ekleme sırasında barkod zaten varsa uyarı verir; isterse mevcut kaydı güncelleme seçeneği sunar.
- **Barkodla hızlı doldurma:** Barkod alanından çıkıldığında kayıtlı ürün bilgileri forma doldurulur (stok/fiyat güncelleme kolaylığı).
- **Marka alanı:** Ürünlere marka bilgisi girilebilir/görüntülenebilir (veritabanında `Marka` kolonu varsa).
- **Kritik stok vurgusu:** Stok değeri eşik değerin (<= 10) altındaki/eşitindeki ürünler `DataGridView` içinde vurgulanır.
- **Özet satırı:** Toplam ürün, toplam stok, kritik stok sayısı ve stok değeri gösterilir.
- **Fiyat geçmişi:** `btnFiyatGecmisi` ile `FiyatGecmisi` tablosu ayrı pencerede (`Form2`) listelenir; barkoda göre filtrelenebilir.
- **Ürün verme / alan kişi takibi:**
  - Seçili ürünü bir kişiye verme (adet girerek stoktan düşme)
  - Hareket kaydı `UrunHareketleri` tablosuna yazılır (Barkod, Ürün Adı, Alan Kişi, Adet, Tarih)
  - `UrunHareketleri` tablosu yoksa uygulama tarafından otomatik oluşturulur
  - Hareket listesi `Form2` içinde filtrelenebilir şekilde görüntülenir
- **CSV dışa aktarma:** Listelenen ürünler `btnCsvAktar` ile UTF-8 BOM destekli `.csv` dosyasına aktarılır (Excel uyumlu, `;` ayraçlı).

## Teknolojiler

- C# / Windows Forms
- .NET Framework 4.7.2
- SQL Server (SQLEXPRESS)
- ADO.NET (`System.Data.SqlClient`)

## Proje Yapısı

```text
GratisOtomasyonu/
├── GratisOtomasyonu.slnx
└── GratisOtomasyonu/
    ├── Form1.cs                # Ana form iş mantığı (CRUD, arama, CSV, hareket)
    ├── Form1.Designer.cs       # Ana form UI bileşenleri
    ├── Form2.cs                # Fiyat geçmişi / hareket listesi formu
    ├── Form2.Designer.cs       # Form2 UI bileşenleri
    ├── Program.cs              # Uygulama giriş noktası
    ├── App.config
    └── GratisOtomasyonu.csproj
```

## Kurulum ve Çalıştırma

1. Projeyi Visual Studio ile açın:
   - `GratisOtomasyonu/GratisOtomasyonu.slnx`
2. SQL Server bağlantı dizesini kontrol edin (`Form1.cs` içindeki `connectionString`):
   ```csharp
   private readonly string connectionString = @"Server=LAPTOP-V5T7Q1H4\SQLEXPRESS;Database=GratisOtomasyonDB;Trusted_Connection=True;";
   ```
   Gerekirse sunucu/veritabanı adını kendi ortamınıza göre güncelleyin.
3. Veritabanını ve tabloları hazırlayın (aşağıdaki şema örneğine bakın).
4. Visual Studio'da `Start` ile çalıştırın.

## Veritabanı (Beklenen Tablolar)

### `Urunler` (zorunlu)
Uygulamanın temel CRUD işlemleri bu tabloyu kullanır.

```sql
CREATE TABLE Urunler (
    Barkod NVARCHAR(50) PRIMARY KEY,
    UrunAdi NVARCHAR(100) NOT NULL,
    Marka NVARCHAR(100) NULL,      -- opsiyonel (yoksa uygulama Marka olmadan da çalışır)
    Fiyat DECIMAL(18,2) NOT NULL,
    Stok INT NOT NULL
);
```

> Not: `Marka` kolonu yoksa uygulama çalışmaya devam eder; Marka alanı yalnızca UI'da bulunur ve DB'ye yazılmaz. Marka desteği için kolonu ekleyebilirsiniz:
> ```sql
> ALTER TABLE Urunler ADD Marka NVARCHAR(100) NULL;
> ```

### `FiyatGecmisi` (opsiyonel)
Fiyat geçmişi penceresi için kullanılır.

```sql
CREATE TABLE FiyatGecmisi (
    Id INT IDENTITY(1,1) PRIMARY KEY,
    Barkod NVARCHAR(50) NULL,
    EskiFiyat DECIMAL(18,2) NULL,
    YeniFiyat DECIMAL(18,2) NULL,
    DegisiklikTarihi DATETIME NULL DEFAULT(GETDATE())
);
```

### `UrunHareketleri` (otomatik oluşturulabilir)
Ürünü alan kişinin kaydı için kullanılır. Tablo yoksa uygulama "Ürünü Ver" / "Hareket Listesi" işlemlerinde otomatik oluşturmayı dener.

```sql
CREATE TABLE UrunHareketleri (
    Id INT IDENTITY(1,1) PRIMARY KEY,
    Barkod NVARCHAR(50) NOT NULL,
    UrunAdi NVARCHAR(100) NULL,
    AlanKisi NVARCHAR(100) NOT NULL,
    Adet INT NOT NULL,
    Tarih DATETIME NOT NULL DEFAULT(GETDATE())
);
```

## Kullanım

- Ürün bilgilerini girip **Ekle** ile kaydedin.
- Listeden bir satıra tıklayarak alanları doldurun; **Güncelle** veya **Sil** işlemi yapın.
- **Ara** kutusuna barkod/ürün adı yazarak anlık filtreleme yapın.
- Aynı barkodu tekrar girerseniz uygulama kayıtlı ürünü algılar ve güncelleme kolaylığı sağlar.
- **Ürünü Ver** bölümünde alan kişi ve adet girerek stoktan düşebilir, hareket kaydı oluşturabilirsiniz.
- **Hareket Listesi** ile ürün alan kişilerin kayıtlarını görüntüleyebilirsiniz.
- **CSV Aktar** ile ürün listesini Excel'de açılabilir şekilde dışa aktarabilirsiniz.

## Notlar

- Kritik stok eşiği `Form1.cs` içinde `KritikStokEsigi = 10` olarak tanımlıdır.
- CSV dosyası UTF-8 BOM ile kaydedilir (Türkçe karakter uyumu için).
- Bağlantı dizesi şu an kod içinde sabittir; farklı ortamlar için `App.config`'e taşınabilir.
