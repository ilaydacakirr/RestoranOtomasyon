namespace RestoranOtomasyon
{
    partial class HesapForm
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
            pnlAdisyon = new Panel();
            lblToplam = new Label();
            lstKalemler = new ListBox();
            lblAdisyonNo = new Label();
            cmbMasa = new ComboBox();
            lblAdisyonBaslik = new Label();
            pnlBolme = new Panel();
            lblKisiEt = new Label();
            nudKisi = new NumericUpDown();
            btnHesapla = new Button();
            btnAta = new Button();
            cmbKisi = new ComboBox();
            lblKisiSecEt = new Label();
            rbKalem = new RadioButton();
            rbEsit = new RadioButton();
            lblBolmeBaslik = new Label();
            pnlOdeme = new Panel();
            rbNakit = new RadioButton();
            btnOde = new Button();
            rbKart = new RadioButton();
            lblKalan = new Label();
            lstKisiler = new ListBox();
            lblOdemeBaslik = new Label();
            pnlUst.SuspendLayout();
            pnlAdisyon.SuspendLayout();
            pnlBolme.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)nudKisi).BeginInit();
            pnlOdeme.SuspendLayout();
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
            lblBaslik.Size = new Size(327, 41);
            lblBaslik.TabIndex = 1;
            lblBaslik.Text = "Panel 5 · Hesap Bölme";
            // 
            // pnlAdisyon
            // 
            pnlAdisyon.BackColor = Color.White;
            pnlAdisyon.Controls.Add(lblToplam);
            pnlAdisyon.Controls.Add(lstKalemler);
            pnlAdisyon.Controls.Add(lblAdisyonNo);
            pnlAdisyon.Controls.Add(cmbMasa);
            pnlAdisyon.Controls.Add(lblAdisyonBaslik);
            pnlAdisyon.Location = new Point(20, 75);
            pnlAdisyon.Name = "pnlAdisyon";
            pnlAdisyon.Size = new Size(360, 565);
            pnlAdisyon.TabIndex = 1;
            // 
            // lblToplam
            // 
            lblToplam.Font = new Font("Segoe UI", 13.2000008F, FontStyle.Bold, GraphicsUnit.Point, 162);
            lblToplam.ForeColor = Color.Black;
            lblToplam.ImageAlign = ContentAlignment.MiddleRight;
            lblToplam.Location = new Point(15, 515);
            lblToplam.Name = "lblToplam";
            lblToplam.Size = new Size(330, 34);
            lblToplam.TabIndex = 4;
            lblToplam.Text = "Toplam: 0,00 TL";
            // 
            // lstKalemler
            // 
            lstKalemler.BackColor = Color.FromArgb(255, 250, 245);
            lstKalemler.BorderStyle = BorderStyle.None;
            lstKalemler.Font = new Font("Segoe UI", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 162);
            lstKalemler.FormattingEnabled = true;
            lstKalemler.Location = new Point(15, 95);
            lstKalemler.Name = "lstKalemler";
            lstKalemler.Size = new Size(330, 391);
            lstKalemler.TabIndex = 3;
            // 
            // lblAdisyonNo
            // 
            lblAdisyonNo.AutoSize = true;
            lblAdisyonNo.Location = new Point(185, 58);
            lblAdisyonNo.Name = "lblAdisyonNo";
            lblAdisyonNo.Size = new Size(81, 20);
            lblAdisyonNo.TabIndex = 2;
            lblAdisyonNo.Text = "Adisyon #-";
            // 
            // cmbMasa
            // 
            cmbMasa.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbMasa.FormattingEnabled = true;
            cmbMasa.Location = new Point(15, 55);
            cmbMasa.Name = "cmbMasa";
            cmbMasa.Size = new Size(150, 28);
            cmbMasa.TabIndex = 1;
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
            // pnlBolme
            // 
            pnlBolme.BackColor = Color.White;
            pnlBolme.Controls.Add(lblKisiEt);
            pnlBolme.Controls.Add(nudKisi);
            pnlBolme.Controls.Add(btnHesapla);
            pnlBolme.Controls.Add(btnAta);
            pnlBolme.Controls.Add(cmbKisi);
            pnlBolme.Controls.Add(lblKisiSecEt);
            pnlBolme.Controls.Add(rbKalem);
            pnlBolme.Controls.Add(rbEsit);
            pnlBolme.Controls.Add(lblBolmeBaslik);
            pnlBolme.Location = new Point(395, 75);
            pnlBolme.Name = "pnlBolme";
            pnlBolme.Size = new Size(340, 565);
            pnlBolme.TabIndex = 2;
            // 
            // lblKisiEt
            // 
            lblKisiEt.AutoSize = true;
            lblKisiEt.Location = new Point(15, 125);
            lblKisiEt.Name = "lblKisiEt";
            lblKisiEt.Size = new Size(71, 20);
            lblKisiEt.TabIndex = 8;
            lblKisiEt.Text = "Kişi sayısı";
            // 
            // nudKisi
            // 
            nudKisi.Location = new Point(15, 145);
            nudKisi.Maximum = new decimal(new int[] { 20, 0, 0, 0 });
            nudKisi.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            nudKisi.Name = "nudKisi";
            nudKisi.Size = new Size(310, 27);
            nudKisi.TabIndex = 7;
            nudKisi.Value = new decimal(new int[] { 2, 0, 0, 0 });
            // 
            // btnHesapla
            // 
            btnHesapla.BackColor = Color.FromArgb(175, 210, 255);
            btnHesapla.Cursor = Cursors.Hand;
            btnHesapla.FlatAppearance.BorderSize = 0;
            btnHesapla.FlatStyle = FlatStyle.Flat;
            btnHesapla.Font = new Font("Segoe UI", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 162);
            btnHesapla.ForeColor = Color.FromArgb(40, 80, 160);
            btnHesapla.Location = new Point(15, 505);
            btnHesapla.Name = "btnHesapla";
            btnHesapla.Size = new Size(310, 44);
            btnHesapla.TabIndex = 6;
            btnHesapla.Text = "Hesapla";
            btnHesapla.UseVisualStyleBackColor = false;
            // 
            // btnAta
            // 
            btnAta.BackColor = Color.FromArgb(255, 214, 165);
            btnAta.Cursor = Cursors.Hand;
            btnAta.FlatAppearance.BorderSize = 0;
            btnAta.FlatStyle = FlatStyle.Flat;
            btnAta.Font = new Font("Segoe UI", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 162);
            btnAta.ForeColor = Color.FromArgb(175, 90, 20);
            btnAta.Location = new Point(15, 260);
            btnAta.Name = "btnAta";
            btnAta.Size = new Size(310, 36);
            btnAta.TabIndex = 5;
            btnAta.Text = "Seçili Ürünü Kişiye Ata";
            btnAta.UseVisualStyleBackColor = false;
            // 
            // cmbKisi
            // 
            cmbKisi.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbKisi.FormattingEnabled = true;
            cmbKisi.Location = new Point(15, 215);
            cmbKisi.Name = "cmbKisi";
            cmbKisi.Size = new Size(310, 28);
            cmbKisi.TabIndex = 4;
            // 
            // lblKisiSecEt
            // 
            lblKisiSecEt.AutoSize = true;
            lblKisiSecEt.Location = new Point(15, 195);
            lblKisiSecEt.Name = "lblKisiSecEt";
            lblKisiSecEt.Size = new Size(109, 20);
            lblKisiSecEt.TabIndex = 3;
            lblKisiSecEt.Text = "Ürünü Alan Kişi";
            // 
            // rbKalem
            // 
            rbKalem.AutoSize = true;
            rbKalem.Location = new Point(15, 80);
            rbKalem.Name = "rbKalem";
            rbKalem.Size = new Size(131, 24);
            rbKalem.TabIndex = 2;
            rbKalem.TabStop = true;
            rbKalem.Text = "Ürüne Göre Böl";
            rbKalem.UseVisualStyleBackColor = true;
            // 
            // rbEsit
            // 
            rbEsit.AutoSize = true;
            rbEsit.Checked = true;
            rbEsit.Location = new Point(15, 50);
            rbEsit.Name = "rbEsit";
            rbEsit.Size = new Size(79, 24);
            rbEsit.TabIndex = 1;
            rbEsit.TabStop = true;
            rbEsit.Text = "Eşit Böl";
            rbEsit.UseVisualStyleBackColor = true;
            // 
            // lblBolmeBaslik
            // 
            lblBolmeBaslik.AutoSize = true;
            lblBolmeBaslik.Font = new Font("Segoe UI", 10.8F, FontStyle.Bold, GraphicsUnit.Point, 162);
            lblBolmeBaslik.ForeColor = Color.FromArgb(90, 60, 80);
            lblBolmeBaslik.Location = new Point(15, 12);
            lblBolmeBaslik.Name = "lblBolmeBaslik";
            lblBolmeBaslik.Size = new Size(140, 25);
            lblBolmeBaslik.TabIndex = 0;
            lblBolmeBaslik.Text = "Bölme Yöntemi\t";
            // 
            // pnlOdeme
            // 
            pnlOdeme.BackColor = Color.White;
            pnlOdeme.Controls.Add(rbNakit);
            pnlOdeme.Controls.Add(btnOde);
            pnlOdeme.Controls.Add(rbKart);
            pnlOdeme.Controls.Add(lblKalan);
            pnlOdeme.Controls.Add(lstKisiler);
            pnlOdeme.Controls.Add(lblOdemeBaslik);
            pnlOdeme.Location = new Point(750, 75);
            pnlOdeme.Name = "pnlOdeme";
            pnlOdeme.Size = new Size(314, 565);
            pnlOdeme.TabIndex = 3;
            // 
            // rbNakit
            // 
            rbNakit.AutoSize = true;
            rbNakit.Checked = true;
            rbNakit.Location = new Point(15, 440);
            rbNakit.Name = "rbNakit";
            rbNakit.Size = new Size(65, 24);
            rbNakit.TabIndex = 5;
            rbNakit.TabStop = true;
            rbNakit.Text = "Nakit";
            rbNakit.UseVisualStyleBackColor = true;
            // 
            // btnOde
            // 
            btnOde.BackColor = Color.FromArgb(140, 220, 205);
            btnOde.FlatAppearance.BorderSize = 0;
            btnOde.FlatStyle = FlatStyle.Flat;
            btnOde.Font = new Font("Segoe UI", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 162);
            btnOde.ForeColor = Color.FromArgb(20, 90, 80);
            btnOde.Location = new Point(15, 505);
            btnOde.Name = "btnOde";
            btnOde.Size = new Size(284, 44);
            btnOde.TabIndex = 4;
            btnOde.Text = "Ödeme Al";
            btnOde.UseVisualStyleBackColor = false;
            btnOde.Click += btnOde_Click_1;
            // 
            // rbKart
            // 
            rbKart.AutoSize = true;
            rbKart.Location = new Point(150, 440);
            rbKart.Name = "rbKart";
            rbKart.Size = new Size(57, 24);
            rbKart.TabIndex = 3;
            rbKart.Text = "Kart";
            rbKart.UseVisualStyleBackColor = true;
            // 
            // lblKalan
            // 
            lblKalan.BackColor = Color.WhiteSmoke;
            lblKalan.Font = new Font("Segoe UI", 13.2000008F, FontStyle.Bold, GraphicsUnit.Point, 162);
            lblKalan.ForeColor = Color.Black;
            lblKalan.ImageAlign = ContentAlignment.MiddleRight;
            lblKalan.Location = new Point(15, 385);
            lblKalan.Name = "lblKalan";
            lblKalan.Size = new Size(284, 34);
            lblKalan.TabIndex = 2;
            lblKalan.Text = "Kalan: 0,00 TL";
            // 
            // lstKisiler
            // 
            lstKisiler.BackColor = Color.FromArgb(255, 250, 245);
            lstKisiler.BorderStyle = BorderStyle.None;
            lstKisiler.Font = new Font("Segoe UI", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 162);
            lstKisiler.FormattingEnabled = true;
            lstKisiler.Location = new Point(15, 50);
            lstKisiler.Name = "lstKisiler";
            lstKisiler.Size = new Size(284, 299);
            lstKisiler.TabIndex = 1;
            // 
            // lblOdemeBaslik
            // 
            lblOdemeBaslik.AutoSize = true;
            lblOdemeBaslik.Font = new Font("Segoe UI", 10.8F, FontStyle.Bold, GraphicsUnit.Point, 162);
            lblOdemeBaslik.ForeColor = Color.FromArgb(90, 60, 80);
            lblOdemeBaslik.Location = new Point(15, 12);
            lblOdemeBaslik.Name = "lblOdemeBaslik";
            lblOdemeBaslik.Size = new Size(95, 25);
            lblOdemeBaslik.TabIndex = 0;
            lblOdemeBaslik.Text = "Ödemeler";
            // 
            // HesapForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(255, 250, 245);
            ClientSize = new Size(1082, 653);
            Controls.Add(pnlOdeme);
            Controls.Add(pnlBolme);
            Controls.Add(pnlAdisyon);
            Controls.Add(pnlUst);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            Name = "HesapForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Hesap Bölme";
            pnlUst.ResumeLayout(false);
            pnlUst.PerformLayout();
            pnlAdisyon.ResumeLayout(false);
            pnlAdisyon.PerformLayout();
            pnlBolme.ResumeLayout(false);
            pnlBolme.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)nudKisi).EndInit();
            pnlOdeme.ResumeLayout(false);
            pnlOdeme.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private Panel pnlUst;
        private Label lblBaslik;
        private Button btnAnaMenu;
        private Panel pnlAdisyon;
        private Panel pnlBolme;
        private Panel pnlOdeme;
        private Label lblToplam;
        private ListBox lstKalemler;
        private Label lblAdisyonNo;
        private ComboBox cmbMasa;
        private Label lblAdisyonBaslik;
        private Label lblKisiSecEt;
        private RadioButton rbKalem;
        private RadioButton rbEsit;
        private Label lblBolmeBaslik;
        private Button btnHesapla;
        private Button btnAta;
        private ComboBox cmbKisi;
        private Label lblKalan;
        private ListBox lstKisiler;
        private Label lblOdemeBaslik;
        private Button btnOde;
        private RadioButton rbKart;
        private RadioButton rbNakit;
        private Label lblKisiEt;
        private NumericUpDown nudKisi;
    }
}