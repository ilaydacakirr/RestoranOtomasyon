namespace RestoranOtomasyon
{
    partial class MenuForm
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
            lblBaslik = new Label();
            pnlUrun = new Panel();
            btnTemizle = new Button();
            btnUrunKaydet = new Button();
            btnIcerikSil = new Button();
            btnIcerikEkle = new Button();
            lblOzet = new Label();
            cmbIcerik = new ComboBox();
            lstIcerikler = new ListBox();
            cmbIstasyon = new ComboBox();
            nudSure = new NumericUpDown();
            nudFiyat = new NumericUpDown();
            cmbKategori = new ComboBox();
            txtUrunAdi = new TextBox();
            lblOzetBaslik = new Label();
            lblIcerikler = new Label();
            lblIstasyon = new Label();
            lblSure = new Label();
            lblFiyat = new Label();
            lblKategori = new Label();
            lblUrunAdi = new Label();
            lblUrunBaslik = new Label();
            pblMenu = new Panel();
            btnIcerikOlustur = new Button();
            btnUrunSil = new Button();
            clbAlerjenler = new CheckedListBox();
            txtIcerikAdi = new TextBox();
            lstMenu = new ListBox();
            lblAlerjenler = new Label();
            lblIcerikAdi = new Label();
            lblYeniIcerik = new Label();
            lblMenuBaslik = new Label();
            btnAnaMenu = new Button();
            pnlUst.SuspendLayout();
            pnlUrun.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)nudSure).BeginInit();
            ((System.ComponentModel.ISupportInitialize)nudFiyat).BeginInit();
            pblMenu.SuspendLayout();
            SuspendLayout();
            // 
            // pnlUst
            // 
            pnlUst.BackColor = Color.FromArgb(255, 214, 224);
            pnlUst.Controls.Add(btnAnaMenu);
            pnlUst.Dock = DockStyle.Top;
            pnlUst.Location = new Point(0, 0);
            pnlUst.Name = "pnlUst";
            pnlUst.Size = new Size(982, 60);
            pnlUst.TabIndex = 0;
            // 
            // lblBaslik
            // 
            lblBaslik.AutoSize = true;
            lblBaslik.BackColor = Color.FromArgb(255, 214, 224);
            lblBaslik.Font = new Font("Segoe UI", 18F, FontStyle.Bold);
            lblBaslik.ForeColor = Color.FromArgb(90, 60, 80);
            lblBaslik.Location = new Point(20, 14);
            lblBaslik.Name = "lblBaslik";
            lblBaslik.Size = new Size(607, 41);
            lblBaslik.TabIndex = 1;
            lblBaslik.Text = "Panel 2  ·  Menü İçerik ve Alerjen Yönetimi";
            // 
            // pnlUrun
            // 
            pnlUrun.BackColor = Color.White;
            pnlUrun.Controls.Add(btnTemizle);
            pnlUrun.Controls.Add(btnUrunKaydet);
            pnlUrun.Controls.Add(btnIcerikSil);
            pnlUrun.Controls.Add(btnIcerikEkle);
            pnlUrun.Controls.Add(lblOzet);
            pnlUrun.Controls.Add(cmbIcerik);
            pnlUrun.Controls.Add(lstIcerikler);
            pnlUrun.Controls.Add(cmbIstasyon);
            pnlUrun.Controls.Add(nudSure);
            pnlUrun.Controls.Add(nudFiyat);
            pnlUrun.Controls.Add(cmbKategori);
            pnlUrun.Controls.Add(txtUrunAdi);
            pnlUrun.Controls.Add(lblOzetBaslik);
            pnlUrun.Controls.Add(lblIcerikler);
            pnlUrun.Controls.Add(lblIstasyon);
            pnlUrun.Controls.Add(lblSure);
            pnlUrun.Controls.Add(lblFiyat);
            pnlUrun.Controls.Add(lblKategori);
            pnlUrun.Controls.Add(lblUrunAdi);
            pnlUrun.Controls.Add(lblUrunBaslik);
            pnlUrun.Font = new Font("Segoe UI", 8F);
            pnlUrun.ForeColor = Color.FromArgb(130, 120, 140);
            pnlUrun.Location = new Point(20, 80);
            pnlUrun.Name = "pnlUrun";
            pnlUrun.Size = new Size(470, 510);
            pnlUrun.TabIndex = 2;
            // 
            // btnTemizle
            // 
            btnTemizle.BackColor = Color.FromArgb(232, 232, 240);
            btnTemizle.ForeColor = Color.FromArgb(90, 90, 110);
            btnTemizle.Location = new Point(235, 452);
            btnTemizle.Name = "btnTemizle";
            btnTemizle.Size = new Size(215, 38);
            btnTemizle.TabIndex = 19;
            btnTemizle.Text = "Temizle";
            btnTemizle.UseVisualStyleBackColor = false;
            // 
            // btnUrunKaydet
            // 
            btnUrunKaydet.BackColor = Color.FromArgb(140, 220, 205);
            btnUrunKaydet.ForeColor = Color.FromArgb(20, 90, 80);
            btnUrunKaydet.Location = new Point(15, 452);
            btnUrunKaydet.Name = "btnUrunKaydet";
            btnUrunKaydet.Size = new Size(215, 38);
            btnUrunKaydet.TabIndex = 18;
            btnUrunKaydet.Text = "Ürünü Kaydet";
            btnUrunKaydet.UseVisualStyleBackColor = false;
            // 
            // btnIcerikSil
            // 
            btnIcerikSil.BackColor = Color.FromArgb(255, 179, 179);
            btnIcerikSil.ForeColor = Color.FromArgb(160, 40, 40);
            btnIcerikSil.Location = new Point(365, 338);
            btnIcerikSil.Name = "btnIcerikSil";
            btnIcerikSil.Size = new Size(85, 28);
            btnIcerikSil.TabIndex = 17;
            btnIcerikSil.Text = "Sil";
            btnIcerikSil.UseVisualStyleBackColor = false;
            // 
            // btnIcerikEkle
            // 
            btnIcerikEkle.BackColor = Color.FromArgb(175, 210, 255);
            btnIcerikEkle.ForeColor = Color.FromArgb(40, 80, 160);
            btnIcerikEkle.Location = new Point(275, 338);
            btnIcerikEkle.Name = "btnIcerikEkle";
            btnIcerikEkle.Size = new Size(85, 28);
            btnIcerikEkle.TabIndex = 16;
            btnIcerikEkle.Text = "+Ekle";
            btnIcerikEkle.UseVisualStyleBackColor = false;
            // 
            // lblOzet
            // 
            lblOzet.BackColor = Color.FromArgb(255, 240, 214);
            lblOzet.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lblOzet.ForeColor = Color.FromArgb(175, 90, 20);
            lblOzet.Location = new Point(15, 400);
            lblOzet.Name = "lblOzet";
            lblOzet.Size = new Size(435, 30);
            lblOzet.TabIndex = 15;
            lblOzet.Text = "-";
            lblOzet.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // cmbIcerik
            // 
            cmbIcerik.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbIcerik.Font = new Font("Segoe UI", 10F);
            cmbIcerik.FormattingEnabled = true;
            cmbIcerik.Location = new Point(15, 340);
            cmbIcerik.Name = "cmbIcerik";
            cmbIcerik.Size = new Size(250, 31);
            cmbIcerik.TabIndex = 14;
            // 
            // lstIcerikler
            // 
            lstIcerikler.BackColor = Color.FromArgb(255, 250, 245);
            lstIcerikler.BorderStyle = BorderStyle.None;
            lstIcerikler.Font = new Font("Segoe UI", 10F);
            lstIcerikler.FormattingEnabled = true;
            lstIcerikler.Location = new Point(15, 232);
            lstIcerikler.Name = "lstIcerikler";
            lstIcerikler.Size = new Size(435, 92);
            lstIcerikler.TabIndex = 13;
            // 
            // cmbIstasyon
            // 
            cmbIstasyon.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbIstasyon.Font = new Font("Segoe UI", 10F);
            cmbIstasyon.FormattingEnabled = true;
            cmbIstasyon.Items.AddRange(new object[] { "Fırın", "Izgara", "Soğuk", "Bar", "Ocak" });
            cmbIstasyon.Location = new Point(240, 176);
            cmbIstasyon.Name = "cmbIstasyon";
            cmbIstasyon.Size = new Size(210, 31);
            cmbIstasyon.TabIndex = 12;
            // 
            // nudSure
            // 
            nudSure.Location = new Point(15, 176);
            nudSure.Maximum = new decimal(new int[] { 120, 0, 0, 0 });
            nudSure.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            nudSure.Name = "nudSure";
            nudSure.Size = new Size(210, 25);
            nudSure.TabIndex = 11;
            nudSure.Value = new decimal(new int[] { 10, 0, 0, 0 });
            // 
            // nudFiyat
            // 
            nudFiyat.DecimalPlaces = 2;
            nudFiyat.Font = new Font("Segoe UI", 10F);
            nudFiyat.Increment = new decimal(new int[] { 5, 0, 0, 0 });
            nudFiyat.Location = new Point(240, 122);
            nudFiyat.Maximum = new decimal(new int[] { 10000, 0, 0, 0 });
            nudFiyat.Name = "nudFiyat";
            nudFiyat.Size = new Size(210, 30);
            nudFiyat.TabIndex = 10;
            // 
            // cmbKategori
            // 
            cmbKategori.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbKategori.Font = new Font("Segoe UI", 10F);
            cmbKategori.FormattingEnabled = true;
            cmbKategori.Items.AddRange(new object[] { "Çorbalar", "", "Ana Yemek", "", "Salata", "", "İçecek", "", "Tatlı" });
            cmbKategori.Location = new Point(15, 122);
            cmbKategori.Name = "cmbKategori";
            cmbKategori.Size = new Size(210, 31);
            cmbKategori.TabIndex = 9;
            // 
            // txtUrunAdi
            // 
            txtUrunAdi.Font = new Font("Segoe UI", 10F);
            txtUrunAdi.Location = new Point(15, 68);
            txtUrunAdi.Name = "txtUrunAdi";
            txtUrunAdi.Size = new Size(435, 30);
            txtUrunAdi.TabIndex = 8;
            // 
            // lblOzetBaslik
            // 
            lblOzetBaslik.AutoSize = true;
            lblOzetBaslik.Location = new Point(15, 380);
            lblOzetBaslik.Name = "lblOzetBaslik";
            lblOzetBaslik.Size = new Size(149, 19);
            lblOzetBaslik.TabIndex = 7;
            lblOzetBaslik.Text = "Otomatik Alerjen Özeti";
            // 
            // lblIcerikler
            // 
            lblIcerikler.AutoSize = true;
            lblIcerikler.Location = new Point(15, 212);
            lblIcerikler.Name = "lblIcerikler";
            lblIcerikler.Size = new Size(56, 19);
            lblIcerikler.TabIndex = 6;
            lblIcerikler.Text = "İçerikler";
            // 
            // lblIstasyon
            // 
            lblIstasyon.AutoSize = true;
            lblIstasyon.Location = new Point(240, 156);
            lblIstasyon.Name = "lblIstasyon";
            lblIstasyon.Size = new Size(60, 19);
            lblIstasyon.TabIndex = 5;
            lblIstasyon.Text = "İstasyon";
            // 
            // lblSure
            // 
            lblSure.AutoSize = true;
            lblSure.Location = new Point(15, 156);
            lblSure.Name = "lblSure";
            lblSure.Size = new Size(136, 19);
            lblSure.TabIndex = 4;
            lblSure.Text = "Hazırlama Süresi (dk)";
            // 
            // lblFiyat
            // 
            lblFiyat.AutoSize = true;
            lblFiyat.Location = new Point(240, 102);
            lblFiyat.Name = "lblFiyat";
            lblFiyat.Size = new Size(64, 19);
            lblFiyat.TabIndex = 3;
            lblFiyat.Text = "Fiyat (TL)";
            // 
            // lblKategori
            // 
            lblKategori.AutoSize = true;
            lblKategori.Location = new Point(15, 102);
            lblKategori.Name = "lblKategori";
            lblKategori.Size = new Size(60, 19);
            lblKategori.TabIndex = 2;
            lblKategori.Text = "Kategori";
            // 
            // lblUrunAdi
            // 
            lblUrunAdi.AutoSize = true;
            lblUrunAdi.Location = new Point(15, 48);
            lblUrunAdi.Name = "lblUrunAdi";
            lblUrunAdi.Size = new Size(64, 19);
            lblUrunAdi.TabIndex = 1;
            lblUrunAdi.Text = "Ürün Adı";
            // 
            // lblUrunBaslik
            // 
            lblUrunBaslik.AutoSize = true;
            lblUrunBaslik.Font = new Font("Segoe UI", 10.8F, FontStyle.Bold, GraphicsUnit.Point, 162);
            lblUrunBaslik.ForeColor = Color.FromArgb(90, 60, 80);
            lblUrunBaslik.Location = new Point(15, 20);
            lblUrunBaslik.Name = "lblUrunBaslik";
            lblUrunBaslik.Size = new Size(101, 25);
            lblUrunBaslik.TabIndex = 0;
            lblUrunBaslik.Text = "Ürün Kartı";
            // 
            // pblMenu
            // 
            pblMenu.BackColor = Color.White;
            pblMenu.Controls.Add(btnIcerikOlustur);
            pblMenu.Controls.Add(btnUrunSil);
            pblMenu.Controls.Add(clbAlerjenler);
            pblMenu.Controls.Add(txtIcerikAdi);
            pblMenu.Controls.Add(lstMenu);
            pblMenu.Controls.Add(lblAlerjenler);
            pblMenu.Controls.Add(lblIcerikAdi);
            pblMenu.Controls.Add(lblYeniIcerik);
            pblMenu.Controls.Add(lblMenuBaslik);
            pblMenu.Location = new Point(510, 80);
            pblMenu.Name = "pblMenu";
            pblMenu.Size = new Size(470, 510);
            pblMenu.TabIndex = 3;
            // 
            // btnIcerikOlustur
            // 
            btnIcerikOlustur.BackColor = Color.FromArgb(140, 220, 205);
            btnIcerikOlustur.ForeColor = Color.FromArgb(20, 90, 80);
            btnIcerikOlustur.Location = new Point(15, 400);
            btnIcerikOlustur.Name = "btnIcerikOlustur";
            btnIcerikOlustur.Size = new Size(200, 38);
            btnIcerikOlustur.TabIndex = 8;
            btnIcerikOlustur.Text = "İçeriği Kaydet";
            btnIcerikOlustur.UseVisualStyleBackColor = false;
            // 
            // btnUrunSil
            // 
            btnUrunSil.BackColor = Color.FromArgb(255, 179, 179);
            btnUrunSil.Cursor = Cursors.Hand;
            btnUrunSil.FlatAppearance.BorderSize = 0;
            btnUrunSil.FlatStyle = FlatStyle.Flat;
            btnUrunSil.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 162);
            btnUrunSil.ForeColor = Color.FromArgb(160, 40, 40);
            btnUrunSil.Location = new Point(15, 252);
            btnUrunSil.Name = "btnUrunSil";
            btnUrunSil.Size = new Size(435, 32);
            btnUrunSil.TabIndex = 7;
            btnUrunSil.Text = "Seçili Ürünü Sil";
            btnUrunSil.UseVisualStyleBackColor = false;
            // 
            // clbAlerjenler
            // 
            clbAlerjenler.BackColor = Color.FromArgb(255, 250, 245);
            clbAlerjenler.BorderStyle = BorderStyle.None;
            clbAlerjenler.CheckOnClick = true;
            clbAlerjenler.FormattingEnabled = true;
            clbAlerjenler.Items.AddRange(new object[] { "Süt", "Yumurta", "Fıstık", "Fındık", "Soya", "Balık", "Kabuklu", "Susam", "Kereviz", "Hardal", "Sülfit", "Acıbakla", "Yumuşakça" });
            clbAlerjenler.Location = new Point(230, 358);
            clbAlerjenler.Name = "clbAlerjenler";
            clbAlerjenler.Size = new Size(220, 110);
            clbAlerjenler.TabIndex = 6;
            // 
            // txtIcerikAdi
            // 
            txtIcerikAdi.Font = new Font("Segoe UI", 10F);
            txtIcerikAdi.Location = new Point(15, 358);
            txtIcerikAdi.Name = "txtIcerikAdi";
            txtIcerikAdi.Size = new Size(200, 30);
            txtIcerikAdi.TabIndex = 5;
            // 
            // lstMenu
            // 
            lstMenu.BackColor = Color.FromArgb(255, 250, 245);
            lstMenu.BorderStyle = BorderStyle.None;
            lstMenu.Font = new Font("Segoe UI", 10F);
            lstMenu.FormattingEnabled = true;
            lstMenu.Location = new Point(15, 45);
            lstMenu.Name = "lstMenu";
            lstMenu.Size = new Size(435, 184);
            lstMenu.TabIndex = 4;
            // 
            // lblAlerjenler
            // 
            lblAlerjenler.AutoSize = true;
            lblAlerjenler.Font = new Font("Segoe UI", 8F);
            lblAlerjenler.ForeColor = Color.FromArgb(130, 120, 140);
            lblAlerjenler.Location = new Point(230, 338);
            lblAlerjenler.Name = "lblAlerjenler";
            lblAlerjenler.Size = new Size(127, 19);
            lblAlerjenler.TabIndex = 3;
            lblAlerjenler.Text = "Alerjenler (14 grup)";
            // 
            // lblIcerikAdi
            // 
            lblIcerikAdi.AutoSize = true;
            lblIcerikAdi.Font = new Font("Segoe UI", 8F);
            lblIcerikAdi.ForeColor = Color.FromArgb(130, 120, 140);
            lblIcerikAdi.Location = new Point(15, 338);
            lblIcerikAdi.Name = "lblIcerikAdi";
            lblIcerikAdi.Size = new Size(65, 19);
            lblIcerikAdi.TabIndex = 2;
            lblIcerikAdi.Text = "İçerik Adı";
            // 
            // lblYeniIcerik
            // 
            lblYeniIcerik.AutoSize = true;
            lblYeniIcerik.Font = new Font("Segoe UI", 10.8F, FontStyle.Bold, GraphicsUnit.Point, 162);
            lblYeniIcerik.ForeColor = Color.FromArgb(90, 60, 80);
            lblYeniIcerik.Location = new Point(15, 300);
            lblYeniIcerik.Name = "lblYeniIcerik";
            lblYeniIcerik.Size = new Size(170, 25);
            lblYeniIcerik.TabIndex = 1;
            lblYeniIcerik.Text = "Yeni İçerik Tanımla";
            // 
            // lblMenuBaslik
            // 
            lblMenuBaslik.AutoSize = true;
            lblMenuBaslik.Font = new Font("Segoe UI", 10.8F, FontStyle.Bold, GraphicsUnit.Point, 162);
            lblMenuBaslik.ForeColor = Color.FromArgb(90, 60, 80);
            lblMenuBaslik.Location = new Point(15, 12);
            lblMenuBaslik.Name = "lblMenuBaslik";
            lblMenuBaslik.Size = new Size(61, 25);
            lblMenuBaslik.TabIndex = 0;
            lblMenuBaslik.Text = "Menü";
            // 
            // btnAnaMenu
            // 
            btnAnaMenu.BackColor = Color.FromArgb(255, 250, 245);
            btnAnaMenu.Cursor = Cursors.Hand;
            btnAnaMenu.FlatAppearance.BorderSize = 0;
            btnAnaMenu.FlatStyle = FlatStyle.Flat;
            btnAnaMenu.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 162);
            btnAnaMenu.ForeColor = Color.FromArgb(90, 60, 80);
            btnAnaMenu.Location = new Point(860, 14);
            btnAnaMenu.Name = "btnAnaMenu";
            btnAnaMenu.Size = new Size(110, 32);
            btnAnaMenu.TabIndex = 2;
            btnAnaMenu.Text = "Ana Menü";
            btnAnaMenu.UseVisualStyleBackColor = false;
            btnAnaMenu.Click += btnAnaMenu_Click;
            // 
            // MenuForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(255, 250, 245);
            ClientSize = new Size(982, 593);
            Controls.Add(pblMenu);
            Controls.Add(pnlUrun);
            Controls.Add(lblBaslik);
            Controls.Add(pnlUst);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            Name = "MenuForm";
            StartPosition = FormStartPosition.CenterParent;
            Text = "Menü Yönetimi";
            pnlUst.ResumeLayout(false);
            pnlUrun.ResumeLayout(false);
            pnlUrun.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)nudSure).EndInit();
            ((System.ComponentModel.ISupportInitialize)nudFiyat).EndInit();
            pblMenu.ResumeLayout(false);
            pblMenu.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Panel pnlUst;
        private Label lblBaslik;
        private Panel pnlUrun;
        private Label lblUrunBaslik;
        private Label lblSure;
        private Label lblFiyat;
        private Label lblKategori;
        private Label lblUrunAdi;
        private Label lblOzetBaslik;
        private Label lblIcerikler;
        private Label lblIstasyon;
        private NumericUpDown nudSure;
        private NumericUpDown nudFiyat;
        private ComboBox cmbKategori;
        private TextBox txtUrunAdi;
        private ListBox lstIcerikler;
        private ComboBox cmbIstasyon;
        private ComboBox cmbIcerik;
        private Label lblOzet;
        private Button btnUrunKaydet;
        private Button btnIcerikSil;
        private Button btnIcerikEkle;
        private Button btnTemizle;
        private Panel pblMenu;
        private Label lblIcerikAdi;
        private Label lblYeniIcerik;
        private Label lblMenuBaslik;
        private TextBox txtIcerikAdi;
        private ListBox lstMenu;
        private Label lblAlerjenler;
        private CheckedListBox clbAlerjenler;
        private Button btnIcerikOlustur;
        private Button btnUrunSil;
        private Button btnAnaMenu;
    }
}