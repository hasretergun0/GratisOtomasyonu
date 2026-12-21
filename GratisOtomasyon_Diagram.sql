USE GratisOtomasyonDB;
GO

-- 1) İlişkilendirme (FK ile birleştirme)
IF NOT EXISTS (SELECT 1 FROM sys.foreign_keys WHERE name = 'FK_FiyatGecmisi_Urunler')
    ALTER TABLE dbo.FiyatGecmisi
    ADD CONSTRAINT FK_FiyatGecmisi_Urunler
    FOREIGN KEY (Barkod) REFERENCES dbo.Urunler(Barkod);
GO

IF NOT EXISTS (SELECT 1 FROM sys.foreign_keys WHERE name = 'FK_UrunHareketleri_Urunler')
    ALTER TABLE dbo.UrunHareketleri
    ADD CONSTRAINT FK_UrunHareketleri_Urunler
    FOREIGN KEY (Barkod) REFERENCES dbo.Urunler(Barkod);
GO

-- 2) Üç tabloyu Barkod ile birleştiren sorgu
SELECT
    u.Barkod,
    u.UrunAdi,
    u.Marka,
    u.Fiyat  AS GuncelFiyat,
    u.Stok,
    fg.EskiFiyat,
    fg.YeniFiyat,
    fg.DegisimTarihi,
    h.AlanKisi,
    h.Adet   AS VerilenAdet,
    h.Tarih  AS HareketTarihi
FROM dbo.Urunler u
LEFT JOIN dbo.FiyatGecmisi    fg ON fg.Barkod = u.Barkod
LEFT JOIN dbo.UrunHareketleri h  ON h.Barkod = u.Barkod
ORDER BY u.Barkod, fg.DegisimTarihi DESC, h.Tarih DESC;
