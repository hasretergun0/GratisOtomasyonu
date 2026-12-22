-- GratisOtomasyonDB - Schema Script
-- Generated: 2026-12-22 19:43:22
SET NOCOUNT ON;
GO

IF DB_ID(N'GratisOtomasyonDB') IS NULL CREATE DATABASE [GratisOtomasyonDB];
GO
USE [GratisOtomasyonDB];
GO

IF OBJECT_ID(N'[dbo].[FiyatGecmisi]', N'U') IS NULL
BEGIN
    CREATE TABLE [dbo].[FiyatGecmisi] (
    [Id] INT IDENTITY(1,1) NOT NULL,
    [Barkod] NVARCHAR(50) NOT NULL,
    [EskiFiyat] DECIMAL(10,2) NOT NULL,
    [YeniFiyat] DECIMAL(10,2) NOT NULL,
    [DegisimTarihi] DATETIME NULL DEFAULT (getdate()),
    CONSTRAINT [PK__FiyatGec__3214EC074134A56F] PRIMARY KEY ([Id])
    );
END
GO

IF OBJECT_ID(N'[dbo].[Kategoriler]', N'U') IS NULL
BEGIN
    CREATE TABLE [dbo].[Kategoriler] (
    [KategoriId] INT IDENTITY(1,1) NOT NULL,
    [KategoriAdi] NVARCHAR(100) NOT NULL,
    [UstKategoriId] INT NULL,
    [AktifMi] BIT NOT NULL DEFAULT ((1)),
    CONSTRAINT [PK_Kategoriler] PRIMARY KEY ([KategoriId])
    );
END
GO

IF OBJECT_ID(N'[dbo].[Kullanicilar]', N'U') IS NULL
BEGIN
    CREATE TABLE [dbo].[Kullanicilar] (
    [KullaniciId] INT IDENTITY(1,1) NOT NULL,
    [KullaniciAdi] NVARCHAR(50) NOT NULL,
    [Sifre] NVARCHAR(100) NOT NULL,
    [AdSoyad] NVARCHAR(100) NULL,
    [Rol] NVARCHAR(30) NULL DEFAULT ('Personel'),
    [AktifMi] BIT NOT NULL DEFAULT ((1)),
    [OlusturmaTarihi] DATETIME NOT NULL DEFAULT (getdate()),
    CONSTRAINT [PK__Kullanic__E011F77B43868CCA] PRIMARY KEY ([KullaniciId])
    );
END
GO

IF OBJECT_ID(N'[dbo].[Markalar]', N'U') IS NULL
BEGIN
    CREATE TABLE [dbo].[Markalar] (
    [MarkaId] INT IDENTITY(1,1) NOT NULL,
    [MarkaAdi] NVARCHAR(100) NOT NULL,
    [Ulke] NVARCHAR(60) NULL,
    [AktifMi] BIT NOT NULL DEFAULT ((1)),
    CONSTRAINT [PK_Markalar] PRIMARY KEY ([MarkaId])
    );
END
GO

IF OBJECT_ID(N'[dbo].[UrunHareketleri]', N'U') IS NULL
BEGIN
    CREATE TABLE [dbo].[UrunHareketleri] (
    [Id] INT IDENTITY(1,1) NOT NULL,
    [Barkod] NVARCHAR(50) NOT NULL,
    [UrunAdi] NVARCHAR(100) NULL,
    [AlanKisi] NVARCHAR(100) NOT NULL,
    [Adet] INT NOT NULL,
    [Tarih] DATETIME NOT NULL DEFAULT (getdate()),
    CONSTRAINT [PK__UrunHare__3214EC07C9C4CC8E] PRIMARY KEY ([Id])
    );
END
GO

IF OBJECT_ID(N'[dbo].[Urunler]', N'U') IS NULL
BEGIN
    CREATE TABLE [dbo].[Urunler] (
    [Id] INT IDENTITY(1,1) NOT NULL,
    [Barkod] NVARCHAR(50) NOT NULL,
    [UrunAdi] NVARCHAR(150) NOT NULL,
    [Fiyat] DECIMAL(10,2) NOT NULL,
    [Stok] INT NOT NULL DEFAULT ((0)),
    [GuncellemeTarihi] DATETIME NULL DEFAULT (getdate()),
    [Marka] NVARCHAR(100) NULL,
    [MarkaId] INT NULL,
    [KategoriId] INT NULL,
    CONSTRAINT [PK__Urunler__3214EC072FCCBCED] PRIMARY KEY ([Id])
    );
