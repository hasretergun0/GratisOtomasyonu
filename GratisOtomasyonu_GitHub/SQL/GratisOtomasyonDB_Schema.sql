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

