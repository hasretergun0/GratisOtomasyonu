namespace GratisOtomasyonu
{
    partial class Form1
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle1 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle2 = new System.Windows.Forms.DataGridViewCellStyle();
            this.pnlHeader = new System.Windows.Forms.Panel();
            this.lblBaslikAlt = new System.Windows.Forms.Label();
            this.lblBaslik = new System.Windows.Forms.Label();
            this.grpUrunBilgi = new System.Windows.Forms.GroupBox();
            this.lblBarkod = new System.Windows.Forms.Label();
            this.lblUrunAdi = new System.Windows.Forms.Label();
            this.lblMarka = new System.Windows.Forms.Label();
            this.lblKategori = new System.Windows.Forms.Label();
            this.lblFiyat = new System.Windows.Forms.Label();
            this.lblStok = new System.Windows.Forms.Label();
            this.txtBarkod = new System.Windows.Forms.TextBox();
            this.txtUrunAdi = new System.Windows.Forms.TextBox();
            this.txtMarka = new System.Windows.Forms.TextBox();
            this.cmbKategori = new System.Windows.Forms.ComboBox();
            this.txtFiyat = new System.Windows.Forms.TextBox();
            this.txtStok = new System.Windows.Forms.TextBox();
            this.grpIslemler = new System.Windows.Forms.GroupBox();
            this.btnCsvAktar = new System.Windows.Forms.Button();
            this.btnFiyatGecmisi = new System.Windows.Forms.Button();
            this.btnListele = new System.Windows.Forms.Button();
            this.btnSil = new System.Windows.Forms.Button();
            this.btnGuncelle = new System.Windows.Forms.Button();
            this.btnEkle = new System.Windows.Forms.Button();
            this.grpHareket = new System.Windows.Forms.GroupBox();
            this.btnHareketler = new System.Windows.Forms.Button();
            this.btnEnCokMusteri = new System.Windows.Forms.Button();
            this.btnUrunVer = new System.Windows.Forms.Button();
            this.txtAdet = new System.Windows.Forms.TextBox();
            this.lblAdet = new System.Windows.Forms.Label();
            this.txtAlanKisi = new System.Windows.Forms.TextBox();
            this.lblAlanKisi = new System.Windows.Forms.Label();
            this.grpArama = new System.Windows.Forms.GroupBox();
            this.btnAra = new System.Windows.Forms.Button();
            this.btnTemizle = new System.Windows.Forms.Button();
            this.txtAra = new System.Windows.Forms.TextBox();
            this.lblAra = new System.Windows.Forms.Label();
            this.dgvUrunler = new System.Windows.Forms.DataGridView();
            this.lblToplam = new System.Windows.Forms.Label();
            this.pnlHeader.SuspendLayout();
            this.grpUrunBilgi.SuspendLayout();
            this.grpIslemler.SuspendLayout();
            this.grpHareket.SuspendLayout();
            this.grpArama.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvUrunler)).BeginInit();
            this.SuspendLayout();
            // 
            // pnlHeader
            // 
            this.pnlHeader.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(44)))), ((int)(((byte)(62)))), ((int)(((byte)(80)))));
            this.pnlHeader.Controls.Add(this.lblBaslikAlt);
            this.pnlHeader.Controls.Add(this.lblBaslik);
            this.pnlHeader.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlHeader.Location = new System.Drawing.Point(0, 0);
            this.pnlHeader.Name = "pnlHeader";
            this.pnlHeader.Size = new System.Drawing.Size(1184, 80);
            this.pnlHeader.TabIndex = 0;
            // 
            // lblBaslikAlt
            // 
            this.lblBaslikAlt.AutoSize = true;
            this.lblBaslikAlt.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblBaslikAlt.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(189)))), ((int)(((byte)(195)))), ((int)(((byte)(199)))));
            this.lblBaslikAlt.Location = new System.Drawing.Point(24, 48);
            this.lblBaslikAlt.Name = "lblBaslikAlt";
            this.lblBaslikAlt.Size = new System.Drawing.Size(305, 20);
            this.lblBaslikAlt.TabIndex = 1;
            this.lblBaslikAlt.Text = "Ürün takibi, stok yönetimi ve hareket kayıtları";
            // 
            // lblBaslik
            // 
            this.lblBaslik.AutoSize = true;
            this.lblBaslik.Font = new System.Drawing.Font("Segoe UI", 18F, System.Drawing.FontStyle.Bold);
            this.lblBaslik.ForeColor = System.Drawing.Color.White;
            this.lblBaslik.Location = new System.Drawing.Point(20, 10);
            this.lblBaslik.Name = "lblBaslik";
            this.lblBaslik.Size = new System.Drawing.Size(346, 41);
            this.lblBaslik.TabIndex = 0;
            this.lblBaslik.Text = "GRATİS OTOMASYONU";
            // 
            // grpUrunBilgi
            // 
            this.grpUrunBilgi.BackColor = System.Drawing.Color.White;
            this.grpUrunBilgi.Controls.Add(this.lblBarkod);
            this.grpUrunBilgi.Controls.Add(this.lblUrunAdi);
            this.grpUrunBilgi.Controls.Add(this.lblMarka);
            this.grpUrunBilgi.Controls.Add(this.lblKategori);
            this.grpUrunBilgi.Controls.Add(this.lblFiyat);
            this.grpUrunBilgi.Controls.Add(this.lblStok);
            this.grpUrunBilgi.Controls.Add(this.txtBarkod);
            this.grpUrunBilgi.Controls.Add(this.txtUrunAdi);
            this.grpUrunBilgi.Controls.Add(this.txtMarka);
            this.grpUrunBilgi.Controls.Add(this.cmbKategori);
            this.grpUrunBilgi.Controls.Add(this.txtFiyat);
            this.grpUrunBilgi.Controls.Add(this.txtStok);
            this.grpUrunBilgi.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.grpUrunBilgi.Location = new System.Drawing.Point(20, 100);
            this.grpUrunBilgi.Name = "grpUrunBilgi";
            this.grpUrunBilgi.Size = new System.Drawing.Size(420, 290);
            this.grpUrunBilgi.TabIndex = 1;
            this.grpUrunBilgi.TabStop = false;
            this.grpUrunBilgi.Text = "Ürün Bilgileri";
            // 
            // lblBarkod
            // 
            this.lblBarkod.AutoSize = true;
            this.lblBarkod.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblBarkod.Location = new System.Drawing.Point(20, 40);
            this.lblBarkod.Name = "lblBarkod";
            this.lblBarkod.Size = new System.Drawing.Size(59, 20);
            this.lblBarkod.TabIndex = 0;
            this.lblBarkod.Text = "Barkod:";
            // 
            // lblUrunAdi
            // 
            this.lblUrunAdi.AutoSize = true;
            this.lblUrunAdi.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblUrunAdi.Location = new System.Drawing.Point(20, 78);
            this.lblUrunAdi.Name = "lblUrunAdi";
            this.lblUrunAdi.Size = new System.Drawing.Size(70, 20);
            this.lblUrunAdi.TabIndex = 1;
            this.lblUrunAdi.Text = "Ürün Adı:";
            // 
            // lblMarka
            // 
            this.lblMarka.AutoSize = true;
            this.lblMarka.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblMarka.Location = new System.Drawing.Point(20, 116);
            this.lblMarka.Name = "lblMarka";
            this.lblMarka.Size = new System.Drawing.Size(53, 20);
            this.lblMarka.TabIndex = 2;
            this.lblMarka.Text = "Marka:";
            // 
            // lblKategori
            // 
            this.lblKategori.AutoSize = true;
            this.lblKategori.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblKategori.Location = new System.Drawing.Point(20, 154);
            this.lblKategori.Name = "lblKategori";
            this.lblKategori.Size = new System.Drawing.Size(66, 20);
            this.lblKategori.TabIndex = 10;
            this.lblKategori.Text = "Kategori:";
            // 
            // lblFiyat
            // 
            this.lblFiyat.AutoSize = true;
            this.lblFiyat.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblFiyat.Location = new System.Drawing.Point(20, 192);
            this.lblFiyat.Name = "lblFiyat";
            this.lblFiyat.Size = new System.Drawing.Size(43, 20);
            this.lblFiyat.TabIndex = 3;
            this.lblFiyat.Text = "Fiyat:";
            // 
            // lblStok
            // 
            this.lblStok.AutoSize = true;
            this.lblStok.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblStok.Location = new System.Drawing.Point(20, 230);
            this.lblStok.Name = "lblStok";
            this.lblStok.Size = new System.Drawing.Size(41, 20);
            this.lblStok.TabIndex = 4;
            this.lblStok.Text = "Stok:";
            // 
            // txtBarkod
            // 
            this.txtBarkod.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.txtBarkod.Location = new System.Drawing.Point(110, 37);
            this.txtBarkod.Name = "txtBarkod";
            this.txtBarkod.Size = new System.Drawing.Size(280, 27);
            this.txtBarkod.TabIndex = 5;
            this.txtBarkod.Leave += new System.EventHandler(this.txtBarkod_Leave);
            // 
            // txtUrunAdi
            // 
            this.txtUrunAdi.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.txtUrunAdi.Location = new System.Drawing.Point(110, 75);
            this.txtUrunAdi.Name = "txtUrunAdi";
            this.txtUrunAdi.Size = new System.Drawing.Size(280, 27);
            this.txtUrunAdi.TabIndex = 6;
            // 
            // txtMarka
            // 
            this.txtMarka.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.txtMarka.Location = new System.Drawing.Point(110, 113);
            this.txtMarka.Name = "txtMarka";
            this.txtMarka.Size = new System.Drawing.Size(280, 27);
            this.txtMarka.TabIndex = 7;
            // 
            // cmbKategori
            // 
            this.cmbKategori.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbKategori.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.cmbKategori.FormattingEnabled = true;
            this.cmbKategori.Location = new System.Drawing.Point(110, 151);
            this.cmbKategori.Name = "cmbKategori";
            this.cmbKategori.Size = new System.Drawing.Size(280, 28);
            this.cmbKategori.TabIndex = 8;
            // 
            // txtFiyat
            // 
            this.txtFiyat.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.txtFiyat.Location = new System.Drawing.Point(110, 189);
            this.txtFiyat.Name = "txtFiyat";
            this.txtFiyat.Size = new System.Drawing.Size(280, 27);
            this.txtFiyat.TabIndex = 9;
            // 
            // txtStok
            // 
            this.txtStok.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.txtStok.Location = new System.Drawing.Point(110, 227);
            this.txtStok.Name = "txtStok";
            this.txtStok.Size = new System.Drawing.Size(280, 27);
            this.txtStok.TabIndex = 10;
            // 
            // grpIslemler
            // 
            this.grpIslemler.BackColor = System.Drawing.Color.White;
            this.grpIslemler.Controls.Add(this.btnCsvAktar);
            this.grpIslemler.Controls.Add(this.btnFiyatGecmisi);
            this.grpIslemler.Controls.Add(this.btnListele);
            this.grpIslemler.Controls.Add(this.btnSil);
            this.grpIslemler.Controls.Add(this.btnGuncelle);
            this.grpIslemler.Controls.Add(this.btnEkle);
            this.grpIslemler.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.grpIslemler.Location = new System.Drawing.Point(460, 100);
            this.grpIslemler.Name = "grpIslemler";
            this.grpIslemler.Size = new System.Drawing.Size(330, 290);
            this.grpIslemler.TabIndex = 2;
            this.grpIslemler.TabStop = false;
            this.grpIslemler.Text = "İşlemler";
            // 
            // btnCsvAktar
            // 
            this.btnCsvAktar.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(127)))), ((int)(((byte)(140)))), ((int)(((byte)(141)))));
            this.btnCsvAktar.FlatAppearance.BorderSize = 0;
            this.btnCsvAktar.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnCsvAktar.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.btnCsvAktar.ForeColor = System.Drawing.Color.White;
            this.btnCsvAktar.Location = new System.Drawing.Point(170, 150);
            this.btnCsvAktar.Name = "btnCsvAktar";
            this.btnCsvAktar.Size = new System.Drawing.Size(135, 40);
            this.btnCsvAktar.TabIndex = 5;
            this.btnCsvAktar.Text = "CSV Aktar";
            this.btnCsvAktar.UseVisualStyleBackColor = false;
            this.btnCsvAktar.Click += new System.EventHandler(this.btnCsvAktar_Click);
            // 
            // btnFiyatGecmisi
            // 
            this.btnFiyatGecmisi.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(155)))), ((int)(((byte)(89)))), ((int)(((byte)(182)))));
            this.btnFiyatGecmisi.FlatAppearance.BorderSize = 0;
            this.btnFiyatGecmisi.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnFiyatGecmisi.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.btnFiyatGecmisi.ForeColor = System.Drawing.Color.White;
            this.btnFiyatGecmisi.Location = new System.Drawing.Point(20, 150);
            this.btnFiyatGecmisi.Name = "btnFiyatGecmisi";
            this.btnFiyatGecmisi.Size = new System.Drawing.Size(135, 40);
            this.btnFiyatGecmisi.TabIndex = 4;
            this.btnFiyatGecmisi.Text = "Fiyat Geçmişi";
            this.btnFiyatGecmisi.UseVisualStyleBackColor = false;
            this.btnFiyatGecmisi.Click += new System.EventHandler(this.btnFiyatGecmisi_Click);
            // 
            // btnListele
            // 
            this.btnListele.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(52)))), ((int)(((byte)(73)))), ((int)(((byte)(94)))));
            this.btnListele.FlatAppearance.BorderSize = 0;
            this.btnListele.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnListele.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.btnListele.ForeColor = System.Drawing.Color.White;
            this.btnListele.Location = new System.Drawing.Point(170, 95);
            this.btnListele.Name = "btnListele";
            this.btnListele.Size = new System.Drawing.Size(135, 40);
            this.btnListele.TabIndex = 3;
            this.btnListele.Text = "Listele";
            this.btnListele.UseVisualStyleBackColor = false;
            this.btnListele.Click += new System.EventHandler(this.btnListele_Click);
            // 
            // btnSil
            // 
            this.btnSil.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(231)))), ((int)(((byte)(76)))), ((int)(((byte)(60)))));
            this.btnSil.FlatAppearance.BorderSize = 0;
            this.btnSil.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSil.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.btnSil.ForeColor = System.Drawing.Color.White;
            this.btnSil.Location = new System.Drawing.Point(20, 95);
            this.btnSil.Name = "btnSil";
            this.btnSil.Size = new System.Drawing.Size(135, 40);
            this.btnSil.TabIndex = 2;
            this.btnSil.Text = "Sil";
            this.btnSil.UseVisualStyleBackColor = false;
            this.btnSil.Click += new System.EventHandler(this.btnSil_Click);
            // 
            // btnGuncelle
            // 
            this.btnGuncelle.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(52)))), ((int)(((byte)(152)))), ((int)(((byte)(219)))));
            this.btnGuncelle.FlatAppearance.BorderSize = 0;
            this.btnGuncelle.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnGuncelle.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.btnGuncelle.ForeColor = System.Drawing.Color.White;
            this.btnGuncelle.Location = new System.Drawing.Point(170, 40);
            this.btnGuncelle.Name = "btnGuncelle";
            this.btnGuncelle.Size = new System.Drawing.Size(135, 40);
            this.btnGuncelle.TabIndex = 1;
            this.btnGuncelle.Text = "Güncelle";
            this.btnGuncelle.UseVisualStyleBackColor = false;
            this.btnGuncelle.Click += new System.EventHandler(this.btnGuncelle_Click);
            // 
            // btnEkle
            // 
            this.btnEkle.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(46)))), ((int)(((byte)(204)))), ((int)(((byte)(113)))));
            this.btnEkle.FlatAppearance.BorderSize = 0;
            this.btnEkle.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnEkle.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.btnEkle.ForeColor = System.Drawing.Color.White;
            this.btnEkle.Location = new System.Drawing.Point(20, 40);
            this.btnEkle.Name = "btnEkle";
            this.btnEkle.Size = new System.Drawing.Size(135, 40);
            this.btnEkle.TabIndex = 0;
            this.btnEkle.Text = "Ekle";
            this.btnEkle.UseVisualStyleBackColor = false;
            this.btnEkle.Click += new System.EventHandler(this.btnEkle_Click);
            // 
            // grpHareket
            // 
            this.grpHareket.BackColor = System.Drawing.Color.White;
            this.grpHareket.Controls.Add(this.btnEnCokMusteri);
            this.grpHareket.Controls.Add(this.btnHareketler);
            this.grpHareket.Controls.Add(this.btnUrunVer);
            this.grpHareket.Controls.Add(this.txtAdet);
            this.grpHareket.Controls.Add(this.lblAdet);
            this.grpHareket.Controls.Add(this.txtAlanKisi);
            this.grpHareket.Controls.Add(this.lblAlanKisi);
            this.grpHareket.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.grpHareket.Location = new System.Drawing.Point(810, 100);
            this.grpHareket.Name = "grpHareket";
            this.grpHareket.Size = new System.Drawing.Size(354, 290);
            this.grpHareket.TabIndex = 3;
            this.grpHareket.TabStop = false;
            this.grpHareket.Text = "Ürün Ver (Alan Kişi)";
            // 
            // btnHareketler
            // 
            this.btnHareketler.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(52)))), ((int)(((byte)(73)))), ((int)(((byte)(94)))));
            this.btnHareketler.FlatAppearance.BorderSize = 0;
            this.btnHareketler.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnHareketler.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.btnHareketler.ForeColor = System.Drawing.Color.White;
            this.btnHareketler.Location = new System.Drawing.Point(25, 185);
            this.btnHareketler.Name = "btnHareketler";
            this.btnHareketler.Size = new System.Drawing.Size(300, 38);
            this.btnHareketler.TabIndex = 5;
            this.btnHareketler.Text = "Hareket Listesi (Alan Kişiler)";
            this.btnHareketler.UseVisualStyleBackColor = false;
            this.btnHareketler.Click += new System.EventHandler(this.btnHareketler_Click);
            // 
            // btnUrunVer
            // 
            this.btnUrunVer.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(243)))), ((int)(((byte)(156)))), ((int)(((byte)(18)))));
            this.btnUrunVer.FlatAppearance.BorderSize = 0;
            this.btnUrunVer.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnUrunVer.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.btnUrunVer.ForeColor = System.Drawing.Color.White;
            this.btnUrunVer.Location = new System.Drawing.Point(25, 135);
            this.btnUrunVer.Name = "btnUrunVer";
            this.btnUrunVer.Size = new System.Drawing.Size(300, 40);
            this.btnUrunVer.TabIndex = 4;
            this.btnUrunVer.Text = "Ürünü Ver (Stoktan Düş)";
            this.btnUrunVer.UseVisualStyleBackColor = false;
            this.btnUrunVer.Click += new System.EventHandler(this.btnUrunVer_Click);
            // 
            // txtAdet
            // 
            this.txtAdet.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.txtAdet.Location = new System.Drawing.Point(110, 90);
            this.txtAdet.Name = "txtAdet";
            this.txtAdet.Size = new System.Drawing.Size(215, 27);
            this.txtAdet.TabIndex = 3;
            this.txtAdet.Text = "1";
            // 
            // lblAdet
            // 
            this.lblAdet.AutoSize = true;
            this.lblAdet.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblAdet.Location = new System.Drawing.Point(25, 93);
            this.lblAdet.Name = "lblAdet";
            this.lblAdet.Size = new System.Drawing.Size(44, 20);
            this.lblAdet.TabIndex = 2;
            this.lblAdet.Text = "Adet:";
            // 
            // txtAlanKisi
            // 
            this.txtAlanKisi.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.txtAlanKisi.Location = new System.Drawing.Point(110, 48);
            this.txtAlanKisi.Name = "txtAlanKisi";
            this.txtAlanKisi.Size = new System.Drawing.Size(215, 27);
            this.txtAlanKisi.TabIndex = 1;
            // 
            // lblAlanKisi
            // 
            this.lblAlanKisi.AutoSize = true;
            this.lblAlanKisi.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblAlanKisi.Location = new System.Drawing.Point(25, 51);
            this.lblAlanKisi.Name = "lblAlanKisi";
            this.lblAlanKisi.Size = new System.Drawing.Size(69, 20);
            this.lblAlanKisi.TabIndex = 0;
            this.lblAlanKisi.Text = "Alan Kişi:";
            // 
            // btnEnCokMusteri
            // 
            this.btnEnCokMusteri.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(22)))), ((int)(((byte)(160)))), ((int)(((byte)(133)))));
            this.btnEnCokMusteri.FlatAppearance.BorderSize = 0;
            this.btnEnCokMusteri.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnEnCokMusteri.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.btnEnCokMusteri.ForeColor = System.Drawing.Color.White;
            this.btnEnCokMusteri.Location = new System.Drawing.Point(25, 232);
            this.btnEnCokMusteri.Name = "btnEnCokMusteri";
            this.btnEnCokMusteri.Size = new System.Drawing.Size(300, 38);
            this.btnEnCokMusteri.TabIndex = 6;
            this.btnEnCokMusteri.Text = "En Çok Ürün Alan Müşteri";
            this.btnEnCokMusteri.UseVisualStyleBackColor = false;
            this.btnEnCokMusteri.Click += new System.EventHandler(this.btnEnCokMusteri_Click);
            // 
            // grpArama
            // 
            this.grpArama.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.grpArama.BackColor = System.Drawing.Color.White;
            this.grpArama.Controls.Add(this.btnTemizle);
            this.grpArama.Controls.Add(this.btnAra);
            this.grpArama.Controls.Add(this.txtAra);
            this.grpArama.Controls.Add(this.lblAra);
            this.grpArama.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.grpArama.Location = new System.Drawing.Point(20, 405);
            this.grpArama.Name = "grpArama";
            this.grpArama.Size = new System.Drawing.Size(1144, 75);
            this.grpArama.TabIndex = 4;
            this.grpArama.TabStop = false;
            this.grpArama.Text = "Arama";
            // 
            // btnAra
            // 
            this.btnAra.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(52)))), ((int)(((byte)(152)))), ((int)(((byte)(219)))));
            this.btnAra.FlatAppearance.BorderSize = 0;
            this.btnAra.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnAra.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.btnAra.ForeColor = System.Drawing.Color.White;
            this.btnAra.Location = new System.Drawing.Point(520, 28);
            this.btnAra.Name = "btnAra";
            this.btnAra.Size = new System.Drawing.Size(120, 32);
            this.btnAra.TabIndex = 2;
            this.btnAra.Text = "Ara";
            this.btnAra.UseVisualStyleBackColor = false;
            this.btnAra.Click += new System.EventHandler(this.btnAra_Click);
            // 
            // btnTemizle
            // 
            this.btnTemizle.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(243)))), ((int)(((byte)(156)))), ((int)(((byte)(18)))));
            this.btnTemizle.FlatAppearance.BorderSize = 0;
            this.btnTemizle.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnTemizle.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.btnTemizle.ForeColor = System.Drawing.Color.White;
            this.btnTemizle.Location = new System.Drawing.Point(660, 28);
            this.btnTemizle.Name = "btnTemizle";
            this.btnTemizle.Size = new System.Drawing.Size(140, 32);
            this.btnTemizle.TabIndex = 3;
            this.btnTemizle.Text = "Formu Temizle";
            this.btnTemizle.UseVisualStyleBackColor = false;
            this.btnTemizle.Click += new System.EventHandler(this.btnTemizle_Click);
            // 
            // txtAra
            // 
            this.txtAra.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.txtAra.Location = new System.Drawing.Point(170, 31);
            this.txtAra.Name = "txtAra";
            this.txtAra.Size = new System.Drawing.Size(330, 27);
            this.txtAra.TabIndex = 1;
            this.txtAra.TextChanged += new System.EventHandler(this.txtAra_TextChanged);
            // 
            // lblAra
            // 
            this.lblAra.AutoSize = true;
            this.lblAra.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblAra.Location = new System.Drawing.Point(20, 34);
            this.lblAra.Name = "lblAra";
            this.lblAra.Size = new System.Drawing.Size(131, 20);
            this.lblAra.TabIndex = 0;
            this.lblAra.Text = "Barkod / Ürün Adı:";
            // 
            // dgvUrunler
            // 
            this.dgvUrunler.AllowUserToAddRows = false;
            this.dgvUrunler.AllowUserToDeleteRows = false;
            dataGridViewCellStyle1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(245)))), ((int)(((byte)(247)))), ((int)(((byte)(250)))));
            this.dgvUrunler.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle1;
            this.dgvUrunler.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.dgvUrunler.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvUrunler.BackgroundColor = System.Drawing.Color.White;
            this.dgvUrunler.BorderStyle = System.Windows.Forms.BorderStyle.None;
            dataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle2.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(52)))), ((int)(((byte)(73)))), ((int)(((byte)(94)))));
            dataGridViewCellStyle2.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            dataGridViewCellStyle2.ForeColor = System.Drawing.Color.White;
            dataGridViewCellStyle2.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle2.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle2.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dgvUrunler.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle2;
            this.dgvUrunler.ColumnHeadersHeight = 38;
            this.dgvUrunler.EnableHeadersVisualStyles = false;
            this.dgvUrunler.Location = new System.Drawing.Point(20, 495);
            this.dgvUrunler.MultiSelect = false;
            this.dgvUrunler.Name = "dgvUrunler";
            this.dgvUrunler.ReadOnly = true;
            this.dgvUrunler.RowHeadersVisible = false;
            this.dgvUrunler.RowHeadersWidth = 51;
            this.dgvUrunler.RowTemplate.Height = 30;
            this.dgvUrunler.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvUrunler.Size = new System.Drawing.Size(1144, 240);
            this.dgvUrunler.TabIndex = 5;
            this.dgvUrunler.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvUrunler_CellClick);
            this.dgvUrunler.CellFormatting += new System.Windows.Forms.DataGridViewCellFormattingEventHandler(this.dgvUrunler_CellFormatting);
            // 
            // lblToplam
            // 
            this.lblToplam.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.lblToplam.AutoSize = true;
            this.lblToplam.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.lblToplam.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(44)))), ((int)(((byte)(62)))), ((int)(((byte)(80)))));
            this.lblToplam.Location = new System.Drawing.Point(20, 745);
            this.lblToplam.Name = "lblToplam";
            this.lblToplam.Size = new System.Drawing.Size(250, 21);
            this.lblToplam.TabIndex = 6;
            this.lblToplam.Text = "Toplam: 0 ürün | Toplam Stok: 0";
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(236)))), ((int)(((byte)(240)))), ((int)(((byte)(241)))));
            this.ClientSize = new System.Drawing.Size(1184, 781);
            this.Controls.Add(this.lblToplam);
            this.Controls.Add(this.dgvUrunler);
            this.Controls.Add(this.grpArama);
            this.Controls.Add(this.grpHareket);
            this.Controls.Add(this.grpIslemler);
            this.Controls.Add(this.grpUrunBilgi);
            this.Controls.Add(this.pnlHeader);
            this.MinimumSize = new System.Drawing.Size(1100, 700);
            this.Name = "Form1";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Gratis Otomasyonu";
            this.Load += new System.EventHandler(this.Form1_Load);
            this.pnlHeader.ResumeLayout(false);
            this.pnlHeader.PerformLayout();
            this.grpUrunBilgi.ResumeLayout(false);
            this.grpUrunBilgi.PerformLayout();
            this.grpIslemler.ResumeLayout(false);
            this.grpHareket.ResumeLayout(false);
            this.grpHareket.PerformLayout();
            this.grpArama.ResumeLayout(false);
            this.grpArama.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvUrunler)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Panel pnlHeader;
        private System.Windows.Forms.Label lblBaslikAlt;
        private System.Windows.Forms.Label lblBaslik;
        private System.Windows.Forms.GroupBox grpUrunBilgi;
        private System.Windows.Forms.Label lblBarkod;
        private System.Windows.Forms.Label lblUrunAdi;
        private System.Windows.Forms.Label lblMarka;
        private System.Windows.Forms.Label lblKategori;
        private System.Windows.Forms.Label lblFiyat;
        private System.Windows.Forms.Label lblStok;
        private System.Windows.Forms.TextBox txtBarkod;
        private System.Windows.Forms.TextBox txtUrunAdi;
        private System.Windows.Forms.TextBox txtMarka;
        private System.Windows.Forms.ComboBox cmbKategori;
        private System.Windows.Forms.TextBox txtFiyat;
        private System.Windows.Forms.TextBox txtStok;
        private System.Windows.Forms.GroupBox grpIslemler;
        private System.Windows.Forms.Button btnEkle;
        private System.Windows.Forms.Button btnGuncelle;
        private System.Windows.Forms.Button btnSil;
        private System.Windows.Forms.Button btnListele;
        private System.Windows.Forms.Button btnFiyatGecmisi;
        private System.Windows.Forms.Button btnCsvAktar;
        private System.Windows.Forms.GroupBox grpHareket;
        private System.Windows.Forms.Button btnHareketler;
        private System.Windows.Forms.Button btnEnCokMusteri;
        private System.Windows.Forms.Button btnUrunVer;
        private System.Windows.Forms.TextBox txtAdet;
        private System.Windows.Forms.Label lblAdet;
        private System.Windows.Forms.TextBox txtAlanKisi;
        private System.Windows.Forms.Label lblAlanKisi;
        private System.Windows.Forms.GroupBox grpArama;
        private System.Windows.Forms.Label lblAra;
        private System.Windows.Forms.TextBox txtAra;
        private System.Windows.Forms.Button btnAra;
        private System.Windows.Forms.Button btnTemizle;
        private System.Windows.Forms.DataGridView dgvUrunler;
        private System.Windows.Forms.Label lblToplam;
    }
}