END
GO

IF OBJECT_ID(N'[dbo].[UQ_Kategoriler_KategoriAdi]', N'UQ') IS NULL
    ALTER TABLE [dbo].[Kategoriler] ADD CONSTRAINT [UQ_Kategoriler_KategoriAdi] UNIQUE ([KategoriAdi]);
GO
IF OBJECT_ID(N'[dbo].[UQ__Kullanic__5BAE6A75372228C5]', N'UQ') IS NULL
    ALTER TABLE [dbo].[Kullanicilar] ADD CONSTRAINT [UQ__Kullanic__5BAE6A75372228C5] UNIQUE ([KullaniciAdi]);
GO
IF OBJECT_ID(N'[dbo].[UQ_Markalar_MarkaAdi]', N'UQ') IS NULL
    ALTER TABLE [dbo].[Markalar] ADD CONSTRAINT [UQ_Markalar_MarkaAdi] UNIQUE ([MarkaAdi]);
GO
IF OBJECT_ID(N'[dbo].[UQ__Urunler__CBC7D8CDF5E82EBC]', N'UQ') IS NULL
    ALTER TABLE [dbo].[Urunler] ADD CONSTRAINT [UQ__Urunler__CBC7D8CDF5E82EBC] UNIQUE ([Barkod]);
GO

IF OBJECT_ID(N'[dbo].[FK_FiyatGecmisi_Urunler]', N'F') IS NOT NULL
    ALTER TABLE [dbo].[FiyatGecmisi] DROP CONSTRAINT [FK_FiyatGecmisi_Urunler];
ALTER TABLE [dbo].[FiyatGecmisi] WITH CHECK ADD CONSTRAINT [FK_FiyatGecmisi_Urunler] FOREIGN KEY ([Barkod]) REFERENCES [dbo].[Urunler] ([Barkod]) ON DELETE NO ACTION ON UPDATE CASCADE;
GO
IF OBJECT_ID(N'[dbo].[FK_Kategoriler_UstKategori]', N'F') IS NOT NULL
    ALTER TABLE [dbo].[Kategoriler] DROP CONSTRAINT [FK_Kategoriler_UstKategori];
ALTER TABLE [dbo].[Kategoriler] WITH CHECK ADD CONSTRAINT [FK_Kategoriler_UstKategori] FOREIGN KEY ([UstKategoriId]) REFERENCES [dbo].[Kategoriler] ([KategoriId]) ON DELETE NO ACTION ON UPDATE NO ACTION;
GO
IF OBJECT_ID(N'[dbo].[FK_UrunHareketleri_Urunler]', N'F') IS NOT NULL
    ALTER TABLE [dbo].[UrunHareketleri] DROP CONSTRAINT [FK_UrunHareketleri_Urunler];
ALTER TABLE [dbo].[UrunHareketleri] WITH CHECK ADD CONSTRAINT [FK_UrunHareketleri_Urunler] FOREIGN KEY ([Barkod]) REFERENCES [dbo].[Urunler] ([Barkod]) ON DELETE NO ACTION ON UPDATE CASCADE;
GO
IF OBJECT_ID(N'[dbo].[FK_Urunler_Kategoriler]', N'F') IS NOT NULL
    ALTER TABLE [dbo].[Urunler] DROP CONSTRAINT [FK_Urunler_Kategoriler];
ALTER TABLE [dbo].[Urunler] WITH CHECK ADD CONSTRAINT [FK_Urunler_Kategoriler] FOREIGN KEY ([KategoriId]) REFERENCES [dbo].[Kategoriler] ([KategoriId]) ON DELETE NO ACTION ON UPDATE NO ACTION;
GO
IF OBJECT_ID(N'[dbo].[FK_Urunler_Markalar]', N'F') IS NOT NULL
    ALTER TABLE [dbo].[Urunler] DROP CONSTRAINT [FK_Urunler_Markalar];
ALTER TABLE [dbo].[Urunler] WITH CHECK ADD CONSTRAINT [FK_Urunler_Markalar] FOREIGN KEY ([MarkaId]) REFERENCES [dbo].[Markalar] ([MarkaId]) ON DELETE NO ACTION ON UPDATE NO ACTION;
GO

