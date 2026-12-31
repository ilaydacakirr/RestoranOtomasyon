using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace RestoranOtomasyon
{
    public partial class MenuForm : Form
    {
        private List<Icerik> yeniIcerikler = new List<Icerik>();

        public MenuForm()
        {
            InitializeComponent();
            Veri.MenuVerisiYukle();

            lstMenu.SelectedIndexChanged += lstMenu_SelectedIndexChanged;
            btnIcerikEkle.Click += btnIcerikEkle_Click;
            btnIcerikSil.Click += btnIcerikSil_Click;
            btnUrunKaydet.Click += btnUrunKaydet_Click;
            btnTemizle.Click += btnTemizle_Click;
            btnUrunSil.Click += btnUrunSil_Click;
            btnIcerikOlustur.Click += btnIcerikOlustur_Click;

            AlerjenListesiniDoldur();
            IcerikKutusunuDoldur();
            MenuListesiniGuncelle();
        }

        private void AlerjenListesiniDoldur()
        {
            clbAlerjenler.Items.Clear();

            foreach (Alerjen a in Veri.Alerjenler)
            {
                clbAlerjenler.Items.Add(a);
            }
        }

        private void IcerikKutusunuDoldur()
        {
            cmbIcerik.Items.Clear();

            foreach (Icerik i in Veri.Icerikler)
            {
                cmbIcerik.Items.Add(i);
            }

            if (cmbIcerik.Items.Count > 0)
            {
                cmbIcerik.SelectedIndex = 0;
            }
        }

        private void MenuListesiniGuncelle()
        {
            lstMenu.Items.Clear();

            foreach (MenuOgesi m in Veri.MenuOgeleri)
            {
                lstMenu.Items.Add(m);
            }
        }

        private void IcerikListesiniYenile()
        {
            lstIcerikler.Items.Clear();

            foreach (Icerik i in yeniIcerikler)
            {
                lstIcerikler.Items.Add(i.Ad + "  ·  " + i.AlerjenMetni());
            }

            lblOzet.Text = Icerik.ListeAlerjenMetni(yeniIcerikler);
        }

        private void FormuTemizle()
        {
            txtUrunAdi.Clear();
            cmbKategori.SelectedIndex = -1;
            cmbIstasyon.SelectedIndex = -1;
            nudFiyat.Value = 0;
            nudSure.Value = 10;
            yeniIcerikler.Clear();
            IcerikListesiniYenile();
            lstMenu.SelectedIndex = -1;
        }

        private void lstMenu_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (lstMenu.SelectedItem == null)
            {
                return;
            }

            MenuOgesi secili = (MenuOgesi)lstMenu.SelectedItem;

            txtUrunAdi.Text = secili.Ad;
            cmbKategori.Text = secili.Kategori;
            nudFiyat.Value = secili.Fiyat;

            if (secili is Yemek)
            {
                Yemek yemek = (Yemek)secili;
                nudSure.Value = yemek.HazirlamaDk;
                cmbIstasyon.Text = yemek.Istasyon;
            }

            if (secili is Icecek)
            {
                Icecek icecek = (Icecek)secili;
                nudSure.Value = 1;

                if (icecek.Soguk)
                {
                    cmbIstasyon.Text = "Soğuk";
                }
                else
                {
                    cmbIstasyon.Text = "Bar";
                }
            }

            yeniIcerikler.Clear();

            foreach (Icerik i in secili.Icerikler)
            {
                yeniIcerikler.Add(i);
            }

            IcerikListesiniYenile();
        }

        private void btnIcerikEkle_Click(object sender, EventArgs e)
        {
            if (cmbIcerik.SelectedItem == null)
            {
                MessageBox.Show("Önce bir içerik seç.");
                return;
            }

            Icerik secilen = (Icerik)cmbIcerik.SelectedItem;

            if (yeniIcerikler.Contains(secilen))
            {
                MessageBox.Show("Bu içerik zaten ekli.");
                return;
            }

            yeniIcerikler.Add(secilen);
            IcerikListesiniYenile();
        }

        private void btnIcerikSil_Click(object sender, EventArgs e)
        {
            if (lstIcerikler.SelectedIndex == -1)
            {
                MessageBox.Show("Silinecek içeriği listeden seç.");
                return;
            }

            yeniIcerikler.RemoveAt(lstIcerikler.SelectedIndex);
            IcerikListesiniYenile();
        }

        private void btnUrunKaydet_Click(object sender, EventArgs e)
        {
            try
            {
                string urunAdi = txtUrunAdi.Text.Trim();

                if (urunAdi == "")
                {
                    MessageBox.Show("Ürün adı boş bırakılamaz.");
                    return;
                }

                if (cmbKategori.SelectedItem == null)
                {
                    MessageBox.Show("Kategori seçmelisin.");
                    return;
                }

                if (nudFiyat.Value <= 0)
                {
                    MessageBox.Show("Fiyat 0'dan büyük olmalı.");
                    return;
                }

                MenuOgesi yeni;

                if (cmbKategori.Text == "İçecek")
                {
                    if (cmbIstasyon.Text != "Soğuk" && cmbIstasyon.Text != "Bar")
                    {
                        MessageBox.Show("İçecek için istasyon Soğuk veya Bar olmalı.");
                        return;
                    }

                    bool soguk = (cmbIstasyon.Text == "Soğuk");
                    yeni = new Icecek(urunAdi, nudFiyat.Value, cmbKategori.Text, soguk);
                }
                else
                {
                    if (cmbIstasyon.SelectedItem == null)
                    {
                        MessageBox.Show("İstasyon seçmelisin.");
                        return;
                    }

                    if (cmbIstasyon.Text == "Bar")
                    {
                        MessageBox.Show("Bar istasyonu sadece içecekler için.");
                        return;
                    }

                    yeni = new Yemek(urunAdi, nudFiyat.Value, cmbKategori.Text,
                                     (int)nudSure.Value, cmbIstasyon.Text);
                }

                foreach (Icerik i in yeniIcerikler)
                {
                    yeni.IcerikEkle(i);
                }

                for (int i = 0; i < Veri.MenuOgeleri.Count; i++)
                {
                    if (Veri.MenuOgeleri[i].Ad.ToLower() == yeni.Ad.ToLower())
                    {
                        Veri.MenuOgeleri.RemoveAt(i);
                        break;
                    }
                }

                Veri.MenuOgeleri.Add(yeni);
                MenuListesiniGuncelle();
                VeritabaninaKaydet();
                FormuTemizle();
                MessageBox.Show("Ürün kaydedildi.");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Bir hata oluştu: " + ex.Message);
            }
        }

        private void btnTemizle_Click(object sender, EventArgs e)
        {
            FormuTemizle();
        }

        private void btnUrunSil_Click(object sender, EventArgs e)
        {
            if (lstMenu.SelectedItem == null)
            {
                MessageBox.Show("Silinecek ürünü menüden seç.");
                return;
            }

            MenuOgesi secili = (MenuOgesi)lstMenu.SelectedItem;

            DialogResult cevap = MessageBox.Show(secili.Ad + " menüden silinsin mi?", "Onay", MessageBoxButtons.YesNo);

            if (cevap == DialogResult.No)
            {
                return;
            }

            Veri.MenuOgeleri.Remove(secili);
            MenuListesiniGuncelle();
            VeritabaninaKaydet();
            FormuTemizle();
        }

        private void btnIcerikOlustur_Click(object sender, EventArgs e)
        {
            string icerikAdi = txtIcerikAdi.Text.Trim();

            if (icerikAdi == "")
            {
                MessageBox.Show("İçerik adı boş bırakılamaz.");
                return;
            }

            Icerik bulunan = null;

            foreach (Icerik mevcut in Veri.Icerikler)
            {
                if (mevcut.Ad.ToLower() == icerikAdi.ToLower())
                {
                    bulunan = mevcut;
                }
            }

            if (bulunan == null)
            {
                Icerik yeni = new Icerik(icerikAdi);

                foreach (Alerjen a in clbAlerjenler.CheckedItems)
                {
                    yeni.AlerjenEkle(a);
                }

                Veri.Icerikler.Add(yeni);
                MessageBox.Show("İçerik oluşturuldu.");
            }
            else
            {
                bulunan.AlerjenleriTemizle();

                foreach (Alerjen a in clbAlerjenler.CheckedItems)
                {
                    bulunan.AlerjenEkle(a);
                }

                MessageBox.Show(bulunan.Ad + " içeriğinin alerjenleri güncellendi.");
            }

            IcerikKutusunuDoldur();
            IcerikListesiniYenile();
            MenuListesiniGuncelle();
            VeritabaninaKaydet();

            txtIcerikAdi.Clear();

            for (int i = 0; i < clbAlerjenler.Items.Count; i++)
            {
                clbAlerjenler.SetItemChecked(i, false);
            }
        }

        private void btnAnaMenu_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void VeritabaninaKaydet()
        {
            try
            {
                Veritabani.MenuKaydet();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Veritabanına kaydedilemedi: " + ex.Message);
            }
        }
    }
}