-- Bayi Stok ve Sipariş Takip Sistemi
-- Veritabanını, tabloları ve örnek kayıtları oluşturur. Bir kez çalıştırılır.

IF DB_ID(N'BayiStokDb') IS NULL
    CREATE DATABASE BayiStokDb;
GO

USE BayiStokDb;
GO

-- Satılan ürünler ve güncel stok miktarı
CREATE TABLE dbo.Urunler (
    Id           int IDENTITY(1,1) NOT NULL CONSTRAINT PK_Urunler PRIMARY KEY,
    StokKodu     nvarchar(30)  NOT NULL CONSTRAINT UQ_Urunler_StokKodu UNIQUE,
    Ad           nvarchar(150) NOT NULL,
    BirimFiyat   decimal(18,2) NOT NULL CONSTRAINT CK_Urunler_BirimFiyat CHECK (BirimFiyat >= 0),
    StokMiktari  int NOT NULL CONSTRAINT DF_Urunler_StokMiktari DEFAULT (0)
                     CONSTRAINT CK_Urunler_StokMiktari CHECK (StokMiktari >= 0),
    KritikStok   int NOT NULL CONSTRAINT DF_Urunler_KritikStok DEFAULT (0)
);

-- Ürün satılan bayiler
CREATE TABLE dbo.Bayiler (
    Id        int IDENTITY(1,1) NOT NULL CONSTRAINT PK_Bayiler PRIMARY KEY,
    BayiKodu  nvarchar(30)  NOT NULL CONSTRAINT UQ_Bayiler_BayiKodu UNIQUE,
    Unvan     nvarchar(200) NOT NULL,
    Telefon   nvarchar(20)  NULL,
    Eposta    nvarchar(150) NULL
);

-- Siparişin genel bilgisi: hangi bayi, ne zaman
CREATE TABLE dbo.Siparisler (
    Id      int IDENTITY(1,1) NOT NULL CONSTRAINT PK_Siparisler PRIMARY KEY,
    BayiId  int NOT NULL CONSTRAINT FK_Siparisler_Bayiler REFERENCES dbo.Bayiler(Id),
    Tarih   datetime2(0) NOT NULL CONSTRAINT DF_Siparisler_Tarih DEFAULT (SYSDATETIME()),
    Durum   nvarchar(20) NOT NULL CONSTRAINT DF_Siparisler_Durum DEFAULT (N'Yeni')
);

-- Siparişin satırları: hangi üründen kaç adet
CREATE TABLE dbo.SiparisKalemleri (
    Id          int IDENTITY(1,1) NOT NULL CONSTRAINT PK_SiparisKalemleri PRIMARY KEY,
    SiparisId   int NOT NULL CONSTRAINT FK_SiparisKalemleri_Siparisler REFERENCES dbo.Siparisler(Id),
    UrunId      int NOT NULL CONSTRAINT FK_SiparisKalemleri_Urunler REFERENCES dbo.Urunler(Id),
    Miktar      int NOT NULL CONSTRAINT CK_SiparisKalemleri_Miktar CHECK (Miktar > 0),
    BirimFiyat  decimal(18,2) NOT NULL  -- sipariş anındaki fiyat; ürün fiyatı sonra değişebilir
);

-- Stoğa giren (+) ve stoktan çıkan (-) her hareket
CREATE TABLE dbo.StokHareketleri (
    Id         int IDENTITY(1,1) NOT NULL CONSTRAINT PK_StokHareketleri PRIMARY KEY,
    UrunId     int NOT NULL CONSTRAINT FK_StokHareketleri_Urunler REFERENCES dbo.Urunler(Id),
    SiparisId  int NULL CONSTRAINT FK_StokHareketleri_Siparisler REFERENCES dbo.Siparisler(Id),
    Miktar     int NOT NULL CONSTRAINT CK_StokHareketleri_Miktar CHECK (Miktar <> 0),
    Tarih      datetime2(0) NOT NULL CONSTRAINT DF_StokHareketleri_Tarih DEFAULT (SYSDATETIME()),
    Aciklama   nvarchar(250) NULL
);
GO

-- Örnek kayıtlar (uydurma)
INSERT INTO dbo.Urunler (StokKodu, Ad, BirimFiyat, StokMiktari, KritikStok) VALUES
    (N'KLV-001', N'Kablosuz Klavye',    750.00, 40, 10),
    (N'MOU-001', N'Kablosuz Mouse',     450.00, 60, 15),
    (N'MON-024', N'24 inç Monitör',    5200.00,  4,  5),
    (N'SSD-1TB', N'1 TB NVMe SSD',     3100.00, 25,  8);

INSERT INTO dbo.Bayiler (BayiKodu, Unvan) VALUES
    (N'BAYI-001', N'Örnek Bilgisayar Ltd.'),
    (N'BAYI-002', N'Deneme Teknoloji A.Ş.');

-- Başlangıç stokları da hareket olarak kaydedilir
INSERT INTO dbo.StokHareketleri (UrunId, Miktar, Aciklama)
SELECT Id, StokMiktari, N'Açılış stoğu' FROM dbo.Urunler;
GO

-- Kontrol: 4 ürün görünmeli
SELECT * FROM dbo.Urunler;
