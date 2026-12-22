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

