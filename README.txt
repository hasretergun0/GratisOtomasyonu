GratisOtomasyonu - Indirme / GitHub Paketi
==========================================

Klasorler:
- GitHub_Proje\  : Visual Studio projesinin tamami (bin/obj/.vs haric). GitHub'a yuklemek icin bu klasorun icindekileri yukleyin.
- Kod\           : C# kod dosyalari (Form1.cs, GratisOtomasyon_arayuz.cs, Form2.cs, LoginForm.cs, Program.cs)
- Arayuz\        : Tasarim / arayuz dosyalari (*.Designer.cs, *.resx)
- SQL\           : SQL Server yedek/kurulum scriptleri

SQL Kurulumu (SSMS):
1) GratisOtomasyonDB_Schema.sql  -> Tablolar, kisitlamalar (PK/UNIQUE/FK) ve vw_EnCokUrunAlanMusteriler view'i olusturur.
2) GratisOtomasyonDB_Data.sql    : Mevcut verileri (urunler, kategoriler, markalar, kullanicilar, hareketler, fiyat gecmisi) ekler.
   (Isterseniz ikisi yerine tek dosya olan GratisOtomasyonDB_Full.sql'i calistirabilirsiniz.)

Baglanti:
Server=LAPTOP-V5T7Q1H4\SQLEXPRESS;Database=GratisOtomasyonDB;Trusted_Connection=True;
Varsayilan giris: admin / 1234

Not: SQL dosyalari UTF-8 (BOM) olarak kaydedilmistir; SSMS'te sorunsuz acilir.