IF OBJECT_ID(N'[dbo].[vw_EnCokUrunAlanMusteriler]', N'V') IS NOT NULL DROP VIEW [dbo].[vw_EnCokUrunAlanMusteriler];
GO
CREATE VIEW dbo.vw_EnCokUrunAlanMusteriler
AS
SELECT
    AlanKisi,
    SUM(Adet) AS ToplamAdet,
    COUNT(*) AS IslemSayisi,
    MAX(Tarih) AS SonIslemTarihi
FROM dbo.UrunHareketleri
GROUP BY AlanKisi;
GO

IF OBJECT_ID(N'[dbo].[trg_FiyatDegisimKayit]', N'TR') IS NOT NULL
    DROP TRIGGER [dbo].[trg_FiyatDegisimKayit];
GO
-- Fiyat degistiginde otomatik kayit atan trigger
CREATE TRIGGER [dbo].[trg_FiyatDegisimKayit]
ON [dbo].[Urunler]
AFTER UPDATE
AS
BEGIN
    SET NOCOUNT ON;

    INSERT INTO [dbo].[FiyatGecmisi] (Barkod, EskiFiyat, YeniFiyat)
    SELECT
        d.Barkod,
        d.Fiyat,
        i.Fiyat
    FROM deleted d
    INNER JOIN inserted i ON d.Id = i.Id
    WHERE d.Fiyat <> i.Fiyat;

    UPDATE u
    SET GuncellemeTarihi = GETDATE()
    FROM [dbo].[Urunler] u
    INNER JOIN inserted i ON u.Id = i.Id;
END;
GO


-- GratisOtomasyonDB - Data Script
-- Generated: 2026-12-22 19:43:23
SET NOCOUNT ON;
USE [GratisOtomasyonDB];
GO

-- Kategoriler (5 rows)
SET IDENTITY_INSERT [dbo].[Kategoriler] ON;
INSERT INTO [dbo].[Kategoriler] ([KategoriId], [KategoriAdi], [UstKategoriId], [AktifMi]) VALUES (1, N'Makyaj', NULL, 1);
INSERT INTO [dbo].[Kategoriler] ([KategoriId], [KategoriAdi], [UstKategoriId], [AktifMi]) VALUES (2, N'Cilt Bakımı', NULL, 1);
INSERT INTO [dbo].[Kategoriler] ([KategoriId], [KategoriAdi], [UstKategoriId], [AktifMi]) VALUES (3, N'Saç Bakımı', NULL, 1);
INSERT INTO [dbo].[Kategoriler] ([KategoriId], [KategoriAdi], [UstKategoriId], [AktifMi]) VALUES (4, N'Kişisel Bakım', NULL, 1);
INSERT INTO [dbo].[Kategoriler] ([KategoriId], [KategoriAdi], [UstKategoriId], [AktifMi]) VALUES (5, N'Aksesuar', NULL, 1);
SET IDENTITY_INSERT [dbo].[Kategoriler] OFF;
GO

-- Kullanicilar (1 rows)
SET IDENTITY_INSERT [dbo].[Kullanicilar] ON;
INSERT INTO [dbo].[Kullanicilar] ([KullaniciId], [KullaniciAdi], [Sifre], [AdSoyad], [Rol], [AktifMi], [OlusturmaTarihi]) VALUES (1, N'admin', N'1234', N'Yonetici', N'Admin', 1, N'2026-12-22T19:08:41.403');
SET IDENTITY_INSERT [dbo].[Kullanicilar] OFF;
GO

-- Markalar (6 rows)
SET IDENTITY_INSERT [dbo].[Markalar] ON;
INSERT INTO [dbo].[Markalar] ([MarkaId], [MarkaAdi], [Ulke], [AktifMi]) VALUES (1, N'ekilips', NULL, 1);
INSERT INTO [dbo].[Markalar] ([MarkaId], [MarkaAdi], [Ulke], [AktifMi]) VALUES (2, N'flormar', NULL, 1);
INSERT INTO [dbo].[Markalar] ([MarkaId], [MarkaAdi], [Ulke], [AktifMi]) VALUES (3, N'lykd', NULL, 1);
INSERT INTO [dbo].[Markalar] ([MarkaId], [MarkaAdi], [Ulke], [AktifMi]) VALUES (4, N'nascita', NULL, 1);
INSERT INTO [dbo].[Markalar] ([MarkaId], [MarkaAdi], [Ulke], [AktifMi]) VALUES (5, N'beulis', NULL, 1);
INSERT INTO [dbo].[Markalar] ([MarkaId], [MarkaAdi], [Ulke], [AktifMi]) VALUES (6, N'garnier', NULL, 1);
SET IDENTITY_INSERT [dbo].[Markalar] OFF;
GO

