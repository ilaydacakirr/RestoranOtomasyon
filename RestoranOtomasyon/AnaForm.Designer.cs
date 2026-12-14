namespace RestoranOtomasyon
{
    partial class AnaForm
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
            btnPanel1 = new Button();
            btnPanel2 = new Button();
            btnPanel3 = new Button();
            btnPanel4 = new Button();
            btnPanel5 = new Button();
            pnlUst.SuspendLayout();
            SuspendLayout();
            // 
            // pnlUst
            // 
            pnlUst.BackColor = Color.FromArgb(255, 214, 224);
            pnlUst.Controls.Add(lblBaslik);
            pnlUst.Dock = DockStyle.Top;
            pnlUst.Location = new Point(0, 0);
            pnlUst.Name = "pnlUst";
            pnlUst.Size = new Size(742, 60);
            pnlUst.TabIndex = 0;
            // 
            // lblBaslik
            // 
            lblBaslik.AutoSize = true;
            lblBaslik.Font = new Font("Segoe UI", 18F, FontStyle.Bold, GraphicsUnit.Point, 162);
            lblBaslik.ForeColor = Color.FromArgb(90, 60, 80);
            lblBaslik.Location = new Point(20, 14);
            lblBaslik.Name = "lblBaslik";
            lblBaslik.Size = new Size(329, 41);
            lblBaslik.TabIndex = 1;
            lblBaslik.Text = "Restoran Otomasyonu";
            // 
            // btnPanel1
            // 
            btnPanel1.BackColor = Color.FromArgb(178, 235, 200);
            btnPanel1.Cursor = Cursors.Hand;
            btnPanel1.FlatAppearance.BorderSize = 0;
            btnPanel1.FlatStyle = FlatStyle.Flat;
            btnPanel1.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            btnPanel1.ForeColor = Color.FromArgb(34, 120, 70);
            btnPanel1.Location = new Point(30, 90);
            btnPanel1.Name = "btnPanel1";
            btnPanel1.Size = new Size(220, 120);
            btnPanel1.TabIndex = 1;
            btnPanel1.Text = "Rezervasyon ve Salon Planı";
            btnPanel1.UseVisualStyleBackColor = false;
            btnPanel1.Click += btnPanel1_Click;
            // 
            // btnPanel2
            // 
            btnPanel2.BackColor = Color.FromArgb(175, 210, 255);
            btnPanel2.Cursor = Cursors.Hand;
            btnPanel2.FlatAppearance.BorderSize = 0;
            btnPanel2.FlatStyle = FlatStyle.Flat;
            btnPanel2.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            btnPanel2.ForeColor = Color.FromArgb(40, 80, 160);
            btnPanel2.Location = new Point(270, 90);
            btnPanel2.Name = "btnPanel2";
            btnPanel2.Size = new Size(220, 120);
            btnPanel2.TabIndex = 2;
            btnPanel2.Text = "Menü ve Alerjen";
            btnPanel2.UseVisualStyleBackColor = false;
            btnPanel2.Click += btnPanel2_Click;
            // 
            // btnPanel3
            // 
            btnPanel3.BackColor = Color.FromArgb(255, 215, 170);
            btnPanel3.Cursor = Cursors.Hand;
            btnPanel3.FlatAppearance.BorderSize = 0;
            btnPanel3.FlatStyle = FlatStyle.Flat;
            btnPanel3.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            btnPanel3.ForeColor = Color.FromArgb(160, 85, 15);
            btnPanel3.Location = new Point(30, 230);
            btnPanel3.Name = "btnPanel3";
            btnPanel3.Size = new Size(220, 120);
            btnPanel3.TabIndex = 3;
            btnPanel3.Text = "Garson Sipariş";
            btnPanel3.UseVisualStyleBackColor = false;
            btnPanel3.Click += btnPanel3_Click;
            // 
            // btnPanel4
            // 
            btnPanel4.BackColor = Color.FromArgb(255, 179, 179);
            btnPanel4.Cursor = Cursors.Hand;
            btnPanel4.FlatAppearance.BorderSize = 0;
            btnPanel4.FlatStyle = FlatStyle.Flat;
            btnPanel4.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            btnPanel4.ForeColor = Color.FromArgb(160, 40, 40);
            btnPanel4.Location = new Point(270, 230);
            btnPanel4.Name = "btnPanel4";
            btnPanel4.Size = new Size(220, 120);
            btnPanel4.TabIndex = 4;
            btnPanel4.Text = "Mutfak Ekranı";
            btnPanel4.UseVisualStyleBackColor = false;
            btnPanel4.Click += btnPanel4_Click;
            // 
            // btnPanel5
            // 
            btnPanel5.BackColor = Color.FromArgb(205, 169, 200);
            btnPanel5.Cursor = Cursors.Hand;
            btnPanel5.FlatAppearance.BorderSize = 0;
            btnPanel5.FlatStyle = FlatStyle.Flat;
            btnPanel5.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            btnPanel5.ForeColor = Color.FromArgb(110, 85, 107);
            btnPanel5.Location = new Point(510, 156);
            btnPanel5.Name = "btnPanel5";
            btnPanel5.Size = new Size(220, 120);
            btnPanel5.TabIndex = 5;
            btnPanel5.Text = "Mutfak Ekranı";
            btnPanel5.UseVisualStyleBackColor = false;
            btnPanel5.Click += btnPanel5_Click;
            // 
            // AnaForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(255, 250, 245);
            ClientSize = new Size(742, 393);
            Controls.Add(btnPanel5);
            Controls.Add(btnPanel4);
            Controls.Add(btnPanel3);
            Controls.Add(btnPanel2);
            Controls.Add(btnPanel1);
            Controls.Add(pnlUst);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            Name = "AnaForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Restoran Otomasyonu";
            Load += AnaForm_Load;
            pnlUst.ResumeLayout(false);
            pnlUst.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private Panel pnlUst;
        private Label lblBaslik;
        private Button btnPanel1;
        private Button btnPanel2;
        private Button btnPanel3;
        private Button btnPanel4;
        private Button btnPanel5;
    }
}