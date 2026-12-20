namespace GratisOtomasyonu
{
    partial class Form1
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.lblBarkod = new System.Windows.Forms.Label();
            this.lblUrunAdi = new System.Windows.Forms.Label();
            this.lblMarka = new System.Windows.Forms.Label();
            this.lblFiyat = new System.Windows.Forms.Label();
            this.lblStok = new System.Windows.Forms.Label();
            this.txtBarkod = new System.Windows.Forms.TextBox();
            this.txtUrunAdi = new System.Windows.Forms.TextBox();
            this.txtMarka = new System.Windows.Forms.TextBox();
            this.txtFiyat = new System.Windows.Forms.TextBox();
            this.txtStok = new System.Windows.Forms.TextBox();
            this.btnEkle = new System.Windows.Forms.Button();
            this.btnGuncelle = new System.Windows.Forms.Button();
            this.btnSil = new System.Windows.Forms.Button();
            this.btnListele = new System.Windows.Forms.Button();
            this.dgvUrunler = new System.Windows.Forms.DataGridView();
            this.lblAra = new System.Windows.Forms.Label();
            this.txtAra = new System.Windows.Forms.TextBox();
            this.btnAra = new System.Windows.Forms.Button();
            this.btnFiyatGecmisi = new System.Windows.Forms.Button();
            this.btnCsvAktar = new System.Windows.Forms.Button();
            this.lblToplam = new System.Windows.Forms.Label();
            this.grpHareket = new System.Windows.Forms.GroupBox();
            this.btnHareketler = new System.Windows.Forms.Button();
            this.btnUrunVer = new System.Windows.Forms.Button();
            this.txtAdet = new System.Windows.Forms.TextBox();
            this.lblAdet = new System.Windows.Forms.Label();
            this.txtAlanKisi = new System.Windows.Forms.TextBox();
            this.lblAlanKisi = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.dgvUrunler)).BeginInit();
            this.grpHareket.SuspendLayout();
            this.SuspendLayout();
            // 
            // lblBarkod
            // 
            this.lblBarkod.AutoSize = true;
            this.lblBarkod.Location = new System.Drawing.Point(30, 30);
            this.lblBarkod.Name = "lblBarkod";
            this.lblBarkod.Size = new System.Drawing.Size(52, 17);
            this.lblBarkod.TabIndex = 0;
            this.lblBarkod.Text = "Barkod:";
            // 
            // lblUrunAdi
            // 
            this.lblUrunAdi.AutoSize = true;
            this.lblUrunAdi.Location = new System.Drawing.Point(30, 65);
            this.lblUrunAdi.Name = "lblUrunAdi";
            this.lblUrunAdi.Size = new System.Drawing.Size(60, 17);
            this.lblUrunAdi.TabIndex = 1;
            this.lblUrunAdi.Text = "Ürün Adı:";
            // 
            // lblMarka
            // 
            this.lblMarka.AutoSize = true;
            this.lblMarka.Location = new System.Drawing.Point(30, 100);
            this.lblMarka.Name = "lblMarka";
            this.lblMarka.Size = new System.Drawing.Size(50, 17);
            this.lblMarka.TabIndex = 2;
            this.lblMarka.Text = "Marka:";
            // 
            // lblFiyat
            // 
            this.lblFiyat.AutoSize = true;
            this.lblFiyat.Location = new System.Drawing.Point(30, 135);
            this.lblFiyat.Name = "lblFiyat";
            this.lblFiyat.Size = new System.Drawing.Size(40, 17);
            this.lblFiyat.TabIndex = 3;
            this.lblFiyat.Text = "Fiyat:";
            // 
            // lblStok
            // 
            this.lblStok.AutoSize = true;
            this.lblStok.Location = new System.Drawing.Point(30, 170);
            this.lblStok.Name = "lblStok";
            this.lblStok.Size = new System.Drawing.Size(38, 17);
            this.lblStok.TabIndex = 4;
            this.lblStok.Text = "Stok:";
            // 
            // txtBarkod
            // 
            this.txtBarkod.Location = new System.Drawing.Point(110, 27);
            this.txtBarkod.Name = "txtBarkod";
            this.txtBarkod.Size = new System.Drawing.Size(220, 22);
            this.txtBarkod.TabIndex = 5;
            this.txtBarkod.Leave += new System.EventHandler(this.txtBarkod_Leave);
            // 
            // txtUrunAdi
            // 
            this.txtUrunAdi.Location = new System.Drawing.Point(110, 62);
            this.txtUrunAdi.Name = "txtUrunAdi";
            this.txtUrunAdi.Size = new System.Drawing.Size(220, 22);
            this.txtUrunAdi.TabIndex = 6;
            // 
            // txtMarka
            // 
            this.txtMarka.Location = new System.Drawing.Point(110, 97);
            this.txtMarka.Name = "txtMarka";
            this.txtMarka.Size = new System.Drawing.Size(220, 22);
            this.txtMarka.TabIndex = 7;
            // 
            // txtFiyat
            // 
            this.txtFiyat.Location = new System.Drawing.Point(110, 132);
            this.txtFiyat.Name = "txtFiyat";
            this.txtFiyat.Size = new System.Drawing.Size(220, 22);
            this.txtFiyat.TabIndex = 8;
            // 
            // txtStok
            // 
            this.txtStok.Location = new System.Drawing.Point(110, 167);
            this.txtStok.Name = "txtStok";
            this.txtStok.Size = new System.Drawing.Size(220, 22);
            this.txtStok.TabIndex = 9;
            // 
            // btnEkle
            // 
            this.btnEkle.Location = new System.Drawing.Point(370, 25);
            this.btnEkle.Name = "btnEkle";
            this.btnEkle.Size = new System.Drawing.Size(110, 30);
            this.btnEkle.TabIndex = 10;
            this.btnEkle.Text = "Ekle";
            this.btnEkle.UseVisualStyleBackColor = true;
            this.btnEkle.Click += new System.EventHandler(this.btnEkle_Click);
            // 
            // btnGuncelle
            // 
            this.btnGuncelle.Location = new System.Drawing.Point(370, 61);
            this.btnGuncelle.Name = "btnGuncelle";
            this.btnGuncelle.Size = new System.Drawing.Size(110, 30);
            this.btnGuncelle.TabIndex = 11;
            this.btnGuncelle.Text = "Güncelle";
            this.btnGuncelle.UseVisualStyleBackColor = true;
            this.btnGuncelle.Click += new System.EventHandler(this.btnGuncelle_Click);
            // 
            // btnSil
            // 
            this.btnSil.Location = new System.Drawing.Point(370, 97);
            this.btnSil.Name = "btnSil";
            this.btnSil.Size = new System.Drawing.Size(110, 30);
            this.btnSil.TabIndex = 12;
            this.btnSil.Text = "Sil";
            this.btnSil.UseVisualStyleBackColor = true;
            this.btnSil.Click += new System.EventHandler(this.btnSil_Click);
            // 
            // btnListele
            // 
            this.btnListele.Location = new System.Drawing.Point(370, 133);
            this.btnListele.Name = "btnListele";
            this.btnListele.Size = new System.Drawing.Size(110, 30);
            this.btnListele.TabIndex = 13;
            this.btnListele.Text = "Listele";
            this.btnListele.UseVisualStyleBackColor = true;
            this.btnListele.Click += new System.EventHandler(this.btnListele_Click);
            // 
            // dgvUrunler
            // 
            this.dgvUrunler.AllowUserToAddRows = false;
            this.dgvUrunler.AllowUserToDeleteRows = false;
            this.dgvUrunler.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom)
            | System.Windows.Forms.AnchorStyles.Left)
            | System.Windows.Forms.AnchorStyles.Right)));
            this.dgvUrunler.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvUrunler.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvUrunler.Location = new System.Drawing.Point(30, 300);
            this.dgvUrunler.MultiSelect = false;
            this.dgvUrunler.Name = "dgvUrunler";
            this.dgvUrunler.ReadOnly = true;
            this.dgvUrunler.RowHeadersWidth = 51;
            this.dgvUrunler.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvUrunler.Size = new System.Drawing.Size(980, 250);
            this.dgvUrunler.TabIndex = 21;
            this.dgvUrunler.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvUrunler_CellClick);
            this.dgvUrunler.CellFormatting += new System.Windows.Forms.DataGridViewCellFormattingEventHandler(this.dgvUrunler_CellFormatting);
            // 
            // lblAra
            // 
            this.lblAra.AutoSize = true;
            this.lblAra.Location = new System.Drawing.Point(30, 265);
            this.lblAra.Name = "lblAra";
            this.lblAra.Size = new System.Drawing.Size(32, 17);
            this.lblAra.TabIndex = 14;
            this.lblAra.Text = "Ara:";
            // 
            // txtAra
            // 
            this.txtAra.Location = new System.Drawing.Point(110, 262);
            this.txtAra.Name = "txtAra";
            this.txtAra.Size = new System.Drawing.Size(260, 22);
            this.txtAra.TabIndex = 15;
            this.txtAra.TextChanged += new System.EventHandler(this.txtAra_TextChanged);
            // 
            // btnAra
            // 
            this.btnAra.Location = new System.Drawing.Point(380, 258);
            this.btnAra.Name = "btnAra";
            this.btnAra.Size = new System.Drawing.Size(100, 30);
            this.btnAra.TabIndex = 16;
            this.btnAra.Text = "Ara";
            this.btnAra.UseVisualStyleBackColor = true;
            this.btnAra.Click += new System.EventHandler(this.btnAra_Click);
            // 
            // btnFiyatGecmisi
            // 
            this.btnFiyatGecmisi.Location = new System.Drawing.Point(520, 25);
            this.btnFiyatGecmisi.Name = "btnFiyatGecmisi";
            this.btnFiyatGecmisi.Size = new System.Drawing.Size(150, 30);
            this.btnFiyatGecmisi.TabIndex = 17;
            this.btnFiyatGecmisi.Text = "Fiyat Geçmişi";
            this.btnFiyatGecmisi.UseVisualStyleBackColor = true;
            this.btnFiyatGecmisi.Click += new System.EventHandler(this.btnFiyatGecmisi_Click);
            // 
            // btnCsvAktar
            // 
            this.btnCsvAktar.Location = new System.Drawing.Point(520, 61);
            this.btnCsvAktar.Name = "btnCsvAktar";
            this.btnCsvAktar.Size = new System.Drawing.Size(150, 30);
            this.btnCsvAktar.TabIndex = 18;
            this.btnCsvAktar.Text = "CSV Aktar";
            this.btnCsvAktar.UseVisualStyleBackColor = true;
            this.btnCsvAktar.Click += new System.EventHandler(this.btnCsvAktar_Click);
            // 
            // lblToplam
            // 
            this.lblToplam.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.lblToplam.AutoSize = true;
            this.lblToplam.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8F, System.Drawing.FontStyle.Bold);
            this.lblToplam.Location = new System.Drawing.Point(30, 562);
            this.lblToplam.Name = "lblToplam";
            this.lblToplam.Size = new System.Drawing.Size(262, 17);
            this.lblToplam.TabIndex = 22;
            this.lblToplam.Text = "Toplam: 0 ürün | Toplam Stok: 0";
            // 
            // grpHareket
            // 
            this.grpHareket.Controls.Add(this.btnHareketler);
            this.grpHareket.Controls.Add(this.btnUrunVer);
            this.grpHareket.Controls.Add(this.txtAdet);
            this.grpHareket.Controls.Add(this.lblAdet);
            this.grpHareket.Controls.Add(this.txtAlanKisi);
            this.grpHareket.Controls.Add(this.lblAlanKisi);
            this.grpHareket.Location = new System.Drawing.Point(700, 20);
            this.grpHareket.Name = "grpHareket";
            this.grpHareket.Size = new System.Drawing.Size(310, 220);
            this.grpHareket.TabIndex = 20;
            this.grpHareket.TabStop = false;
            this.grpHareket.Text = "Ürün Ver (Alan Kişi)";
            // 
            // btnHareketler
            // 
            this.btnHareketler.Location = new System.Drawing.Point(20, 170);
            this.btnHareketler.Name = "btnHareketler";
            this.btnHareketler.Size = new System.Drawing.Size(260, 30);
            this.btnHareketler.TabIndex = 5;
            this.btnHareketler.Text = "Hareket Listesi (Alan Kişiler)";
            this.btnHareketler.UseVisualStyleBackColor = true;
            this.btnHareketler.Click += new System.EventHandler(this.btnHareketler_Click);
            // 
            // btnUrunVer
            // 
            this.btnUrunVer.Location = new System.Drawing.Point(20, 130);
            this.btnUrunVer.Name = "btnUrunVer";
            this.btnUrunVer.Size = new System.Drawing.Size(260, 30);
            this.btnUrunVer.TabIndex = 4;
            this.btnUrunVer.Text = "Ürünü Ver (Stoktan Düş)";
            this.btnUrunVer.UseVisualStyleBackColor = true;
            this.btnUrunVer.Click += new System.EventHandler(this.btnUrunVer_Click);
            // 
            // txtAdet
            // 
            this.txtAdet.Location = new System.Drawing.Point(100, 75);
            this.txtAdet.Name = "txtAdet";
            this.txtAdet.Size = new System.Drawing.Size(180, 22);
            this.txtAdet.TabIndex = 3;
            this.txtAdet.Text = "1";
            // 
            // lblAdet
            // 
            this.lblAdet.AutoSize = true;
            this.lblAdet.Location = new System.Drawing.Point(20, 78);
            this.lblAdet.Name = "lblAdet";
            this.lblAdet.Size = new System.Drawing.Size(41, 17);
            this.lblAdet.TabIndex = 2;
            this.lblAdet.Text = "Adet:";
            // 
            // txtAlanKisi
            // 
            this.txtAlanKisi.Location = new System.Drawing.Point(100, 35);
            this.txtAlanKisi.Name = "txtAlanKisi";
            this.txtAlanKisi.Size = new System.Drawing.Size(180, 22);
            this.txtAlanKisi.TabIndex = 1;
            // 
            // lblAlanKisi
            // 
            this.lblAlanKisi.AutoSize = true;
            this.lblAlanKisi.Location = new System.Drawing.Point(20, 38);
            this.lblAlanKisi.Name = "lblAlanKisi";
            this.lblAlanKisi.Size = new System.Drawing.Size(66, 17);
            this.lblAlanKisi.TabIndex = 0;
            this.lblAlanKisi.Text = "Alan Kişi:";
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1040, 590);
            this.Controls.Add(this.grpHareket);
            this.Controls.Add(this.lblToplam);
            this.Controls.Add(this.btnCsvAktar);
            this.Controls.Add(this.btnFiyatGecmisi);
            this.Controls.Add(this.btnAra);
            this.Controls.Add(this.txtAra);
            this.Controls.Add(this.lblAra);
            this.Controls.Add(this.dgvUrunler);
            this.Controls.Add(this.btnListele);
            this.Controls.Add(this.btnSil);
            this.Controls.Add(this.btnGuncelle);
            this.Controls.Add(this.btnEkle);
            this.Controls.Add(this.txtStok);
            this.Controls.Add(this.txtFiyat);
            this.Controls.Add(this.txtMarka);
            this.Controls.Add(this.txtUrunAdi);
            this.Controls.Add(this.txtBarkod);
            this.Controls.Add(this.lblStok);
            this.Controls.Add(this.lblFiyat);
            this.Controls.Add(this.lblMarka);
            this.Controls.Add(this.lblUrunAdi);
            this.Controls.Add(this.lblBarkod);
            this.Name = "Form1";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Ürün Yönetimi - Gratis Otomasyonu";
            this.Load += new System.EventHandler(this.Form1_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dgvUrunler)).EndInit();
            this.grpHareket.ResumeLayout(false);
            this.grpHareket.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lblBarkod;
        private System.Windows.Forms.Label lblUrunAdi;
        private System.Windows.Forms.Label lblMarka;
        private System.Windows.Forms.Label lblFiyat;
        private System.Windows.Forms.Label lblStok;
        private System.Windows.Forms.TextBox txtBarkod;
        private System.Windows.Forms.TextBox txtUrunAdi;
        private System.Windows.Forms.TextBox txtMarka;
        private System.Windows.Forms.TextBox txtFiyat;
        private System.Windows.Forms.TextBox txtStok;
        private System.Windows.Forms.Button btnEkle;
        private System.Windows.Forms.Button btnGuncelle;
        private System.Windows.Forms.Button btnSil;
        private System.Windows.Forms.Button btnListele;
        private System.Windows.Forms.DataGridView dgvUrunler;
        private System.Windows.Forms.Label lblAra;
        private System.Windows.Forms.TextBox txtAra;
        private System.Windows.Forms.Button btnAra;
        private System.Windows.Forms.Button btnFiyatGecmisi;
        private System.Windows.Forms.Button btnCsvAktar;
        private System.Windows.Forms.Label lblToplam;
        private System.Windows.Forms.GroupBox grpHareket;
        private System.Windows.Forms.Button btnHareketler;
        private System.Windows.Forms.Button btnUrunVer;
        private System.Windows.Forms.TextBox txtAdet;
        private System.Windows.Forms.Label lblAdet;
        private System.Windows.Forms.TextBox txtAlanKisi;
        private System.Windows.Forms.Label lblAlanKisi;
    }
}