-- Urunler (9 rows)
SET IDENTITY_INSERT [dbo].[Urunler] ON;
INSERT INTO [dbo].[Urunler] ([Id], [Barkod], [UrunAdi], [Fiyat], [Stok], [GuncellemeTarihi], [Marka], [MarkaId], [KategoriId]) VALUES (1, N'123456', N'lip gloss', 200.25, 48, N'2026-12-22T19:18:55.777', N'flormar', 2, 1);
INSERT INTO [dbo].[Urunler] ([Id], [Barkod], [UrunAdi], [Fiyat], [Stok], [GuncellemeTarihi], [Marka], [MarkaId], [KategoriId]) VALUES (2, N'480034', N'ruj', 85.99, 29, N'2026-12-22T19:18:47.017', N'lykd', 3, 1);
INSERT INTO [dbo].[Urunler] ([Id], [Barkod], [UrunAdi], [Fiyat], [Stok], [GuncellemeTarihi], [Marka], [MarkaId], [KategoriId]) VALUES (3, N'454545', N'kirpik kıvırıcı', 100.95, 11, N'2026-12-22T17:54:00.730', N'nascita', 4, 5);
INSERT INTO [dbo].[Urunler] ([Id], [Barkod], [UrunAdi], [Fiyat], [Stok], [GuncellemeTarihi], [Marka], [MarkaId], [KategoriId]) VALUES (4, N'787878', N'takma tırnak', 95.50, 59, N'2026-12-21T21:22:20.513', N'ekilips', 1, 5);
INSERT INTO [dbo].[Urunler] ([Id], [Barkod], [UrunAdi], [Fiyat], [Stok], [GuncellemeTarihi], [Marka], [MarkaId], [KategoriId]) VALUES (5, N'989898', N'tarak', 65.90, 24, N'2026-12-22T19:19:16.487', N'nascita', 4, 5);
INSERT INTO [dbo].[Urunler] ([Id], [Barkod], [UrunAdi], [Fiyat], [Stok], [GuncellemeTarihi], [Marka], [MarkaId], [KategoriId]) VALUES (8, N'363636', N'micellar su', 120.50, 59, N'2026-12-22T17:41:12.270', N'garnier', 6, 2);
INSERT INTO [dbo].[Urunler] ([Id], [Barkod], [UrunAdi], [Fiyat], [Stok], [GuncellemeTarihi], [Marka], [MarkaId], [KategoriId]) VALUES (15, N'009944', N'nemlendirici', 110.00, 39, N'2026-12-22T18:58:19.593', N'arko nem', NULL, 4);
INSERT INTO [dbo].[Urunler] ([Id], [Barkod], [UrunAdi], [Fiyat], [Stok], [GuncellemeTarihi], [Marka], [MarkaId], [KategoriId]) VALUES (16, N'773311', N'duş jeli', 120.25, 29, N'2026-12-22T19:19:07.527', N'palmolive', NULL, 2);
INSERT INTO [dbo].[Urunler] ([Id], [Barkod], [UrunAdi], [Fiyat], [Stok], [GuncellemeTarihi], [Marka], [MarkaId], [KategoriId]) VALUES (21, N'001133', N'altın küpe', 150.50, 8, N'2026-12-22T19:26:54.240', N'ekilips', NULL, 5);
SET IDENTITY_INSERT [dbo].[Urunler] OFF;
GO

