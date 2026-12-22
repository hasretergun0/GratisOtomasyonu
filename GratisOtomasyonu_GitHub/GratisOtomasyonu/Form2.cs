using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace GratisOtomasyonu
{
    public partial class Form2 : Form
    {
        private readonly string _connectionString;
        private readonly string _initialFilter;
        private readonly string _mode; // "fiyat", "hareket" veya "musteri"

        public Form2(string connectionString, string barkod = "", string mode = "fiyat")
        {
            InitializeComponent();
            _connectionString = connectionString;
            _initialFilter = (barkod ?? string.Empty).Trim();
            _mode = string.IsNullOrWhiteSpace(mode) ? "fiyat" : mode.Trim().ToLowerInvariant();
        }

        private void Form2_Load(object sender, EventArgs e)
        {
            if (_mode == "hareket")
            {
                this.Text = "Ürün Hareketleri (Alan Kişiler)";
                lblBaslik.Text = "Ürün Hareketleri (Alan Kişiler)";
                lblFiltre.Text = "Barkod / Alan Kişi:";
                btnTumunuGoster.Text = "Tümünü Göster";
            }
            else if (_mode == "musteri")
            {
                this.Text = "En Çok Ürün Alan Müşteriler";
                lblBaslik.Text = "En Çok Ürün Alan Müşteriler";
                lblFiltre.Text = "Müşteri adı:";
                btnTumunuGoster.Text = "Tümünü Göster";
            }
            else
            {
                this.Text = "Fiyat Geçmişi";
                lblBaslik.Text = "Fiyat Geçmişi";
                lblFiltre.Text = "Barkod filtre:";
            }

            txtFiltre.Text = (_mode == "musteri") ? string.Empty : _initialFilter;
            Listele((_mode == "musteri") ? string.Empty : _initialFilter);
        }

        private void btnFiltrele_Click(object sender, EventArgs e)
        {
            Listele(txtFiltre.Text.Trim());
        }

        private void btnTumunuGoster_Click(object sender, EventArgs e)
        {
            txtFiltre.Clear();
            Listele(string.Empty);
        }

        private void Listele(string filtre)
        {
            try
            {
                using (SqlConnection con = new SqlConnection(_connectionString))
                {
                    con.Open();

                    if (_mode == "hareket")
                    {
                        ListeleHareket(con, filtre);
                    }
                    else if (_mode == "musteri")
                    {
                        ListeleMusteriler(con, filtre);
                    }
                    else
                    {
                        ListeleFiyatGecmisi(con, filtre);
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Listeleme sırasında hata oluştu: " + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void ListeleMusteriler(SqlConnection con, string filtre)
        {
            if (!TableExists(con, "UrunHareketleri"))
            {
                dgvKayitlar.DataSource = null;
                MessageBox.Show("Veritabanında 'UrunHareketleri' tablosu bulunamadı.", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            bool viewVar = ViewExists(con, "vw_EnCokUrunAlanMusteriler");
            string sql;
            if (viewVar)
            {
                sql = "SELECT AlanKisi AS [Müşteri], ToplamAdet AS [Toplam Aldığı Ürün], IslemSayisi AS [İşlem Sayısı], SonIslemTarihi AS [Son İşlem Tarihi] FROM dbo.vw_EnCokUrunAlanMusteriler";
                if (!string.IsNullOrWhiteSpace(filtre))
                {
                    sql += " WHERE AlanKisi LIKE @like";
                }
                sql += " ORDER BY ToplamAdet DESC, SonIslemTarihi DESC";
            }
            else
            {
                sql = @"SELECT AlanKisi AS [Müşteri], SUM(Adet) AS [Toplam Aldığı Ürün], COUNT(*) AS [İşlem Sayısı], MAX(Tarih) AS [Son İşlem Tarihi]
FROM dbo.UrunHareketleri";
                if (!string.IsNullOrWhiteSpace(filtre))
                {
                    sql += " WHERE AlanKisi LIKE @like";
                }
                sql += " GROUP BY AlanKisi ORDER BY [Toplam Aldığı Ürün] DESC, [Son İşlem Tarihi] DESC";
            }

            using (SqlCommand cmd = new SqlCommand(sql, con))
            using (SqlDataAdapter da = new SqlDataAdapter(cmd))
            {
                if (!string.IsNullOrWhiteSpace(filtre))
                {
                    cmd.Parameters.Add("@like", SqlDbType.NVarChar, 102).Value = "%" + filtre + "%";
                }
                DataTable dt = new DataTable();
                da.Fill(dt);
                dgvKayitlar.DataSource = dt;
            }
        }

        private void ListeleHareket(SqlConnection con, string filtre)
        {
            if (!TableExists(con, "UrunHareketleri"))
            {
                dgvKayitlar.DataSource = null;
                MessageBox.Show("Veritabanında 'UrunHareketleri' tablosu bulunamadı.", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            bool hasId = ColumnExists(con, "UrunHareketleri", "Id");
            bool hasBarkod = ColumnExists(con, "UrunHareketleri", "Barkod");
            bool hasUrunAdi = ColumnExists(con, "UrunHareketleri", "UrunAdi");
            bool hasAlanKisi = ColumnExists(con, "UrunHareketleri", "AlanKisi");
            bool hasAdet = ColumnExists(con, "UrunHareketleri", "Adet");
            bool hasTarih = ColumnExists(con, "UrunHareketleri", "Tarih");

            string select = "SELECT ";
            if (hasId) select += "Id, ";
            if (hasBarkod) select += "Barkod, ";
            if (hasUrunAdi) select += "UrunAdi, ";
            if (hasAlanKisi) select += "AlanKisi, ";
            if (hasAdet) select += "Adet, ";
            if (hasTarih) select += "Tarih";
            select = select.TrimEnd(',', ' ');
            if (select == "SELECT") select = "SELECT *";

            string sql = select + " FROM UrunHareketleri";
            bool useFilter = !string.IsNullOrWhiteSpace(filtre) && (hasBarkod || hasAlanKisi || hasUrunAdi);
            if (useFilter)
            {
                System.Collections.Generic.List<string> conds = new System.Collections.Generic.List<string>();
                if (hasBarkod) conds.Add("Barkod LIKE @like");
                if (hasAlanKisi) conds.Add("AlanKisi LIKE @like");
                if (hasUrunAdi) conds.Add("UrunAdi LIKE @like");
                sql += " WHERE " + string.Join(" OR ", conds.ToArray());
            }
            if (hasTarih) sql += " ORDER BY Tarih DESC";
            else if (hasId) sql += " ORDER BY Id DESC";

            using (SqlCommand cmd = new SqlCommand(sql, con))
            using (SqlDataAdapter da = new SqlDataAdapter(cmd))
            {
                if (useFilter)
                {
                    cmd.Parameters.Add("@like", SqlDbType.NVarChar, 102).Value = "%" + filtre + "%";
                }
                DataTable dt = new DataTable();
                da.Fill(dt);
                dgvKayitlar.DataSource = dt;
            }
        }

        private void ListeleFiyatGecmisi(SqlConnection con, string barkod)
        {
            // Şema farklılıklarına dayanıklı olsun diye kolon varlığını kontrol ederek sorgu kuruyoruz.
            if (!TableExists(con, "FiyatGecmisi"))
            {
                dgvKayitlar.DataSource = null;
                MessageBox.Show("Veritabanında 'FiyatGecmisi' tablosu bulunamadı.", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            bool hasBarkod = ColumnExists(con, "FiyatGecmisi", "Barkod");
            bool hasUrunId = ColumnExists(con, "FiyatGecmisi", "UrunId");
            bool hasEski = ColumnExists(con, "FiyatGecmisi", "EskiFiyat");
            bool hasYeni = ColumnExists(con, "FiyatGecmisi", "YeniFiyat");
            bool hasTarih = ColumnExists(con, "FiyatGecmisi", "DegisiklikTarihi");

            string select = "SELECT ";
            if (hasBarkod) select += "Barkod, ";
            if (hasUrunId) select += "UrunId, ";
            if (hasEski) select += "EskiFiyat, ";
            if (hasYeni) select += "YeniFiyat, ";
            if (hasTarih) select += "DegisiklikTarihi";
            select = select.TrimEnd(',', ' ');
            if (select == "SELECT") select = "SELECT *";

            string sql = select + " FROM FiyatGecmisi";
            bool useFilter = !string.IsNullOrWhiteSpace(barkod) && hasBarkod;
            if (useFilter)
            {
                sql += " WHERE Barkod = @Barkod";
            }
            if (hasTarih)
            {
                sql += " ORDER BY DegisiklikTarihi DESC";
            }

            using (SqlCommand cmd = new SqlCommand(sql, con))
            using (SqlDataAdapter da = new SqlDataAdapter(cmd))
            {
                if (useFilter)
                {
                    cmd.Parameters.Add("@Barkod", SqlDbType.NVarChar, 50).Value = barkod;
                }

                DataTable dt = new DataTable();
                da.Fill(dt);
                dgvKayitlar.DataSource = dt;
            }

            if (!string.IsNullOrWhiteSpace(barkod) && !hasBarkod)
            {
                MessageBox.Show("FiyatGecmisi tablosunda 'Barkod' kolonu yok; barkod filtresi uygulanamadı. Tüm kayıtlar gösteriliyor.", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private static bool TableExists(SqlConnection con, string tableName)
        {
            using (SqlCommand cmd = new SqlCommand("SELECT COUNT(*) FROM INFORMATION_SCHEMA.TABLES WHERE TABLE_NAME = @name", con))
            {
                cmd.Parameters.Add("@name", SqlDbType.NVarChar, 128).Value = tableName;
                return Convert.ToInt32(cmd.ExecuteScalar()) > 0;
            }
        }

        private static bool ColumnExists(SqlConnection con, string tableName, string columnName)
        {
            using (SqlCommand cmd = new SqlCommand("SELECT COUNT(*) FROM INFORMATION_SCHEMA.COLUMNS WHERE TABLE_NAME = @t AND COLUMN_NAME = @c", con))
            {
                cmd.Parameters.Add("@t", SqlDbType.NVarChar, 128).Value = tableName;
                cmd.Parameters.Add("@c", SqlDbType.NVarChar, 128).Value = columnName;
                return Convert.ToInt32(cmd.ExecuteScalar()) > 0;
            }
        }

        private static bool ViewExists(SqlConnection con, string viewName)
        {
            using (SqlCommand cmd = new SqlCommand("SELECT COUNT(*) FROM INFORMATION_SCHEMA.VIEWS WHERE TABLE_NAME = @name", con))
            {
                cmd.Parameters.Add("@name", SqlDbType.NVarChar, 128).Value = viewName;
                return Convert.ToInt32(cmd.ExecuteScalar()) > 0;
            }
        }
    }
}
