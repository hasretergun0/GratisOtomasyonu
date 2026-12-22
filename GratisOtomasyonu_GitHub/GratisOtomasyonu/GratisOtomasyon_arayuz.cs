using System;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Globalization;
using System.IO;
using System.Text;
using System.Windows.Forms;

namespace GratisOtomasyonu
{
    public partial class Form1 : Form
    {
        private readonly string connectionString = @"Server=LAPTOP-V5T7Q1H4\SQLEXPRESS;Database=GratisOtomasyonDB;Trusted_Connection=True;";
        private const int KritikStokEsigi = 10;
        private bool? _urunlerHasMarka;
        private bool? _urunlerHasKategoriId;
        private string _seciliBarkod = string.Empty;

        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            KategorileriYukle();
            Listele();
        }

        private void btnListele_Click(object sender, EventArgs e)
        {
            txtAra.Clear();
            Listele();
        }

        private void btnEkle_Click(object sender, EventArgs e)
        {
            string barkod;
            string urunAdi;
            string marka;
            decimal fiyat;
            int stok;
            if (!TryReadInputs(out barkod, out urunAdi, out marka, out fiyat, out stok, true))
            {
                return;
            }

            try
            {
                DataRow existing = GetUrunByBarkod(barkod);
                if (existing != null)
                {
                    string mevcutAd = Convert.ToString(existing["UrunAdi"]);
                    string mevcutMarka = HasColumn(existing.Table, "Marka") ? Convert.ToString(existing["Marka"]) : "-";
                    string mevcutFiyat = Convert.ToString(existing["Fiyat"]);
                    string mevcutStok = Convert.ToString(existing["Stok"]);

                    DialogResult secim = MessageBox.Show(
                        "Bu barkod zaten kayıtlı:\n\n" +
                        "Barkod: " + barkod + "\n" +
                        "Ürün: " + mevcutAd + "\n" +
                        "Marka: " + mevcutMarka + "\n" +
                        "Fiyat: " + mevcutFiyat + "\n" +
                        "Stok: " + mevcutStok + "\n\n" +
                        "Mevcut kaydı bu bilgilerle güncellemek için EVET'e basın.\n" +
                        "İşlemi iptal etmek için HAYIR'a basın.",
                        "Aynı Barkod Bulundu",
                        MessageBoxButtons.YesNo,
                        MessageBoxIcon.Warning);

                    if (secim == DialogResult.Yes)
                    {
                        _seciliBarkod = barkod;
                        GuncelleKayit(barkod, barkod, urunAdi, marka, fiyat, stok, false);
                    }
                    return;
                }

                bool hasMarka = UrunlerHasMarka();
                bool hasKategori = UrunlerHasKategoriId();
                string sql;
                if (hasMarka && hasKategori)
                    sql = "INSERT INTO Urunler (Barkod, UrunAdi, Marka, KategoriId, Fiyat, Stok) VALUES (@Barkod, @UrunAdi, @Marka, @KategoriId, @Fiyat, @Stok)";
                else if (hasMarka)
                    sql = "INSERT INTO Urunler (Barkod, UrunAdi, Marka, Fiyat, Stok) VALUES (@Barkod, @UrunAdi, @Marka, @Fiyat, @Stok)";
                else if (hasKategori)
                    sql = "INSERT INTO Urunler (Barkod, UrunAdi, KategoriId, Fiyat, Stok) VALUES (@Barkod, @UrunAdi, @KategoriId, @Fiyat, @Stok)";
                else
                    sql = "INSERT INTO Urunler (Barkod, UrunAdi, Fiyat, Stok) VALUES (@Barkod, @UrunAdi, @Fiyat, @Stok)";

                using (SqlConnection con = new SqlConnection(connectionString))
                using (SqlCommand cmd = new SqlCommand(sql, con))
                {
                    cmd.Parameters.Add("@Barkod", SqlDbType.NVarChar, 50).Value = barkod;
                    cmd.Parameters.Add("@UrunAdi", SqlDbType.NVarChar, 100).Value = urunAdi;
                    if (hasMarka)
                    {
                        cmd.Parameters.Add("@Marka", SqlDbType.NVarChar, 100).Value = (object)marka ?? DBNull.Value;
                    }
                    if (hasKategori)
                    {
                        object kat = GetSelectedKategoriId();
                        cmd.Parameters.Add("@KategoriId", SqlDbType.Int).Value = kat ?? DBNull.Value;
                    }
                    cmd.Parameters.Add("@Fiyat", SqlDbType.Decimal).Value = fiyat;
                    cmd.Parameters.Add("@Stok", SqlDbType.Int).Value = stok;

                    con.Open();
                    cmd.ExecuteNonQuery();
                }

                MessageBox.Show("Ürün eklendi.", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
                Temizle();
                Listele();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ekleme sırasında hata oluştu: " + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnGuncelle_Click(object sender, EventArgs e)
        {
            string barkod;
            string urunAdi;
            string marka;
            decimal fiyat;
            int stok;
            if (!TryReadInputs(out barkod, out urunAdi, out marka, out fiyat, out stok, true))
            {
                return;
            }

            try
            {
                string eskiBarkod = string.IsNullOrWhiteSpace(_seciliBarkod) ? barkod : _seciliBarkod;
                GuncelleKayit(eskiBarkod, barkod, urunAdi, marka, fiyat, stok, false);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Güncelleme sırasında hata oluştu: " + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnSil_Click(object sender, EventArgs e)
        {
            string barkod = txtBarkod.Text.Trim();
            if (string.IsNullOrWhiteSpace(barkod))
            {
                MessageBox.Show("Silmek için barkod girin veya listeden bir kayıt seçin.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtBarkod.Focus();
                return;
            }

            DialogResult onay = MessageBox.Show("Seçili ürün silinsin mi?", "Onay", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (onay != DialogResult.Yes)
            {
                return;
            }

            try
            {
                int affected;
                using (SqlConnection con = new SqlConnection(connectionString))
                {
                    con.Open();
                    using (SqlTransaction tx = con.BeginTransaction())
                    {
                        // Urunler.Barkod'a FK ile bağlı tüm tablolardaki kayıtlar önce silinir.
                        DeleteReferencingRows(con, tx, barkod);

                        using (SqlCommand cmd = new SqlCommand("DELETE FROM dbo.Urunler WHERE Barkod = @Barkod", con, tx))
                        {
                            cmd.Parameters.Add("@Barkod", SqlDbType.NVarChar, 50).Value = barkod;
                            affected = cmd.ExecuteNonQuery();
                        }

                        tx.Commit();
                    }
                }

                if (affected == 0)
                {
                    MessageBox.Show("Silinecek ürün bulunamadı. Barkodu kontrol edin.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                MessageBox.Show("Ürün ve ilişkili kayıtları silindi.", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
                Temizle();
                Listele();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Silme sırasında hata oluştu: " + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private static void DeleteReferencingRows(SqlConnection con, SqlTransaction tx, string barkod)
        {
            const string sql = @"
SELECT OBJECT_SCHEMA_NAME(fk.parent_object_id) AS SchemaAdi,
       tp.name AS TabloAdi,
       cp.name AS KolonAdi
FROM sys.foreign_keys fk
INNER JOIN sys.foreign_key_columns fkc ON fkc.constraint_object_id = fk.object_id
INNER JOIN sys.tables tr ON tr.object_id = fk.referenced_object_id
INNER JOIN sys.tables tp ON tp.object_id = fk.parent_object_id
INNER JOIN sys.columns cr ON cr.object_id = fk.referenced_object_id AND cr.column_id = fkc.referenced_column_id
INNER JOIN sys.columns cp ON cp.object_id = fk.parent_object_id AND cp.column_id = fkc.parent_column_id
WHERE tr.name = 'Urunler' AND cr.name = 'Barkod'";

            DataTable fkTablolar = new DataTable();
            using (SqlCommand cmd = new SqlCommand(sql, con, tx))
            using (SqlDataAdapter da = new SqlDataAdapter(cmd))
            {
                da.Fill(fkTablolar);
            }

            foreach (DataRow row in fkTablolar.Rows)
            {
                string schema = EscapeIdentifier(Convert.ToString(row["SchemaAdi"]));
                string tablo = EscapeIdentifier(Convert.ToString(row["TabloAdi"]));
                string kolon = EscapeIdentifier(Convert.ToString(row["KolonAdi"]));

                using (SqlCommand cmd = new SqlCommand("DELETE FROM " + schema + "." + tablo + " WHERE " + kolon + " = @Barkod", con, tx))
                {
                    cmd.Parameters.Add("@Barkod", SqlDbType.NVarChar, 50).Value = barkod;
                    cmd.ExecuteNonQuery();
                }
            }
        }

        private static string EscapeIdentifier(string name)
        {
            return "[" + (name ?? string.Empty).Replace("]", "]]") + "]";
        }

        private void Listele()
        {
            AraVeListele(string.Empty);
        }

        private void AraVeListele(string arama)
        {
            try
            {
                bool hasMarka = UrunlerHasMarka();
                bool hasKategori = UrunlerHasKategoriId();
                string select;
                string where;
                if (hasMarka && hasKategori)
                {
                    select = "SELECT u.Barkod, u.UrunAdi, u.Marka, k.KategoriAdi AS Kategori, u.Fiyat, u.Stok, u.KategoriId FROM Urunler u LEFT JOIN Kategoriler k ON u.KategoriId = k.KategoriId";
                    where = " WHERE (@ara = '' OR u.Barkod LIKE @like OR u.UrunAdi LIKE @like OR u.Marka LIKE @like OR k.KategoriAdi LIKE @like)";
                }
                else if (hasMarka)
                {
                    select = "SELECT Barkod, UrunAdi, Marka, Fiyat, Stok FROM Urunler";
                    where = " WHERE (@ara = '' OR Barkod LIKE @like OR UrunAdi LIKE @like OR Marka LIKE @like)";
                }
                else if (hasKategori)
                {
                    select = "SELECT u.Barkod, u.UrunAdi, k.KategoriAdi AS Kategori, u.Fiyat, u.Stok, u.KategoriId FROM Urunler u LEFT JOIN Kategoriler k ON u.KategoriId = k.KategoriId";
                    where = " WHERE (@ara = '' OR u.Barkod LIKE @like OR u.UrunAdi LIKE @like OR k.KategoriAdi LIKE @like)";
                }
                else
                {
                    select = "SELECT Barkod, UrunAdi, Fiyat, Stok FROM Urunler";
                    where = " WHERE (@ara = '' OR Barkod LIKE @like OR UrunAdi LIKE @like)";
                }
                string sql = select + where + " ORDER BY " + ((hasMarka || hasKategori) ? "u.Barkod" : "Barkod");

                using (SqlConnection con = new SqlConnection(connectionString))
                using (SqlCommand cmd = new SqlCommand(sql, con))
                using (SqlDataAdapter da = new SqlDataAdapter(cmd))
                {
                    string term = (arama ?? string.Empty).Trim();
                    cmd.Parameters.Add("@ara", SqlDbType.NVarChar, 100).Value = term;
                    cmd.Parameters.Add("@like", SqlDbType.NVarChar, 102).Value = "%" + term + "%";

                    DataTable dt = new DataTable();
                    da.Fill(dt);
                    dgvUrunler.DataSource = dt;
                    if (dgvUrunler.Columns.Contains("KategoriId"))
                    {
                        dgvUrunler.Columns["KategoriId"].Visible = false;
                    }
                }

                GuncelleToplamSatiri();
                KritikStokVurgula();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Listeleme sırasında hata oluştu: " + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnAra_Click(object sender, EventArgs e)
        {
            AraVeListele(txtAra.Text);
        }

        private void txtAra_TextChanged(object sender, EventArgs e)
        {
            AraVeListele(txtAra.Text);
        }

        private void txtBarkod_Leave(object sender, EventArgs e)
        {
            string barkod = txtBarkod.Text.Trim();
            if (string.IsNullOrWhiteSpace(barkod))
            {
                return;
            }

            try
            {
                DataRow existing = GetUrunByBarkod(barkod);
                if (existing == null)
                {
                    return;
                }

                txtUrunAdi.Text = Convert.ToString(existing["UrunAdi"]);
                txtMarka.Text = HasColumn(existing.Table, "Marka") ? Convert.ToString(existing["Marka"]) : string.Empty;
                txtFiyat.Text = Convert.ToString(existing["Fiyat"]);
                txtStok.Text = Convert.ToString(existing["Stok"]);
                if (HasColumn(existing.Table, "KategoriId") && cmbKategori.DataSource != null && existing["KategoriId"] != DBNull.Value)
                {
                    cmbKategori.SelectedValue = Convert.ToInt32(existing["KategoriId"]);
                }
                else if (cmbKategori.DataSource != null && cmbKategori.Items.Count > 0)
                {
                    cmbKategori.SelectedIndex = 0;
                }

                _seciliBarkod = barkod;
                lblBarkod.Text = "Barkod: (kayıtlı)";
                lblBarkod.ForeColor = Color.DarkOrange;
            }
            catch
            {
                // Arka plan kolaylığı; sessiz geç.
            }
        }

        private DataRow GetUrunByBarkod(string barkod)
        {
            bool hasMarka = UrunlerHasMarka();
            bool hasKategori = UrunlerHasKategoriId();
            string sql;
            if (hasMarka && hasKategori)
                sql = "SELECT TOP 1 Barkod, UrunAdi, Marka, KategoriId, Fiyat, Stok FROM Urunler WHERE Barkod = @Barkod";
            else if (hasMarka)
                sql = "SELECT TOP 1 Barkod, UrunAdi, Marka, Fiyat, Stok FROM Urunler WHERE Barkod = @Barkod";
            else if (hasKategori)
                sql = "SELECT TOP 1 Barkod, UrunAdi, KategoriId, Fiyat, Stok FROM Urunler WHERE Barkod = @Barkod";
            else
                sql = "SELECT TOP 1 Barkod, UrunAdi, Fiyat, Stok FROM Urunler WHERE Barkod = @Barkod";

            using (SqlConnection con = new SqlConnection(connectionString))
            using (SqlCommand cmd = new SqlCommand(sql, con))
            using (SqlDataAdapter da = new SqlDataAdapter(cmd))
            {
                cmd.Parameters.Add("@Barkod", SqlDbType.NVarChar, 50).Value = barkod;
                DataTable dt = new DataTable();
                da.Fill(dt);
                return dt.Rows.Count > 0 ? dt.Rows[0] : null;
            }
        }

        private void GuncelleKayit(string eskiBarkod, string yeniBarkod, string urunAdi, string marka, decimal fiyat, int stok, bool silent)
        {
            if (!string.Equals(eskiBarkod, yeniBarkod, StringComparison.OrdinalIgnoreCase))
            {
                DataRow baskaKayit = GetUrunByBarkod(yeniBarkod);
                if (baskaKayit != null)
                {
                    if (!silent)
                    {
                        MessageBox.Show("Bu barkod başka bir üründe zaten kayıtlı. Güncelleme yapılamadı.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    }
                    return;
                }
            }

            bool hasMarka = UrunlerHasMarka();
            bool hasKategori = UrunlerHasKategoriId();
            string sql;
            if (hasMarka && hasKategori)
                sql = "UPDATE Urunler SET Barkod = @YeniBarkod, UrunAdi = @UrunAdi, Marka = @Marka, KategoriId = @KategoriId, Fiyat = @Fiyat, Stok = @Stok WHERE Barkod = @EskiBarkod";
            else if (hasMarka)
                sql = "UPDATE Urunler SET Barkod = @YeniBarkod, UrunAdi = @UrunAdi, Marka = @Marka, Fiyat = @Fiyat, Stok = @Stok WHERE Barkod = @EskiBarkod";
            else if (hasKategori)
                sql = "UPDATE Urunler SET Barkod = @YeniBarkod, UrunAdi = @UrunAdi, KategoriId = @KategoriId, Fiyat = @Fiyat, Stok = @Stok WHERE Barkod = @EskiBarkod";
            else
                sql = "UPDATE Urunler SET Barkod = @YeniBarkod, UrunAdi = @UrunAdi, Fiyat = @Fiyat, Stok = @Stok WHERE Barkod = @EskiBarkod";

            int affected;
            using (SqlConnection con = new SqlConnection(connectionString))
            using (SqlCommand cmd = new SqlCommand(sql, con))
            {
                cmd.Parameters.Add("@EskiBarkod", SqlDbType.NVarChar, 50).Value = eskiBarkod;
                cmd.Parameters.Add("@YeniBarkod", SqlDbType.NVarChar, 50).Value = yeniBarkod;
                cmd.Parameters.Add("@UrunAdi", SqlDbType.NVarChar, 100).Value = urunAdi;
                if (hasMarka)
                {
                    cmd.Parameters.Add("@Marka", SqlDbType.NVarChar, 100).Value = (object)marka ?? DBNull.Value;
                }
                if (hasKategori)
                {
                    object kat = GetSelectedKategoriId();
                    cmd.Parameters.Add("@KategoriId", SqlDbType.Int).Value = kat ?? DBNull.Value;
                }
                cmd.Parameters.Add("@Fiyat", SqlDbType.Decimal).Value = fiyat;
                cmd.Parameters.Add("@Stok", SqlDbType.Int).Value = stok;

                con.Open();
                affected = cmd.ExecuteNonQuery();
            }

            if (affected == 0)
            {
                if (!silent)
                {
                    MessageBox.Show("Güncellenecek ürün bulunamadı. Barkodu kontrol edin.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
                return;
            }

            if (!silent)
            {
                MessageBox.Show("Ürün güncellendi.", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            Temizle();
            Listele();
        }

        private void dgvUrunler_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0 || dgvUrunler.CurrentRow == null)
            {
                return;
            }

            DataGridViewRow row = dgvUrunler.Rows[e.RowIndex];
            txtBarkod.Text = Convert.ToString(row.Cells["Barkod"].Value);
            _seciliBarkod = txtBarkod.Text.Trim();
            txtUrunAdi.Text = Convert.ToString(row.Cells["UrunAdi"].Value);
            txtMarka.Text = dgvUrunler.Columns.Contains("Marka") ? Convert.ToString(row.Cells["Marka"].Value) : string.Empty;
            txtFiyat.Text = Convert.ToString(row.Cells["Fiyat"].Value);
            txtStok.Text = Convert.ToString(row.Cells["Stok"].Value);
            if (dgvUrunler.Columns.Contains("KategoriId") && cmbKategori.DataSource != null)
            {
                object katVal = row.Cells["KategoriId"].Value;
                if (katVal != null && katVal != DBNull.Value)
                    cmbKategori.SelectedValue = Convert.ToInt32(katVal);
                else if (cmbKategori.Items.Count > 0)
                    cmbKategori.SelectedIndex = 0;
            }
            lblBarkod.Text = "Barkod:";
            lblBarkod.ForeColor = SystemColors.ControlText;
        }

        private void dgvUrunler_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            if (e.RowIndex < 0) return;
            if (dgvUrunler.Rows[e.RowIndex].IsNewRow) return;
            if (!dgvUrunler.Columns.Contains("Stok")) return;

            object stokObj = dgvUrunler.Rows[e.RowIndex].Cells["Stok"].Value;
            if (stokObj == null || stokObj == DBNull.Value) return;

            int stok;
            if (int.TryParse(Convert.ToString(stokObj), out stok) && stok <= KritikStokEsigi)
            {
                DataGridViewRow row = dgvUrunler.Rows[e.RowIndex];
                row.DefaultCellStyle.BackColor = Color.MistyRose;
                row.DefaultCellStyle.ForeColor = Color.DarkRed;
                row.DefaultCellStyle.SelectionBackColor = Color.IndianRed;
                row.DefaultCellStyle.SelectionForeColor = Color.White;
            }
        }

        private void GuncelleToplamSatiri()
        {
            int toplamUrun = dgvUrunler.Rows.Count;
            int toplamStok = 0;
            int kritikUrun = 0;
            decimal toplamDeger = 0m;

            foreach (DataGridViewRow row in dgvUrunler.Rows)
            {
                if (row.IsNewRow) continue;

                int stok = 0;
                decimal fiyat = 0m;
                if (dgvUrunler.Columns.Contains("Stok"))
                {
                    int.TryParse(Convert.ToString(row.Cells["Stok"].Value), out stok);
                }
                if (dgvUrunler.Columns.Contains("Fiyat"))
                {
                    decimal.TryParse(Convert.ToString(row.Cells["Fiyat"].Value), NumberStyles.Any, CultureInfo.CurrentCulture, out fiyat);
                }

                toplamStok += stok;
                toplamDeger += fiyat * stok;
                if (stok <= KritikStokEsigi) kritikUrun++;
            }

            lblToplam.Text = string.Format(CultureInfo.CurrentCulture,
                "Toplam: {0} ürün | Toplam Stok: {1} | Kritik Stok (<= {2}): {3} | Stok Değeri: {4:N2} TL",
                toplamUrun, toplamStok, KritikStokEsigi, kritikUrun, toplamDeger);
        }

        private void KritikStokVurgula()
        {
            dgvUrunler.Refresh();
        }

        private void btnFiyatGecmisi_Click(object sender, EventArgs e)
        {
            try
            {
                using (Form2 frm = new Form2(connectionString, txtBarkod.Text.Trim()))
                {
                    frm.ShowDialog(this);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Fiyat geçmişi açılamadı: " + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnCsvAktar_Click(object sender, EventArgs e)
        {
            if (dgvUrunler.Rows.Count == 0)
            {
                MessageBox.Show("Aktarılacak veri yok.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            using (SaveFileDialog sfd = new SaveFileDialog())
            {
                sfd.Filter = "CSV Dosyası (*.csv)|*.csv";
                sfd.Title = "Ürünleri CSV olarak kaydet";
                sfd.FileName = "Urunler.csv";

                if (sfd.ShowDialog(this) != DialogResult.OK)
                {
                    return;
                }

                try
                {
                    ExportDataGridViewToCsv(dgvUrunler, sfd.FileName);
                    MessageBox.Show("CSV dosyası kaydedildi:\n" + sfd.FileName, "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                catch (Exception ex)
                {
                    MessageBox.Show("CSV aktarımı sırasında hata oluştu: " + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private static void ExportDataGridViewToCsv(DataGridView grid, string filePath)
        {
            using (StreamWriter sw = new StreamWriter(filePath, false, new UTF8Encoding(true)))
            {
                for (int i = 0; i < grid.Columns.Count; i++)
                {
                    if (i > 0) sw.Write(";");
                    sw.Write(EscapeCsv(grid.Columns[i].HeaderText));
                }
                sw.WriteLine();

                foreach (DataGridViewRow row in grid.Rows)
                {
                    if (row.IsNewRow) continue;
                    for (int i = 0; i < grid.Columns.Count; i++)
                    {
                        if (i > 0) sw.Write(";");
                        object val = row.Cells[i].Value;
                        sw.Write(EscapeCsv(val == null ? string.Empty : Convert.ToString(val)));
                    }
                    sw.WriteLine();
                }
            }
        }

        private static string EscapeCsv(string value)
        {
            string s = value ?? string.Empty;
            bool mustQuote = s.Contains(";") || s.Contains("\"") || s.Contains("\n") || s.Contains("\r");
            if (s.Contains("\""))
            {
                s = s.Replace("\"", "\"\"");
            }
            return mustQuote ? "\"" + s + "\"" : s;
        }

        private bool TryReadInputs(out string barkod, out string urunAdi, out string marka, out decimal fiyat, out int stok, bool requireBarkod)
        {
            barkod = txtBarkod.Text.Trim();
            urunAdi = txtUrunAdi.Text.Trim();
            marka = txtMarka.Text.Trim();
            fiyat = 0m;
            stok = 0;

            if (requireBarkod && string.IsNullOrWhiteSpace(barkod))
            {
                MessageBox.Show("Barkod boş olamaz.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtBarkod.Focus();
                return false;
            }

            if (string.IsNullOrWhiteSpace(urunAdi))
            {
                MessageBox.Show("Ürün adı boş olamaz.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtUrunAdi.Focus();
                return false;
            }

            if (!TryParseDecimal(txtFiyat.Text, out fiyat) || fiyat < 0)
            {
                MessageBox.Show("Fiyat geçerli bir sayı olmalıdır (örn. 12,50).", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtFiyat.Focus();
                return false;
            }

            if (!int.TryParse(txtStok.Text.Trim(), out stok) || stok < 0)
            {
                MessageBox.Show("Stok geçerli bir tam sayı olmalıdır.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtStok.Focus();
                return false;
            }

            return true;
        }

        private static bool TryParseDecimal(string input, out decimal value)
        {
            string normalized = (input ?? string.Empty).Trim().Replace(',', '.');
            return decimal.TryParse(normalized, NumberStyles.Number, CultureInfo.InvariantCulture, out value);
        }

        private void Temizle()
        {
            txtBarkod.Clear();
            txtUrunAdi.Clear();
            txtMarka.Clear();
            txtFiyat.Clear();
            txtStok.Clear();
            if (cmbKategori.DataSource != null && cmbKategori.Items.Count > 0) cmbKategori.SelectedIndex = 0;
            lblBarkod.Text = "Barkod:";
            lblBarkod.ForeColor = SystemColors.ControlText;
            _seciliBarkod = string.Empty;
            txtBarkod.Focus();
        }
        private void KategorileriYukle()
        {
            try
            {
                if (!UrunlerHasKategoriId()) return;
                using (SqlConnection con = new SqlConnection(connectionString))
                using (SqlCommand cmd = new SqlCommand("SELECT KategoriId, KategoriAdi FROM dbo.Kategoriler ORDER BY KategoriAdi", con))
                using (SqlDataAdapter da = new SqlDataAdapter(cmd))
                {
                    DataTable dt = new DataTable();
                    da.Fill(dt);
                    DataRow bos = dt.NewRow();
                    bos["KategoriId"] = DBNull.Value;
                    bos["KategoriAdi"] = "(Kategori seçin)";
                    dt.Rows.InsertAt(bos, 0);
                    cmbKategori.DataSource = dt;
                    cmbKategori.DisplayMember = "KategoriAdi";
                    cmbKategori.ValueMember = "KategoriId";
                    cmbKategori.SelectedIndex = 0;
                }
            }
            catch
            {
                // Kategori tablosu yoksa/erişilemezse form çalışmaya devam eder.
            }
        }

        private bool UrunlerHasKategoriId()
        {
            if (_urunlerHasKategoriId.HasValue) return _urunlerHasKategoriId.Value;
            try
            {
                using (SqlConnection con = new SqlConnection(connectionString))
                using (SqlCommand cmd = new SqlCommand("SELECT COUNT(*) FROM INFORMATION_SCHEMA.COLUMNS WHERE TABLE_NAME = 'Urunler' AND COLUMN_NAME = 'KategoriId'", con))
                {
                    con.Open();
                    _urunlerHasKategoriId = Convert.ToInt32(cmd.ExecuteScalar()) > 0;
                }
            }
            catch
            {
                _urunlerHasKategoriId = false;
            }
            return _urunlerHasKategoriId.Value;
        }

        private object GetSelectedKategoriId()
        {
            if (!UrunlerHasKategoriId()) return null;
            if (cmbKategori.SelectedValue == null) return null;
            if (cmbKategori.SelectedValue is DBNull) return null;
            if (cmbKategori.SelectedIndex <= 0) return null;
            int id;
            if (int.TryParse(Convert.ToString(cmbKategori.SelectedValue), out id)) return id;
            return null;
        }


        private void btnTemizle_Click(object sender, EventArgs e)
        {
            Temizle();
        }


        private void btnUrunVer_Click(object sender, EventArgs e)
        {
            string barkod = txtBarkod.Text.Trim();
            string alanKisi = txtAlanKisi.Text.Trim();
            if (string.IsNullOrWhiteSpace(barkod))
            {
                MessageBox.Show("Ürün vermek için listeden bir ürün seçin veya barkod girin.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if (string.IsNullOrWhiteSpace(alanKisi))
            {
                MessageBox.Show("Alan kişinin adını girin.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtAlanKisi.Focus();
                return;
            }
            int adet;
            if (!int.TryParse(txtAdet.Text.Trim(), out adet) || adet <= 0)
            {
                MessageBox.Show("Adet 1 veya daha büyük bir tam sayı olmalıdır.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtAdet.Focus();
                return;
            }

            try
            {
                EnsureUrunHareketTable();
                using (SqlConnection con = new SqlConnection(connectionString))
                {
                    con.Open();
                    using (SqlTransaction tx = con.BeginTransaction())
                    {
                        int mevcutStok = 0;
                        string urunAdi = string.Empty;
                        using (SqlCommand cmd = new SqlCommand("SELECT TOP 1 UrunAdi, Stok FROM Urunler WHERE Barkod = @Barkod", con, tx))
                        {
                            cmd.Parameters.Add("@Barkod", SqlDbType.NVarChar, 50).Value = barkod;
                            using (SqlDataAdapter da = new SqlDataAdapter(cmd))
                            {
                                DataTable dtUrun = new DataTable();
                                da.Fill(dtUrun);
                                if (dtUrun.Rows.Count == 0)
                                {
                                    tx.Rollback();
                                    MessageBox.Show("Ürün bulunamadı.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                                    return;
                                }
                                urunAdi = Convert.ToString(dtUrun.Rows[0]["UrunAdi"]);
                                mevcutStok = Convert.ToInt32(dtUrun.Rows[0]["Stok"]);
                            }
                        }

                        if (mevcutStok < adet)
                        {
                            tx.Rollback();
                            MessageBox.Show("Yetersiz stok. Mevcut stok: " + mevcutStok, "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                            return;
                        }

                        using (SqlCommand cmd = new SqlCommand("UPDATE Urunler SET Stok = Stok - @Adet WHERE Barkod = @Barkod", con, tx))
                        {
                            cmd.Parameters.Add("@Adet", SqlDbType.Int).Value = adet;
                            cmd.Parameters.Add("@Barkod", SqlDbType.NVarChar, 50).Value = barkod;
                            cmd.ExecuteNonQuery();
                        }

                        using (SqlCommand cmd = new SqlCommand(@"INSERT INTO UrunHareketleri (Barkod, UrunAdi, AlanKisi, Adet, Tarih)
VALUES (@Barkod, @UrunAdi, @AlanKisi, @Adet, @Tarih)", con, tx))
                        {
                            cmd.Parameters.Add("@Barkod", SqlDbType.NVarChar, 50).Value = barkod;
                            cmd.Parameters.Add("@UrunAdi", SqlDbType.NVarChar, 100).Value = (object)urunAdi ?? DBNull.Value;
                            cmd.Parameters.Add("@AlanKisi", SqlDbType.NVarChar, 100).Value = alanKisi;
                            cmd.Parameters.Add("@Adet", SqlDbType.Int).Value = adet;
                            cmd.Parameters.Add("@Tarih", SqlDbType.DateTime).Value = DateTime.Now;
                            cmd.ExecuteNonQuery();
                        }

                        tx.Commit();
                    }
                }

                MessageBox.Show("Ürün verildi ve hareket kaydedildi.", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
                txtAlanKisi.Clear();
                txtAdet.Text = "1";
                Listele();
            }
            catch (Exception ex)
            {
                MessageBox.Show("İşlem sırasında hata oluştu: " + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnHareketler_Click(object sender, EventArgs e)
        {
            try
            {
                EnsureUrunHareketTable();
                using (Form2 frm = new Form2(connectionString, txtBarkod.Text.Trim(), "hareket"))
                {
                    frm.ShowDialog(this);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Hareket listesi açılamadı: " + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        private void btnEnCokMusteri_Click(object sender, EventArgs e)
        {
            try
            {
                EnsureUrunHareketTable();
                using (Form2 frm = new Form2(connectionString, string.Empty, "musteri"))
                {
                    frm.ShowDialog(this);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Müşteri listesi açılamadı: " + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }


        private void EnsureUrunHareketTable()
        {
            const string sql = @"
IF NOT EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[UrunHareketleri]') AND type in (N'U'))
BEGIN
    CREATE TABLE [dbo].[UrunHareketleri](
        [Id] INT IDENTITY(1,1) NOT NULL PRIMARY KEY,
        [Barkod] NVARCHAR(50) NOT NULL,
        [UrunAdi] NVARCHAR(100) NULL,
        [AlanKisi] NVARCHAR(100) NOT NULL,
        [Adet] INT NOT NULL,
        [Tarih] DATETIME NOT NULL DEFAULT(GETDATE())
    );
END";
            using (SqlConnection con = new SqlConnection(connectionString))
            using (SqlCommand cmd = new SqlCommand(sql, con))
            {
                con.Open();
                cmd.ExecuteNonQuery();
            }
        }

        private bool UrunlerHasMarka()
        {
            if (_urunlerHasMarka.HasValue) return _urunlerHasMarka.Value;
            try
            {
                using (SqlConnection con = new SqlConnection(connectionString))
                using (SqlCommand cmd = new SqlCommand("SELECT COUNT(*) FROM INFORMATION_SCHEMA.COLUMNS WHERE TABLE_NAME = 'Urunler' AND COLUMN_NAME = 'Marka'", con))
                {
                    con.Open();
                    _urunlerHasMarka = Convert.ToInt32(cmd.ExecuteScalar()) > 0;
                }
            }
            catch
            {
                _urunlerHasMarka = false;
            }
            return _urunlerHasMarka.Value;
        }

        private static bool HasColumn(DataTable table, string columnName)
        {
            return table != null && table.Columns.Contains(columnName);
        }
    }
}