-- FiyatGecmisi (6 rows)
SET IDENTITY_INSERT [dbo].[FiyatGecmisi] ON;
INSERT INTO [dbo].[FiyatGecmisi] ([Id], [Barkod], [EskiFiyat], [YeniFiyat], [DegisimTarihi]) VALUES (1, N'123456', 18.25, 200.25, N'2026-12-20T19:26:38.773');
INSERT INTO [dbo].[FiyatGecmisi] ([Id], [Barkod], [EskiFiyat], [YeniFiyat], [DegisimTarihi]) VALUES (2, N'787878', 100.50, 95.50, N'2026-12-20T20:11:36.290');
INSERT INTO [dbo].[FiyatGecmisi] ([Id], [Barkod], [EskiFiyat], [YeniFiyat], [DegisimTarihi]) VALUES (3, N'454545', 145.25, 100.95, N'2026-12-21T21:05:44.743');
INSERT INTO [dbo].[FiyatGecmisi] ([Id], [Barkod], [EskiFiyat], [YeniFiyat], [DegisimTarihi]) VALUES (4, N'480034', 99.99, 85.99, N'2026-12-21T21:07:37.557');
INSERT INTO [dbo].[FiyatGecmisi] ([Id], [Barkod], [EskiFiyat], [YeniFiyat], [DegisimTarihi]) VALUES (5, N'989898', 90.00, 65.90, N'2026-12-21T21:08:16.553');
INSERT INTO [dbo].[FiyatGecmisi] ([Id], [Barkod], [EskiFiyat], [YeniFiyat], [DegisimTarihi]) VALUES (8, N'009944', 60.00, 110.00, N'2026-12-22T11:31:15.603');
SET IDENTITY_INSERT [dbo].[FiyatGecmisi] OFF;
GO

-- UrunHareketleri (10 rows)
SET IDENTITY_INSERT [dbo].[UrunHareketleri] ON;
INSERT INTO [dbo].[UrunHareketleri] ([Id], [Barkod], [UrunAdi], [AlanKisi], [Adet], [Tarih]) VALUES (1, N'989898', N'tarak', N'hasret ergün', 1, N'2026-12-20T20:25:21.610');
INSERT INTO [dbo].[UrunHareketleri] ([Id], [Barkod], [UrunAdi], [AlanKisi], [Adet], [Tarih]) VALUES (2, N'787878', N'takma tırnak', N'elif yontar', 1, N'2026-12-20T20:25:52.577');
INSERT INTO [dbo].[UrunHareketleri] ([Id], [Barkod], [UrunAdi], [AlanKisi], [Adet], [Tarih]) VALUES (3, N'480034', N'ruj', N'aslı aslantas', 1, N'2026-12-20T20:27:04.437');
INSERT INTO [dbo].[UrunHareketleri] ([Id], [Barkod], [UrunAdi], [AlanKisi], [Adet], [Tarih]) VALUES (8, N'009944', N'nemlendirici', N'elif yontar', 1, N'2026-12-22T11:31:31.543');
INSERT INTO [dbo].[UrunHareketleri] ([Id], [Barkod], [UrunAdi], [AlanKisi], [Adet], [Tarih]) VALUES (9, N'773311', N'duş jeli', N'hasret ergün', 1, N'2026-12-22T11:33:51.220');
INSERT INTO [dbo].[UrunHareketleri] ([Id], [Barkod], [UrunAdi], [AlanKisi], [Adet], [Tarih]) VALUES (10, N'123456', N'lip gloss', N'eylem coban', 2, N'2026-12-22T17:40:52.640');
INSERT INTO [dbo].[UrunHareketleri] ([Id], [Barkod], [UrunAdi], [AlanKisi], [Adet], [Tarih]) VALUES (11, N'363636', N'micellar su', N'eylem coban', 1, N'2026-12-22T17:41:12.270');
INSERT INTO [dbo].[UrunHareketleri] ([Id], [Barkod], [UrunAdi], [AlanKisi], [Adet], [Tarih]) VALUES (12, N'454545', N'kirpik kıvırıcı', N'hasret ergun', 1, N'2026-12-22T17:41:54.253');
INSERT INTO [dbo].[UrunHareketleri] ([Id], [Barkod], [UrunAdi], [AlanKisi], [Adet], [Tarih]) VALUES (13, N'454545', N'kirpik kıvırıcı', N'elif yontar', 3, N'2026-12-22T17:54:00.720');
INSERT INTO [dbo].[UrunHareketleri] ([Id], [Barkod], [UrunAdi], [AlanKisi], [Adet], [Tarih]) VALUES (17, N'001133', N'altın küpe', N'hasret ergün', 2, N'2026-12-22T19:26:54.243');
SET IDENTITY_INSERT [dbo].[UrunHareketleri] OFF;
GO


