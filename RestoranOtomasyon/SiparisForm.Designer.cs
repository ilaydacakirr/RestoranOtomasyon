namespace RestoranOtomasyon
{
    partial class SiparisForm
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
            pnlUst = new Panel();
            btnAnaMenu = new Button();
            lblBaslik = new Label();
            pnlBilgi = new Panel();
            lblAdisyonNo = new Label();
            cmbFiltre = new ComboBox();
            txtGarson = new TextBox();
            nudKisi = new NumericUpDown();
            cmbMasa = new ComboBox();
            lblFiltreEt = new Label();
            lblGarsonEt = new Label();
            lblKisiEt = new Label();
            lblMasaEt = new Label();
            pnlMenu = new Panel();
            flpUrunler = new FlowLayoutPanel();
            btnKatTatli = new Button();
            btnKatIcecek = new Button();
            btnKatSalata = new Button();
            btnKatAna = new Button();
            btnKatCorba = new Button();
            pnlAdisyon = new Panel();
            btnNotEkle = new Button();
            btnSiparisKaydet = new Button();
            btnMutfak = new Button();
            btnBol = new Button();
            btnKalemCikar = new Button();
            lblToplam = new Label();
            lblUyari = new Label();
            txtNot = new TextBox();
            lblNotEt = new Label();
            lstAdisyon = new ListBox();
            lblAdisyonBaslik = new Label();
            pnlUst.SuspendLayout();
            pnlBilgi.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)nudKisi).BeginInit();
            pnlMenu.SuspendLayout();
            pnlAdisyon.SuspendLayout();
            SuspendLayout();
            // 
            // pnlUst
            // 
            pnlUst.BackColor = Color.FromArgb(255, 214, 224);
            pnlUst.Controls.Add(btnAnaMenu);
            pnlUst.Controls.Add(lblBaslik);
            pnlUst.Dock = DockStyle.Top;
            pnlUst.Location = new Point(0, 0);
            pnlUst.Name = "pnlUst";
            pnlUst.Size = new Size(1082, 60);
            pnlUst.TabIndex = 0;
            // 
            // btnAnaMenu
            // 
            btnAnaMenu.BackColor = Color.FromArgb(255, 250, 245);
            btnAnaMenu.Cursor = Cursors.Hand;
            btnAnaMenu.FlatAppearance.BorderSize = 0;
            btnAnaMenu.FlatStyle = FlatStyle.Flat;
            btnAnaMenu.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 162);
            btnAnaMenu.ForeColor = Color.FromArgb(90, 60, 80);
            btnAnaMenu.Location = new Point(960, 14);
            btnAnaMenu.Name = "btnAnaMenu";
            btnAnaMenu.Size = new Size(110, 32);
            btnAnaMenu.TabIndex = 2;
            btnAnaMenu.Text = "Ana Menü";
            btnAnaMenu.UseVisualStyleBackColor = false;
            // 
            // lblBaslik
            // 
            lblBaslik.AutoSize = true;
            lblBaslik.Font = new Font("Segoe UI", 18F, FontStyle.Bold, GraphicsUnit.Point, 162);
            lblBaslik.ForeColor = Color.FromArgb(90, 60, 80);
            lblBaslik.Location = new Point(20, 14);
            lblBaslik.Name = "lblBaslik";
            lblBaslik.Size = new Size(456, 41);
            lblBaslik.TabIndex = 0;
            lblBaslik.Text = "Panel 3  ·  Garson Sipariş Ekranı";
            // 
            // pnlBilgi
            // 
            pnlBilgi.BackColor = Color.White;
            pnlBilgi.Controls.Add(lblAdisyonNo);
            pnlBilgi.Controls.Add(cmbFiltre);
            pnlBilgi.Controls.Add(txtGarson);
            pnlBilgi.Controls.Add(nudKisi);
            pnlBilgi.Controls.Add(cmbMasa);
            pnlBilgi.Controls.Add(lblFiltreEt);
            pnlBilgi.Controls.Add(lblGarsonEt);
            pnlBilgi.Controls.Add(lblKisiEt);
            pnlBilgi.Controls.Add(lblMasaEt);
            pnlBilgi.Location = new Point(20, 75);
            pnlBilgi.Name = "pnlBilgi";
            pnlBilgi.Size = new Size(1044, 66);
            pnlBilgi.TabIndex = 1;
            // 
            // lblAdisyonNo
            // 
            lblAdisyonNo.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 162);
            lblAdisyonNo.ForeColor = Color.FromArgb(90, 60, 80);
            lblAdisyonNo.Location = new Point(865, 18);
            lblAdisyonNo.Name = "lblAdisyonNo";
            lblAdisyonNo.Size = new Size(160, 30);
            lblAdisyonNo.TabIndex = 8;
            lblAdisyonNo.Text = "Adisyon #1";
            lblAdisyonNo.TextAlign = ContentAlignment.MiddleRight;
            // 
            // cmbFiltre
            // 
            cmbFiltre.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbFiltre.FormattingEnabled = true;
            cmbFiltre.Location = new Point(475, 28);
            cmbFiltre.Name = "cmbFiltre";
            cmbFiltre.Size = new Size(180, 28);
            cmbFiltre.TabIndex = 7;
            // 
            // txtGarson
            // 
            txtGarson.Location = new Point(295, 28);
            txtGarson.Name = "txtGarson";
            txtGarson.Size = new Size(160, 27);
            txtGarson.TabIndex = 6;
            // 
            // nudKisi
            // 
            nudKisi.Location = new Point(175, 28);
            nudKisi.Maximum = new decimal(new int[] { 20, 0, 0, 0 });
            nudKisi.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            nudKisi.Name = "nudKisi";
            nudKisi.Size = new Size(100, 27);
            nudKisi.TabIndex = 5;
            nudKisi.Value = new decimal(new int[] { 1, 0, 0, 0 });
            // 
            // cmbMasa
            // 
            cmbMasa.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbMasa.FormattingEnabled = true;
            cmbMasa.Location = new Point(15, 28);
            cmbMasa.Name = "cmbMasa";
            cmbMasa.Size = new Size(140, 28);
            cmbMasa.TabIndex = 4;
            // 
            // lblFiltreEt
            // 
            lblFiltreEt.AutoSize = true;
            lblFiltreEt.Font = new Font("Segoe UI", 8F);
            lblFiltreEt.ForeColor = Color.FromArgb(130, 120, 140);
            lblFiltreEt.Location = new Point(475, 10);
            lblFiltreEt.Name = "lblFiltreEt";
            lblFiltreEt.Size = new Size(91, 19);
            lblFiltreEt.TabIndex = 3;
            lblFiltreEt.Text = "Alerjen filtresi";
            // 
            // lblGarsonEt
            // 
            lblGarsonEt.AutoSize = true;
            lblGarsonEt.Font = new Font("Segoe UI", 8F);
            lblGarsonEt.ForeColor = Color.FromArgb(130, 120, 140);
            lblGarsonEt.Location = new Point(295, 10);
            lblGarsonEt.Name = "lblGarsonEt";
            lblGarsonEt.Size = new Size(53, 19);
            lblGarsonEt.TabIndex = 2;
            lblGarsonEt.Text = "Garson";
            // 
            // lblKisiEt
            // 
            lblKisiEt.AutoSize = true;
            lblKisiEt.Font = new Font("Segoe UI", 8F);
            lblKisiEt.ForeColor = Color.FromArgb(130, 120, 140);
            lblKisiEt.Location = new Point(175, 10);
            lblKisiEt.Name = "lblKisiEt";
            lblKisiEt.Size = new Size(66, 19);
            lblKisiEt.TabIndex = 1;
            lblKisiEt.Text = "Kişi Sayısı";
            // 
            // lblMasaEt
            // 
            lblMasaEt.AutoSize = true;
            lblMasaEt.Font = new Font("Segoe UI", 8F);
            lblMasaEt.ForeColor = Color.FromArgb(130, 120, 140);
            lblMasaEt.Location = new Point(15, 10);
            lblMasaEt.Name = "lblMasaEt";
            lblMasaEt.Size = new Size(42, 19);
            lblMasaEt.TabIndex = 0;
            lblMasaEt.Text = "Masa";
            // 
            // pnlMenu
            // 
            pnlMenu.BackColor = Color.White;
            pnlMenu.Controls.Add(flpUrunler);
            pnlMenu.Controls.Add(btnKatTatli);
            pnlMenu.Controls.Add(btnKatIcecek);
            pnlMenu.Controls.Add(btnKatSalata);
            pnlMenu.Controls.Add(btnKatAna);
            pnlMenu.Controls.Add(btnKatCorba);
            pnlMenu.Location = new Point(20, 155);
            pnlMenu.Name = "pnlMenu";
            pnlMenu.Size = new Size(650, 485);
            pnlMenu.TabIndex = 2;
            // 
            // flpUrunler
            // 
            flpUrunler.AutoScroll = true;
            flpUrunler.Location = new Point(15, 58);
            flpUrunler.Name = "flpUrunler";
            flpUrunler.Size = new Size(620, 415);
            flpUrunler.TabIndex = 5;
            // 
            // btnKatTatli
            // 
            btnKatTatli.BackColor = Color.FromArgb(255, 214, 224);
            btnKatTatli.Cursor = Cursors.Hand;
            btnKatTatli.FlatAppearance.BorderSize = 0;
            btnKatTatli.FlatStyle = FlatStyle.Flat;
            btnKatTatli.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold);
            btnKatTatli.ForeColor = Color.FromArgb(150, 60, 100);
            btnKatTatli.Location = new Point(511, 12);
            btnKatTatli.Name = "btnKatTatli";
            btnKatTatli.Size = new Size(118, 34);
            btnKatTatli.TabIndex = 4;
            btnKatTatli.Text = "Tatlı";
            btnKatTatli.UseVisualStyleBackColor = false;
            // 
            // btnKatIcecek
            // 
            btnKatIcecek.BackColor = Color.FromArgb(175, 210, 255);
            btnKatIcecek.Cursor = Cursors.Hand;
            btnKatIcecek.FlatAppearance.BorderSize = 0;
            btnKatIcecek.FlatStyle = FlatStyle.Flat;
            btnKatIcecek.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold);
            btnKatIcecek.ForeColor = Color.FromArgb(40, 80, 160);
            btnKatIcecek.Location = new Point(387, 12);
            btnKatIcecek.Name = "btnKatIcecek";
            btnKatIcecek.Size = new Size(118, 34);
            btnKatIcecek.TabIndex = 3;
            btnKatIcecek.Text = "İçecek";
            btnKatIcecek.UseVisualStyleBackColor = false;
            // 
            // btnKatSalata
            // 
            btnKatSalata.BackColor = Color.FromArgb(214, 240, 190);
            btnKatSalata.Cursor = Cursors.Hand;
            btnKatSalata.FlatAppearance.BorderSize = 0;
            btnKatSalata.FlatStyle = FlatStyle.Flat;
            btnKatSalata.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold);
            btnKatSalata.ForeColor = Color.FromArgb(60, 110, 30);
            btnKatSalata.Location = new Point(263, 12);
            btnKatSalata.Name = "btnKatSalata";
            btnKatSalata.Size = new Size(118, 34);
            btnKatSalata.TabIndex = 2;
            btnKatSalata.Text = "Salata";
            btnKatSalata.UseVisualStyleBackColor = false;
            // 
            // btnKatAna
            // 
            btnKatAna.BackColor = Color.FromArgb(178, 235, 200);
            btnKatAna.Cursor = Cursors.Hand;
            btnKatAna.FlatAppearance.BorderSize = 0;
            btnKatAna.FlatStyle = FlatStyle.Flat;
            btnKatAna.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold);
            btnKatAna.ForeColor = Color.FromArgb(34, 120, 70);
            btnKatAna.Location = new Point(139, 12);
            btnKatAna.Name = "btnKatAna";
            btnKatAna.Size = new Size(118, 34);
            btnKatAna.TabIndex = 1;
            btnKatAna.Text = "Ana Yemek";
            btnKatAna.UseVisualStyleBackColor = false;
            // 
            // btnKatCorba
            // 
            btnKatCorba.BackColor = Color.FromArgb(255, 214, 165);
            btnKatCorba.Cursor = Cursors.Hand;
            btnKatCorba.FlatAppearance.BorderSize = 0;
            btnKatCorba.FlatStyle = FlatStyle.Flat;
            btnKatCorba.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold);
            btnKatCorba.ForeColor = Color.FromArgb(175, 90, 20);
            btnKatCorba.Location = new Point(15, 12);
            btnKatCorba.Name = "btnKatCorba";
            btnKatCorba.Size = new Size(118, 34);
            btnKatCorba.TabIndex = 0;
            btnKatCorba.Text = "Çorbalar";
            btnKatCorba.UseVisualStyleBackColor = false;
            // 
            // pnlAdisyon
            // 
            pnlAdisyon.BackColor = Color.White;
            pnlAdisyon.Controls.Add(btnNotEkle);
            pnlAdisyon.Controls.Add(btnSiparisKaydet);
            pnlAdisyon.Controls.Add(btnMutfak);
            pnlAdisyon.Controls.Add(btnBol);
            pnlAdisyon.Controls.Add(btnKalemCikar);
            pnlAdisyon.Controls.Add(lblToplam);
            pnlAdisyon.Controls.Add(lblUyari);
            pnlAdisyon.Controls.Add(txtNot);
            pnlAdisyon.Controls.Add(lblNotEt);
            pnlAdisyon.Controls.Add(lstAdisyon);
            pnlAdisyon.Controls.Add(lblAdisyonBaslik);
            pnlAdisyon.Location = new Point(685, 155);
            pnlAdisyon.Name = "pnlAdisyon";
            pnlAdisyon.Size = new Size(379, 485);
            pnlAdisyon.TabIndex = 3;
            // 
            // btnNotEkle
            // 
            btnNotEkle.BackColor = Color.DarkOrange;
            btnNotEkle.Cursor = Cursors.Hand;
            btnNotEkle.FlatAppearance.BorderSize = 0;
            btnNotEkle.FlatStyle = FlatStyle.Flat;
            btnNotEkle.Font = new Font("Segoe UI", 6F, FontStyle.Bold);
            btnNotEkle.ForeColor = Color.Black;
            btnNotEkle.Location = new Point(251, 306);
            btnNotEkle.Name = "btnNotEkle";
            btnNotEkle.Size = new Size(109, 30);
            btnNotEkle.TabIndex = 10;
            btnNotEkle.Text = "Notu Ekle";
            btnNotEkle.UseVisualStyleBackColor = false;
            // 
            // btnSiparisKaydet
            // 
            btnSiparisKaydet.BackColor = Color.FromArgb(140, 220, 205);
            btnSiparisKaydet.Cursor = Cursors.Hand;
            btnSiparisKaydet.FlatAppearance.BorderSize = 0;
            btnSiparisKaydet.FlatStyle = FlatStyle.Flat;
            btnSiparisKaydet.Font = new Font("Segoe UI", 6F, FontStyle.Bold);
            btnSiparisKaydet.ForeColor = Color.FromArgb(20, 90, 80);
            btnSiparisKaydet.Location = new Point(251, 440);
            btnSiparisKaydet.Name = "btnSiparisKaydet";
            btnSiparisKaydet.Size = new Size(112, 40);
            btnSiparisKaydet.TabIndex = 9;
            btnSiparisKaydet.Text = "Siparişi Kaydet";
            btnSiparisKaydet.UseVisualStyleBackColor = false;
            // 
            // btnMutfak
            // 
            btnMutfak.BackColor = Color.FromArgb(255, 214, 165);
            btnMutfak.Cursor = Cursors.Hand;
            btnMutfak.FlatAppearance.BorderSize = 0;
            btnMutfak.FlatStyle = FlatStyle.Flat;
            btnMutfak.Font = new Font("Segoe UI", 6F, FontStyle.Bold);
            btnMutfak.ForeColor = Color.FromArgb(175, 90, 20);
            btnMutfak.Location = new Point(133, 440);
            btnMutfak.Name = "btnMutfak";
            btnMutfak.Size = new Size(112, 40);
            btnMutfak.TabIndex = 8;
            btnMutfak.Text = "Mutfağa Gönder";
            btnMutfak.UseVisualStyleBackColor = false;
            // 
            // btnBol
            // 
            btnBol.BackColor = Color.FromArgb(175, 210, 255);
            btnBol.Cursor = Cursors.Hand;
            btnBol.FlatAppearance.BorderSize = 0;
            btnBol.FlatStyle = FlatStyle.Flat;
            btnBol.Font = new Font("Segoe UI", 6F, FontStyle.Bold);
            btnBol.ForeColor = Color.FromArgb(40, 80, 160);
            btnBol.Location = new Point(15, 440);
            btnBol.Name = "btnBol";
            btnBol.Size = new Size(112, 40);
            btnBol.TabIndex = 7;
            btnBol.Text = "Bölerek Öde";
            btnBol.UseVisualStyleBackColor = false;
            btnBol.Click += btnBol_Click_1;
            // 
            // btnKalemCikar
            // 
            btnKalemCikar.BackColor = Color.FromArgb(255, 179, 179);
            btnKalemCikar.Cursor = Cursors.Hand;
            btnKalemCikar.FlatAppearance.BorderSize = 0;
            btnKalemCikar.FlatStyle = FlatStyle.Flat;
            btnKalemCikar.Font = new Font("Segoe UI", 8F, FontStyle.Bold);
            btnKalemCikar.ForeColor = Color.FromArgb(160, 40, 40);
            btnKalemCikar.Location = new Point(15, 248);
            btnKalemCikar.Name = "btnKalemCikar";
            btnKalemCikar.Size = new Size(349, 30);
            btnKalemCikar.TabIndex = 6;
            btnKalemCikar.Text = "Seçiliyi Çıkar";
            btnKalemCikar.UseVisualStyleBackColor = false;
            // 
            // lblToplam
            // 
            lblToplam.Font = new Font("Segoe UI", 13.8F, FontStyle.Bold, GraphicsUnit.Point, 162);
            lblToplam.ForeColor = Color.FromArgb(90, 60, 80);
            lblToplam.Location = new Point(15, 392);
            lblToplam.Name = "lblToplam";
            lblToplam.Size = new Size(349, 34);
            lblToplam.TabIndex = 5;
            lblToplam.Text = "Toplam: 0,00 TL";
            lblToplam.TextAlign = ContentAlignment.MiddleRight;
            // 
            // lblUyari
            // 
            lblUyari.BackColor = Color.FromArgb(255, 240, 214);
            lblUyari.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 162);
            lblUyari.ForeColor = Color.FromArgb(175, 90, 20);
            lblUyari.Location = new Point(15, 340);
            lblUyari.Name = "lblUyari";
            lblUyari.Size = new Size(349, 44);
            lblUyari.TabIndex = 4;
            lblUyari.Text = "label1";
            lblUyari.TextAlign = ContentAlignment.MiddleLeft;
            lblUyari.Visible = false;
            // 
            // txtNot
            // 
            txtNot.Font = new Font("Segoe UI", 10F);
            txtNot.Location = new Point(15, 306);
            txtNot.Name = "txtNot";
            txtNot.Size = new Size(230, 30);
            txtNot.TabIndex = 3;
            // 
            // lblNotEt
            // 
            lblNotEt.AutoSize = true;
            lblNotEt.Font = new Font("Segoe UI", 8F);
            lblNotEt.ForeColor = Color.FromArgb(130, 120, 140);
            lblNotEt.Location = new Point(15, 288);
            lblNotEt.Name = "lblNotEt";
            lblNotEt.Size = new Size(83, 19);
            lblNotEt.TabIndex = 2;
            lblNotEt.Text = "Sipariş Notu";
            // 
            // lstAdisyon
            // 
            lstAdisyon.BackColor = Color.FromArgb(255, 250, 245);
            lstAdisyon.BorderStyle = BorderStyle.None;
            lstAdisyon.Font = new Font("Segoe UI", 10F);
            lstAdisyon.FormattingEnabled = true;
            lstAdisyon.Location = new Point(15, 42);
            lstAdisyon.Name = "lstAdisyon";
            lstAdisyon.Size = new Size(349, 184);
            lstAdisyon.TabIndex = 1;
            // 
            // lblAdisyonBaslik
            // 
            lblAdisyonBaslik.AutoSize = true;
            lblAdisyonBaslik.Font = new Font("Segoe UI", 10.8F, FontStyle.Bold, GraphicsUnit.Point, 162);
            lblAdisyonBaslik.ForeColor = Color.FromArgb(90, 60, 80);
            lblAdisyonBaslik.Location = new Point(15, 12);
            lblAdisyonBaslik.Name = "lblAdisyonBaslik";
            lblAdisyonBaslik.Size = new Size(81, 25);
            lblAdisyonBaslik.TabIndex = 0;
            lblAdisyonBaslik.Text = "Adisyon";
            // 
            // SiparisForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(255, 250, 245);
            ClientSize = new Size(1082, 653);
            Controls.Add(pnlAdisyon);
            Controls.Add(pnlMenu);
            Controls.Add(pnlBilgi);
            Controls.Add(pnlUst);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            Name = "SiparisForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Garson Sipariş Ekranı";
            pnlUst.ResumeLayout(false);
            pnlUst.PerformLayout();
            pnlBilgi.ResumeLayout(false);
            pnlBilgi.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)nudKisi).EndInit();
            pnlMenu.ResumeLayout(false);
            pnlAdisyon.ResumeLayout(false);
            pnlAdisyon.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private Panel pnlUst;
        private Label lblBaslik;
        private Button btnAnaMenu;
        private Panel pnlBilgi;
        private Label lblKisiEt;
        private Label lblMasaEt;
        private NumericUpDown nudKisi;
        private ComboBox cmbMasa;
        private Label lblFiltreEt;
        private Label lblGarsonEt;
        private Label lblAdisyonNo;
        private ComboBox cmbFiltre;
        private TextBox txtGarson;
        private Panel pnlMenu;
        private Button btnKatAna;
        private Button btnKatCorba;
        private Button btnKatIcecek;
        private Button btnKatSalata;
        private Button btnKatTatli;
        private FlowLayoutPanel flpUrunler;
        private Panel pnlAdisyon;
        private ListBox lstAdisyon;
        private Label lblAdisyonBaslik;
        private Label lblUyari;
        private TextBox txtNot;
        private Label lblNotEt;
        private Label lblToplam;
        private Button btnMutfak;
        private Button btnBol;
        private Button btnKalemCikar;
        private Button btnSiparisKaydet;
        private Button btnNotEkle;
    }
}