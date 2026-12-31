namespace RestoranOtomasyon
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            components = new System.ComponentModel.Container();
            pnlUst = new Panel();
            btnAnaMenu = new Button();
            lblBaslik = new Label();
            pnlSalon = new Panel();
            pnlLejantHesap = new Panel();
            pnlLejantRezerve = new Panel();
            pnlLejantDolu = new Panel();
            pnlLejantBos = new Panel();
            lblLejantHesap = new Label();
            lblLejantRezerve = new Label();
            lblLejantDolu = new Label();
            lblLejantBos = new Label();
            flpSalon = new FlowLayoutPanel();
            lblSalonBaslik = new Label();
            pnlForm = new Panel();
            btnRezervasyonIptal = new Button();
            lstBugun = new ListBox();
            lblBugun = new Label();
            btnIptal = new Button();
            btnKaydet = new Button();
            txtNot = new TextBox();
            cmbMasa = new ComboBox();
            nudKisiSayisi = new NumericUpDown();
            dtpSaat = new DateTimePicker();
            dtpTarih = new DateTimePicker();
            txtTelefon = new TextBox();
            txtAdSoyad = new TextBox();
            lblNot = new Label();
            lblMasa = new Label();
            lblKisi = new Label();
            lblSaat = new Label();
            lblTarih = new Label();
            lblTelefon = new Label();
            lblAdSoyad = new Label();
            lblFormBaslik = new Label();
            tmrDurum = new System.Windows.Forms.Timer(components);
            pnlUst.SuspendLayout();
            pnlSalon.SuspendLayout();
            pnlForm.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)nudKisiSayisi).BeginInit();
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
            pnlUst.Size = new Size(982, 70);
            pnlUst.TabIndex = 0;
            pnlUst.Paint += pnlUst_Paint;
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
            btnAnaMenu.TabIndex = 1;
            btnAnaMenu.Text = "Ana Menü";
            btnAnaMenu.UseVisualStyleBackColor = false;
            btnAnaMenu.Click += btnAnaMenu_Click;
            // 
            // lblBaslik
            // 
            lblBaslik.AutoSize = true;
            lblBaslik.Font = new Font("Segoe UI", 18F, FontStyle.Bold, GraphicsUnit.Point, 162);
            lblBaslik.ForeColor = Color.FromArgb(90, 60, 80);
            lblBaslik.Location = new Point(20, 8);
            lblBaslik.Name = "lblBaslik";
            lblBaslik.Size = new Size(638, 41);
            lblBaslik.TabIndex = 0;
            lblBaslik.Text = "Panel 1  ·  Masa Rezervasyonu ve Salon Planı";
            // 
            // pnlSalon
            // 
            pnlSalon.BackColor = Color.White;
            pnlSalon.Controls.Add(pnlLejantHesap);
            pnlSalon.Controls.Add(pnlLejantRezerve);
            pnlSalon.Controls.Add(pnlLejantDolu);
            pnlSalon.Controls.Add(pnlLejantBos);
            pnlSalon.Controls.Add(lblLejantHesap);
            pnlSalon.Controls.Add(lblLejantRezerve);
            pnlSalon.Controls.Add(lblLejantDolu);
            pnlSalon.Controls.Add(lblLejantBos);
            pnlSalon.Controls.Add(flpSalon);
            pnlSalon.Controls.Add(lblSalonBaslik);
            pnlSalon.Location = new Point(20, 90);
            pnlSalon.Name = "pnlSalon";
            pnlSalon.Size = new Size(610, 510);
            pnlSalon.TabIndex = 2;
            // 
            // pnlLejantHesap
            // 
            pnlLejantHesap.BackColor = Color.FromArgb(175, 210, 255);
            pnlLejantHesap.Location = new Point(330, 458);
            pnlLejantHesap.Name = "pnlLejantHesap";
            pnlLejantHesap.Size = new Size(16, 16);
            pnlLejantHesap.TabIndex = 11;
            // 
            // pnlLejantRezerve
            // 
            pnlLejantRezerve.BackColor = Color.FromArgb(255, 214, 165);
            pnlLejantRezerve.Location = new Point(220, 458);
            pnlLejantRezerve.Name = "pnlLejantRezerve";
            pnlLejantRezerve.Size = new Size(16, 16);
            pnlLejantRezerve.TabIndex = 10;
            // 
            // pnlLejantDolu
            // 
            pnlLejantDolu.BackColor = Color.FromArgb(255, 179, 179);
            pnlLejantDolu.Location = new Point(120, 458);
            pnlLejantDolu.Name = "pnlLejantDolu";
            pnlLejantDolu.Size = new Size(16, 16);
            pnlLejantDolu.TabIndex = 9;
            // 
            // pnlLejantBos
            // 
            pnlLejantBos.BackColor = Color.FromArgb(178, 235, 200);
            pnlLejantBos.Location = new Point(20, 458);
            pnlLejantBos.Name = "pnlLejantBos";
            pnlLejantBos.Size = new Size(16, 16);
            pnlLejantBos.TabIndex = 8;
            // 
            // lblLejantHesap
            // 
            lblLejantHesap.AutoSize = true;
            lblLejantHesap.ForeColor = Color.FromArgb(90, 60, 80);
            lblLejantHesap.Location = new Point(352, 458);
            lblLejantHesap.Name = "lblLejantHesap";
            lblLejantHesap.Size = new Size(108, 20);
            lblLejantHesap.TabIndex = 5;
            lblLejantHesap.Text = "Hesap Bekliyor";
            // 
            // lblLejantRezerve
            // 
            lblLejantRezerve.AutoSize = true;
            lblLejantRezerve.ForeColor = Color.FromArgb(90, 60, 80);
            lblLejantRezerve.Location = new Point(242, 458);
            lblLejantRezerve.Name = "lblLejantRezerve";
            lblLejantRezerve.Size = new Size(65, 20);
            lblLejantRezerve.TabIndex = 4;
            lblLejantRezerve.Text = "Rezerve ";
            // 
            // lblLejantDolu
            // 
            lblLejantDolu.AutoSize = true;
            lblLejantDolu.ForeColor = Color.FromArgb(90, 60, 80);
            lblLejantDolu.Location = new Point(142, 458);
            lblLejantDolu.Name = "lblLejantDolu";
            lblLejantDolu.Size = new Size(41, 20);
            lblLejantDolu.TabIndex = 3;
            lblLejantDolu.Text = "Dolu";
            // 
            // lblLejantBos
            // 
            lblLejantBos.AutoSize = true;
            lblLejantBos.ForeColor = Color.FromArgb(90, 60, 80);
            lblLejantBos.Location = new Point(42, 458);
            lblLejantBos.Name = "lblLejantBos";
            lblLejantBos.Size = new Size(33, 20);
            lblLejantBos.TabIndex = 2;
            lblLejantBos.Text = "Boş";
            // 
            // flpSalon
            // 
            flpSalon.Location = new Point(15, 45);
            flpSalon.Name = "flpSalon";
            flpSalon.Size = new Size(590, 390);
            flpSalon.TabIndex = 1;
            // 
            // lblSalonBaslik
            // 
            lblSalonBaslik.AutoSize = true;
            lblSalonBaslik.Font = new Font("Segoe UI", 10.8F, FontStyle.Bold, GraphicsUnit.Point, 162);
            lblSalonBaslik.ForeColor = Color.FromArgb(90, 60, 80);
            lblSalonBaslik.Location = new Point(15, 12);
            lblSalonBaslik.Name = "lblSalonBaslik";
            lblSalonBaslik.Size = new Size(209, 25);
            lblSalonBaslik.TabIndex = 0;
            lblSalonBaslik.Text = "Salon Planı  ·  İç Mekan";
            // 
            // pnlForm
            // 
            pnlForm.Controls.Add(btnRezervasyonIptal);
            pnlForm.Controls.Add(lstBugun);
            pnlForm.Controls.Add(lblBugun);
            pnlForm.Controls.Add(btnIptal);
            pnlForm.Controls.Add(btnKaydet);
            pnlForm.Controls.Add(txtNot);
            pnlForm.Controls.Add(cmbMasa);
            pnlForm.Controls.Add(nudKisiSayisi);
            pnlForm.Controls.Add(dtpSaat);
            pnlForm.Controls.Add(dtpTarih);
            pnlForm.Controls.Add(txtTelefon);
            pnlForm.Controls.Add(txtAdSoyad);
            pnlForm.Controls.Add(lblNot);
            pnlForm.Controls.Add(lblMasa);
            pnlForm.Controls.Add(lblKisi);
            pnlForm.Controls.Add(lblSaat);
            pnlForm.Controls.Add(lblTarih);
            pnlForm.Controls.Add(lblTelefon);
            pnlForm.Controls.Add(lblAdSoyad);
            pnlForm.Controls.Add(lblFormBaslik);
            pnlForm.Location = new Point(645, 90);
            pnlForm.Name = "pnlForm";
            pnlForm.Size = new Size(330, 510);
            pnlForm.TabIndex = 0;
            // 
            // btnRezervasyonIptal
            // 
            btnRezervasyonIptal.BackColor = Color.FromArgb(255, 179, 179);
            btnRezervasyonIptal.Cursor = Cursors.Hand;
            btnRezervasyonIptal.FlatAppearance.BorderSize = 0;
            btnRezervasyonIptal.FlatStyle = FlatStyle.Flat;
            btnRezervasyonIptal.Location = new Point(15, 480);
            btnRezervasyonIptal.Name = "btnRezervasyonIptal";
            btnRezervasyonIptal.Size = new Size(300, 26);
            btnRezervasyonIptal.TabIndex = 19;
            btnRezervasyonIptal.Text = "Seçili Rezervasyonu İptal Et";
            btnRezervasyonIptal.UseVisualStyleBackColor = false;
            btnRezervasyonIptal.Click += btnRezervasyonIptal_Click;
            // 
            // lstBugun
            // 
            lstBugun.FormattingEnabled = true;
            lstBugun.Location = new Point(15, 416);
            lstBugun.Name = "lstBugun";
            lstBugun.Size = new Size(300, 44);
            lstBugun.TabIndex = 18;
            // 
            // lblBugun
            // 
            lblBugun.AutoSize = true;
            lblBugun.Location = new Point(15, 393);
            lblBugun.Name = "lblBugun";
            lblBugun.Size = new Size(174, 20);
            lblBugun.TabIndex = 17;
            lblBugun.Text = "Bugünün Rezarvasyonları";
            // 
            // btnIptal
            // 
            btnIptal.BackColor = Color.FromArgb(232, 232, 240);
            btnIptal.Cursor = Cursors.Hand;
            btnIptal.FlatAppearance.BorderSize = 0;
            btnIptal.FlatStyle = FlatStyle.Flat;
            btnIptal.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold);
            btnIptal.ForeColor = Color.FromArgb(90, 90, 110);
            btnIptal.Location = new Point(170, 346);
            btnIptal.Name = "btnIptal";
            btnIptal.Size = new Size(145, 38);
            btnIptal.TabIndex = 16;
            btnIptal.Text = "İptal";
            btnIptal.UseVisualStyleBackColor = false;
            btnIptal.Click += btnIptal_Click;
            // 
            // btnKaydet
            // 
            btnKaydet.BackColor = Color.FromArgb(140, 220, 205);
            btnKaydet.Cursor = Cursors.Hand;
            btnKaydet.FlatAppearance.BorderSize = 0;
            btnKaydet.FlatStyle = FlatStyle.Flat;
            btnKaydet.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold);
            btnKaydet.ForeColor = Color.FromArgb(20, 90, 80);
            btnKaydet.Location = new Point(15, 346);
            btnKaydet.Name = "btnKaydet";
            btnKaydet.Size = new Size(145, 38);
            btnKaydet.TabIndex = 15;
            btnKaydet.Text = "Kaydet";
            btnKaydet.UseVisualStyleBackColor = false;
            btnKaydet.Click += btnKaydet_Click;
            // 
            // txtNot
            // 
            txtNot.Location = new Point(15, 284);
            txtNot.Multiline = true;
            txtNot.Name = "txtNot";
            txtNot.Size = new Size(300, 50);
            txtNot.TabIndex = 14;
            // 
            // cmbMasa
            // 
            cmbMasa.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbMasa.FormattingEnabled = true;
            cmbMasa.Location = new Point(170, 230);
            cmbMasa.Name = "cmbMasa";
            cmbMasa.Size = new Size(145, 28);
            cmbMasa.TabIndex = 13;
            // 
            // nudKisiSayisi
            // 
            nudKisiSayisi.Location = new Point(15, 230);
            nudKisiSayisi.Maximum = new decimal(new int[] { 20, 0, 0, 0 });
            nudKisiSayisi.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            nudKisiSayisi.Name = "nudKisiSayisi";
            nudKisiSayisi.Size = new Size(145, 27);
            nudKisiSayisi.TabIndex = 12;
            nudKisiSayisi.Value = new decimal(new int[] { 1, 0, 0, 0 });
            nudKisiSayisi.ValueChanged += nudKisiSayisi_ValueChanged;
            // 
            // dtpSaat
            // 
            dtpSaat.CustomFormat = "HH:mm";
            dtpSaat.Format = DateTimePickerFormat.Custom;
            dtpSaat.Location = new Point(170, 176);
            dtpSaat.Name = "dtpSaat";
            dtpSaat.ShowUpDown = true;
            dtpSaat.Size = new Size(145, 27);
            dtpSaat.TabIndex = 11;
            // 
            // dtpTarih
            // 
            dtpTarih.Format = DateTimePickerFormat.Short;
            dtpTarih.Location = new Point(15, 176);
            dtpTarih.Name = "dtpTarih";
            dtpTarih.Size = new Size(145, 27);
            dtpTarih.TabIndex = 10;
            // 
            // txtTelefon
            // 
            txtTelefon.Location = new Point(15, 122);
            txtTelefon.Name = "txtTelefon";
            txtTelefon.Size = new Size(300, 27);
            txtTelefon.TabIndex = 9;
            // 
            // txtAdSoyad
            // 
            txtAdSoyad.Location = new Point(15, 68);
            txtAdSoyad.Name = "txtAdSoyad";
            txtAdSoyad.Size = new Size(300, 27);
            txtAdSoyad.TabIndex = 8;
            // 
            // lblNot
            // 
            lblNot.AutoSize = true;
            lblNot.Font = new Font("Segoe UI", 8F);
            lblNot.ForeColor = Color.FromArgb(130, 120, 140);
            lblNot.Location = new Point(15, 264);
            lblNot.Name = "lblNot";
            lblNot.Size = new Size(109, 19);
            lblNot.TabIndex = 7;
            lblNot.Text = "Not / Özel İstek ";
            // 
            // lblMasa
            // 
            lblMasa.AutoSize = true;
            lblMasa.Font = new Font("Segoe UI", 8F);
            lblMasa.ForeColor = Color.FromArgb(130, 120, 140);
            lblMasa.Location = new Point(170, 210);
            lblMasa.Name = "lblMasa";
            lblMasa.Size = new Size(42, 19);
            lblMasa.TabIndex = 6;
            lblMasa.Text = "Masa";
            // 
            // lblKisi
            // 
            lblKisi.AutoSize = true;
            lblKisi.Font = new Font("Segoe UI", 8F);
            lblKisi.ForeColor = Color.FromArgb(130, 120, 140);
            lblKisi.Location = new Point(15, 210);
            lblKisi.Name = "lblKisi";
            lblKisi.Size = new Size(66, 19);
            lblKisi.TabIndex = 5;
            lblKisi.Text = "Kişi Sayısı";
            // 
            // lblSaat
            // 
            lblSaat.AutoSize = true;
            lblSaat.Font = new Font("Segoe UI", 8F);
            lblSaat.ForeColor = Color.FromArgb(130, 120, 140);
            lblSaat.Location = new Point(170, 156);
            lblSaat.Name = "lblSaat";
            lblSaat.Size = new Size(35, 19);
            lblSaat.TabIndex = 4;
            lblSaat.Text = "Saat";
            // 
            // lblTarih
            // 
            lblTarih.AutoSize = true;
            lblTarih.Font = new Font("Segoe UI", 8F);
            lblTarih.ForeColor = Color.FromArgb(130, 120, 140);
            lblTarih.Location = new Point(15, 156);
            lblTarih.Name = "lblTarih";
            lblTarih.Size = new Size(37, 19);
            lblTarih.TabIndex = 3;
            lblTarih.Text = "Tarih";
            // 
            // lblTelefon
            // 
            lblTelefon.AutoSize = true;
            lblTelefon.Font = new Font("Segoe UI", 8F);
            lblTelefon.ForeColor = Color.FromArgb(130, 120, 140);
            lblTelefon.Location = new Point(15, 102);
            lblTelefon.Name = "lblTelefon";
            lblTelefon.Size = new Size(52, 19);
            lblTelefon.TabIndex = 2;
            lblTelefon.Text = "Telefon";
            // 
            // lblAdSoyad
            // 
            lblAdSoyad.AutoSize = true;
            lblAdSoyad.Font = new Font("Segoe UI", 8F);
            lblAdSoyad.ForeColor = Color.FromArgb(130, 120, 140);
            lblAdSoyad.Location = new Point(15, 48);
            lblAdSoyad.Name = "lblAdSoyad";
            lblAdSoyad.Size = new Size(67, 19);
            lblAdSoyad.TabIndex = 1;
            lblAdSoyad.Text = "Ad Soyad";
            // 
            // lblFormBaslik
            // 
            lblFormBaslik.AutoSize = true;
            lblFormBaslik.Font = new Font("Segoe UI", 10.8F, FontStyle.Bold, GraphicsUnit.Point, 162);
            lblFormBaslik.ForeColor = Color.FromArgb(90, 60, 80);
            lblFormBaslik.Location = new Point(15, 12);
            lblFormBaslik.Name = "lblFormBaslik";
            lblFormBaslik.Size = new Size(161, 25);
            lblFormBaslik.TabIndex = 0;
            lblFormBaslik.Text = "Yeni Rezervasyon";
            // 
            // tmrDurum
            // 
            tmrDurum.Enabled = true;
            tmrDurum.Interval = 5000;
            tmrDurum.Tick += tmrDurum_Tick;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(255, 250, 245);
            ClientSize = new Size(982, 620);
            Controls.Add(pnlForm);
            Controls.Add(pnlSalon);
            Controls.Add(pnlUst);
            ForeColor = Color.FromArgb(160, 40, 40);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            Name = "Form1";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Rezervasyon Yönetimi";
            pnlUst.ResumeLayout(false);
            pnlUst.PerformLayout();
            pnlSalon.ResumeLayout(false);
            pnlSalon.PerformLayout();
            pnlForm.ResumeLayout(false);
            pnlForm.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)nudKisiSayisi).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private Panel pnlUst;
        private Label lblBaslik;
        private Panel pnlSalon;
        private Label lblSalonBaslik;
        private FlowLayoutPanel flpSalon;
        private Panel pnlForm;
        private Label lblFormBaslik;
        private Panel panel4;
        private Panel pnlLejantBos;
        private Panel panel2;
        private Panel panel1;
        private Label lblLejantHesap;
        private Label lblLejantRezerve;
        private Label lblLejantDolu;
        private Label lblLejantBos;
        private Panel pnlLejantHesap;
        private Panel pnlLejantRezerve;
        private Panel pnlLejantDolu;
        private Label lblTarih;
        private Label lblTelefon;
        private Label lblAdSoyad;
        private TextBox txtAdSoyad;
        private Label lblNot;
        private Label lblMasa;
        private Label lblKisi;
        private Label lblSaat;
        private DateTimePicker dtpSaat;
        private DateTimePicker dtpTarih;
        private TextBox txtTelefon;
        private ComboBox cmbMasa;
        private NumericUpDown nudKisiSayisi;
        private TextBox txtNot;
        private Button btnIptal;
        private Button btnKaydet;
        private Label lblBugun;
        private ListBox lstBugun;
        private System.Windows.Forms.Timer tmrDurum;
        private Button btnRezervasyonIptal;
        private Button btnAnaMenu;
    }
}
