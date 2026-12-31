using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace RestoranOtomasyon
{
    public partial class AnaForm : Form
    {
        public AnaForm()
        {
            InitializeComponent();
        }

        private void AnaForm_Load(object sender, EventArgs e)
        {
            try
            {
                Veri.MenuVerisiYukle();
                Veritabani.MenuYukle();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Menü yüklenemedi: " + ex.Message);
            }
        }

        private void btnPanel1_Click(object sender, EventArgs e)
        {
            Form1 panel = new Form1();
            this.Hide();
            panel.ShowDialog();
            this.Show();
        }

        private void btnPanel2_Click(object sender, EventArgs e)
        {
            MenuForm panel = new MenuForm();
            this.Hide();
            panel.ShowDialog();
            this.Show();
        }

        private void btnPanel3_Click(object sender, EventArgs e)
        {
            SiparisForm panel = new SiparisForm();
            this.Hide();
            panel.ShowDialog();
            this.Show();
        }

        private void btnPanel4_Click(object sender, EventArgs e)
        {
            MutfakForm panel = new MutfakForm();
            this.Hide();
            panel.ShowDialog();
            this.Show();
        }

        private void btnPanel5_Click(object sender, EventArgs e)
        {
            HesapForm panel = new HesapForm();
            this.Hide();
            panel.ShowDialog();
            this.Show();
        }
    }
}