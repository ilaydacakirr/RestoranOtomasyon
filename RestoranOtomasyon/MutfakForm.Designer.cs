namespace RestoranOtomasyon
{
    partial class MutfakForm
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
            components = new System.ComponentModel.Container();
            pnlUst = new Panel();
            btnAnaMenu = new Button();
            pnlFiltre = new Panel();
            lblIstasyonEt = new Label();
            cmbIstasyon = new ComboBox();
            pnlYeni = new Panel();
            pnlHazirlaniyor = new Panel();
            pnlHazir = new Panel();
            lblYeniBaslik = new Label();
            flpYeni = new FlowLayoutPanel();
            lblHazirlaniyorBaslik = new Label();
            flpHazirlaniyor = new FlowLayoutPanel();
            lblHazirBaslik = new Label();
            flpHazir = new FlowLayoutPanel();
            tmrYenile = new System.Windows.Forms.Timer(components);
            lblBaslik = new Label();
            pnlUst.SuspendLayout();
            pnlFiltre.SuspendLayout();
            pnlYeni.SuspendLayout();
            pnlHazirlaniyor.SuspendLayout();
            pnlHazir.SuspendLayout();
            SuspendLayout();
            // 
            // pnlUst
            // 
            pnlUst.BackColor = Color.FromArgb(255, 214, 224);
            pnlUst.Controls.Add(lblBaslik);
            pnlUst.Controls.Add(btnAnaMenu);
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
            // pnlFiltre
            // 
            pnlFiltre.BackColor = Color.White;
            pnlFiltre.Controls.Add(cmbIstasyon);
            pnlFiltre.Controls.Add(lblIstasyonEt);
            pnlFiltre.Location = new Point(20, 75);
            pnlFiltre.Name = "pnlFiltre";
            pnlFiltre.Size = new Size(1044, 56);
            pnlFiltre.TabIndex = 2;
            // 
            // lblIstasyonEt
            // 
            lblIstasyonEt.AutoSize = true;
            lblIstasyonEt.Font = new Font("Segoe UI", 8F);
            lblIstasyonEt.ForeColor = Color.FromArgb(130, 120, 140);
            lblIstasyonEt.Location = new Point(15, 6);
            lblIstasyonEt.Name = "lblIstasyonEt";
            lblIstasyonEt.Size = new Size(60, 19);
            lblIstasyonEt.TabIndex = 0;
            lblIstasyonEt.Text = "İstasyon";
            // 
            // cmbIstasyon
            // 
            cmbIstasyon.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbIstasyon.Font = new Font("Segoe UI", 10F);
            cmbIstasyon.FormattingEnabled = true;
            cmbIstasyon.Items.AddRange(new object[] { "Tümü", "", "Fırın", "", "Izgara", "", "Ocak", "", "Soğuk", "", "Bar" });
            cmbIstasyon.Location = new Point(15, 22);
            cmbIstasyon.Name = "cmbIstasyon";
            cmbIstasyon.Size = new Size(180, 31);
            cmbIstasyon.TabIndex = 1;
            // 
            // pnlYeni
            // 
            pnlYeni.BackColor = Color.White;
            pnlYeni.Controls.Add(flpYeni);
            pnlYeni.Controls.Add(lblYeniBaslik);
            pnlYeni.Location = new Point(20, 145);
            pnlYeni.Name = "pnlYeni";
            pnlYeni.Size = new Size(332, 495);
            pnlYeni.TabIndex = 3;
            // 
            // pnlHazirlaniyor
            // 
            pnlHazirlaniyor.BackColor = Color.White;
            pnlHazirlaniyor.Controls.Add(flpHazirlaniyor);
            pnlHazirlaniyor.Controls.Add(lblHazirlaniyorBaslik);
            pnlHazirlaniyor.Location = new Point(376, 145);
            pnlHazirlaniyor.Name = "pnlHazirlaniyor";
            pnlHazirlaniyor.Size = new Size(332, 495);
            pnlHazirlaniyor.TabIndex = 4;
            // 
            // pnlHazir
            // 
            pnlHazir.BackColor = Color.White;
            pnlHazir.Controls.Add(flpHazir);
            pnlHazir.Controls.Add(lblHazirBaslik);
            pnlHazir.Location = new Point(732, 145);
            pnlHazir.Name = "pnlHazir";
            pnlHazir.Size = new Size(332, 495);
            pnlHazir.TabIndex = 5;
            // 
            // lblYeniBaslik
            // 
            lblYeniBaslik.BackColor = Color.FromArgb(255, 214, 165);
            lblYeniBaslik.Font = new Font("Segoe UI", 10.8F, FontStyle.Bold, GraphicsUnit.Point, 162);
            lblYeniBaslik.ForeColor = Color.FromArgb(175, 90, 20);
            lblYeniBaslik.Location = new Point(0, 0);
            lblYeniBaslik.Name = "lblYeniBaslik";
            lblYeniBaslik.Size = new Size(332, 34);
            lblYeniBaslik.TabIndex = 0;
            lblYeniBaslik.Text = "YENİ";
            lblYeniBaslik.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // flpYeni
            // 
            flpYeni.AutoScroll = true;
            flpYeni.FlowDirection = FlowDirection.TopDown;
            flpYeni.Location = new Point(10, 44);
            flpYeni.Name = "flpYeni";
            flpYeni.Size = new Size(312, 440);
            flpYeni.TabIndex = 1;
            flpYeni.WrapContents = false;
            // 
            // lblHazirlaniyorBaslik
            // 
            lblHazirlaniyorBaslik.BackColor = Color.FromArgb(175, 210, 255);
            lblHazirlaniyorBaslik.Font = new Font("Segoe UI", 10.8F, FontStyle.Bold, GraphicsUnit.Point, 162);
            lblHazirlaniyorBaslik.ForeColor = Color.FromArgb(40, 80, 160);
            lblHazirlaniyorBaslik.Location = new Point(0, 0);
            lblHazirlaniyorBaslik.Name = "lblHazirlaniyorBaslik";
            lblHazirlaniyorBaslik.Size = new Size(332, 34);
            lblHazirlaniyorBaslik.TabIndex = 1;
            lblHazirlaniyorBaslik.Text = "HAZIRLANIYOR";
            lblHazirlaniyorBaslik.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // flpHazirlaniyor
            // 
            flpHazirlaniyor.AutoScroll = true;
            flpHazirlaniyor.FlowDirection = FlowDirection.TopDown;
            flpHazirlaniyor.Location = new Point(10, 44);
            flpHazirlaniyor.Name = "flpHazirlaniyor";
            flpHazirlaniyor.Size = new Size(312, 440);
            flpHazirlaniyor.TabIndex = 2;
            flpHazirlaniyor.WrapContents = false;
            // 
            // lblHazirBaslik
            // 
            lblHazirBaslik.BackColor = Color.FromArgb(178, 235, 200);
            lblHazirBaslik.Font = new Font("Segoe UI", 10.8F, FontStyle.Bold, GraphicsUnit.Point, 162);
            lblHazirBaslik.ForeColor = Color.FromArgb(34, 120, 70);
            lblHazirBaslik.Location = new Point(0, 0);
            lblHazirBaslik.Name = "lblHazirBaslik";
            lblHazirBaslik.Size = new Size(332, 34);
            lblHazirBaslik.TabIndex = 2;
            lblHazirBaslik.Text = "HAZIR";
            lblHazirBaslik.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // flpHazir
            // 
            flpHazir.AutoScroll = true;
            flpHazir.FlowDirection = FlowDirection.TopDown;
            flpHazir.Location = new Point(10, 44);
            flpHazir.Name = "flpHazir";
            flpHazir.Size = new Size(312, 440);
            flpHazir.TabIndex = 3;
            flpHazir.WrapContents = false;
            // 
            // tmrYenile
            // 
            tmrYenile.Enabled = true;
            tmrYenile.Interval = 1000;
            // 
            // lblBaslik
            // 
            lblBaslik.AutoSize = true;
            lblBaslik.Font = new Font("Segoe UI", 18F, FontStyle.Bold, GraphicsUnit.Point, 162);
            lblBaslik.ForeColor = Color.FromArgb(90, 60, 80);
            lblBaslik.Location = new Point(20, 14);
            lblBaslik.Name = "lblBaslik";
            lblBaslik.Size = new Size(343, 41);
            lblBaslik.TabIndex = 3;
            lblBaslik.Text = "Panel 4 · Mutfak Ekranı";
            // 
            // MutfakForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(255, 250, 245);
            ClientSize = new Size(1082, 653);
            Controls.Add(pnlHazir);
            Controls.Add(pnlHazirlaniyor);
            Controls.Add(pnlYeni);
            Controls.Add(pnlFiltre);
            Controls.Add(pnlUst);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            Name = "MutfakForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Mutfak Ekranı ";
            pnlUst.ResumeLayout(false);
            pnlUst.PerformLayout();
            pnlFiltre.ResumeLayout(false);
            pnlFiltre.PerformLayout();
            pnlYeni.ResumeLayout(false);
            pnlHazirlaniyor.ResumeLayout(false);
            pnlHazir.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion

        private Panel pnlUst;
        private Button btnAnaMenu;
        private Panel pnlFiltre;
        private Label lblIstasyonEt;
        private ComboBox cmbIstasyon;
        private Panel pnlYeni;
        private Label lblYeniBaslik;
        private Panel pnlHazirlaniyor;
        private Panel pnlHazir;
        private FlowLayoutPanel flpYeni;
        private FlowLayoutPanel flpHazirlaniyor;
        private Label lblHazirlaniyorBaslik;
        private Label lblHazirBaslik;
        private Label lblBaslik;
        private FlowLayoutPanel flpHazir;
        private System.Windows.Forms.Timer tmrYenile;
    }
}