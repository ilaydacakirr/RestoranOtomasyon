using System;
using System.Collections.Generic;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace RestoranOtomasyon
{
    public partial class SiparisForm : Form
    {
        private const string FiltreYok = "Filtre yok";

        private Siparis siparis;
        private string aktifKategori = "Ana Yemek";

        public SiparisForm()
        {
            InitializeComponent();
            Veri.OrnekVeriYukle();
            Veri.MenuVerisiYukle();

            // Olayları kodla bağlıyoruz
            btnKatCorba.Click += btnKatCorba_Click;
            btnKatAna.Click += btnKatAna_Click;
            btnKatSalata.Click += btnKatSalata_Click;
            btnKatIcecek.Click += btnKatIcecek_Click;
            btnKatTatli.Click += btnKatTatli_Click;

            cmbMasa.SelectedIndexChanged += cmbMasa_SelectedIndexChanged;
            cmbFiltre.SelectedIndexChanged += cmbFiltre_SelectedIndexChanged;
            lstAdisyon.SelectedIndexChanged += lstAdisyon_SelectedIndexChanged;
            btnNotEkle.Click += btnNotEkle_Click;

            btnKalemCikar.Click += btnKalemCikar_Click;
            btnSiparisKaydet.Click += btnSiparisKaydet_Click;
            btnMutfak.Click += btnMutfak_Click;
            
            btnAnaMenu.Click += btnAnaMenu_Click;
            this.FormClosing += SiparisForm_FormClosing;

            nudKisi.Minimum = 1;
            nudKisi.Maximum = 20;
            lblNotEt.Text = "Sipariş Notu (seçili ürün için)";

            MasalariDoldur();
            FiltreyiDoldur();
            AdisyonuYenile();
            UrunleriListele();
        }

        // Salon planından belirli bir masayla açmak için (isteğe bağlı)
        public SiparisForm(Masa masa) : this()
        {
            cmbMasa.SelectedItem = masa;
        }

        // ===== Listeleri doldurma =====

        private void MasalariDoldur()
        {
            cmbMasa.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbMasa.Items.Clear();

            foreach (Masa m in Veri.Masalar)
            {
                cmbMasa.Items.Add(m);
            }
        }

        private void FiltreyiDoldur()
        {
            cmbFiltre.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbFiltre.Items.Clear();
            cmbFiltre.Items.Add(FiltreYok);

            foreach (Alerjen a in Veri.Alerjenler)
            {
                cmbFiltre.Items.Add(a.Ad);
            }

            cmbFiltre.SelectedIndex = 0;
        }

        // Seçili alerjen filtresi, yoksa boş metin
        private string FiltreAdi()
        {
            if (cmbFiltre.SelectedItem == null || cmbFiltre.Text == FiltreYok)
            {
                return "";
            }

            return cmbFiltre.Text;
        }

        // ===== Menü kartları =====

        private void UrunleriListele()
        {
            flpUrunler.SuspendLayout();
            flpUrunler.Controls.Clear();

            string filtre = FiltreAdi();

            foreach (MenuOgesi m in Veri.MenuOgeleri)
            {
                if (m.Kategori != aktifKategori)
                {
                    continue;
                }

                string alerjenYazi = m.AlerjenMetni();

                if (alerjenYazi == "-")
                {
                    alerjenYazi = "Alerjen yok";
                }

                Button kart = new Button();
                kart.Width = 170;
                kart.Height = 95;
                kart.Margin = new Padding(6);
                kart.FlatStyle = FlatStyle.Flat;
                kart.Text = m.Ad + "\n" + m.Fiyat.ToString("N2") + " TL\n" + alerjenYazi;
                kart.Tag = m;

                // Filtredeki alerjeni içeren ürün kırmızımsı görünür
                if (filtre != "" && m.AlerjenVarMi(filtre))
                {
                    kart.BackColor = Color.MistyRose;
                }
                else
                {
                    kart.BackColor = Color.White;
                }

                kart.Click += UrunKarti_Click;
                flpUrunler.Controls.Add(kart);
            }

            flpUrunler.ResumeLayout();
        }

        private void KategoriSec(string kategori)
        {
            aktifKategori = kategori;
            UrunleriListele();
        }

        private void btnKatCorba_Click(object sender, EventArgs e)
        {
            KategoriSec("Çorbalar");
        }

        private void btnKatAna_Click(object sender, EventArgs e)
        {
            KategoriSec("Ana Yemek");
        }

        private void btnKatSalata_Click(object sender, EventArgs e)
        {
            KategoriSec("Salata");
        }

        private void btnKatIcecek_Click(object sender, EventArgs e)
        {
            KategoriSec("İçecek");
        }

        private void btnKatTatli_Click(object sender, EventArgs e)
        {
            KategoriSec("Tatlı");
        }

        private void UrunKarti_Click(object sender, EventArgs e)
        {
            if (siparis == null)
            {
                MessageBox.Show("Önce masa seçmelisin.");
                return;
            }

            Button kart = (Button)sender;
            MenuOgesi urun = (MenuOgesi)kart.Tag;

            siparis.KalemEkle(urun);
            AdisyonuYenile();
        }

        // ===== Masa ve filtre seçimi =====

        private void cmbMasa_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cmbMasa.SelectedItem == null)
            {
                siparis = null;
                AdisyonuYenile();
                return;
            }

            Masa masa = (Masa)cmbMasa.SelectedItem;

            if (masa.Durum == Masa.HesapBekliyor)
            {
                MessageBox.Show(masa.ToString() + " hesap bekliyor, yeni sipariş alınamaz.");
                cmbMasa.SelectedIndex = -1;
                return;
            }

            Siparis acik = Veri.AcikSiparisBul(masa);

            if (acik != null)
            {
                // Masanın açık adisyonu var, bilgileri forma yükle
                siparis = acik;
                txtGarson.Text = acik.Garson;
                nudKisi.Value = acik.KisiSayisi;

                int sira = cmbFiltre.Items.IndexOf(acik.AlerjenFiltresi);

                if (sira >= 0)
                {
                    cmbFiltre.SelectedIndex = sira;
                }
                else
                {
                    cmbFiltre.SelectedIndex = 0;
                }
            }
            else
            {
                siparis = new Siparis(masa, txtGarson.Text.Trim(), (int)nudKisi.Value);
            }

            AdisyonuYenile();
        }

        private void cmbFiltre_SelectedIndexChanged(object sender, EventArgs e)
        {
            UrunleriListele();
            UyariyiGuncelle();
        }

        // ===== Adisyon =====

        private void AdisyonuYenile()
        {
            int secili = lstAdisyon.SelectedIndex;
            lstAdisyon.Items.Clear();

            if (siparis == null)
            {
                lblAdisyonNo.Text = "Adisyon #-";
                lblToplam.Text = "Toplam: 0,00 TL";
                lblUyari.Text = "";
                return;
            }

            foreach (SiparisKalem k in siparis.Kalemler)
            {
                lstAdisyon.Items.Add(k);
            }

            if (secili >= 0 && secili < lstAdisyon.Items.Count)
            {
                lstAdisyon.SelectedIndex = secili;
            }

            if (siparis.Id == 0)
            {
                lblAdisyonNo.Text = "Adisyon #(yeni)";
            }
            else
            {
                lblAdisyonNo.Text = "Adisyon #" + siparis.Id;
            }

            lblToplam.Text = "Toplam: " + siparis.ToplamHesapla().ToString("N2") + " TL";
            UyariyiGuncelle();
        }

        private void UyariyiGuncelle()
        {
            lblUyari.Text = "";
            string filtre = FiltreAdi();

            if (siparis == null || filtre == "")
            {
                return;
            }

            int sayi = siparis.AlerjenliKalemSayisi(filtre);

            if (sayi > 0)
            {
                lblUyari.Text = "Uyarı: Müşteri filtresi " + filtre + ". " + sayi +
                                " üründe " + filtre + " var, garson onayı gerekli.";
            }
        }

        private void lstAdisyon_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (lstAdisyon.SelectedItem == null)
            {
                txtNot.Clear();
                return;
            }

            SiparisKalem kalem = (SiparisKalem)lstAdisyon.SelectedItem;
            txtNot.Text = kalem.Not;
        }

        // Not kutusundan çıkılınca seçili ürüne not yazılır
        private void btnNotEkle_Click(object sender, EventArgs e)
        {
            if (lstAdisyon.SelectedItem == null)
            {
                MessageBox.Show("Notun ekleneceği ürünü adisyondan seç.");
                return;
            }

            SiparisKalem kalem = (SiparisKalem)lstAdisyon.SelectedItem;

            try
            {
                kalem.NotYaz(txtNot.Text.Trim());
                AdisyonuYenile();
            }
            catch (InvalidOperationException ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void btnKalemCikar_Click(object sender, EventArgs e)
        {
            if (lstAdisyon.SelectedItem == null)
            {
                MessageBox.Show("Çıkarılacak ürünü adisyondan seç.");
                return;
            }

            SiparisKalem kalem = (SiparisKalem)lstAdisyon.SelectedItem;

            try
            {
                siparis.KalemAzalt(kalem);
                AdisyonuYenile();
            }
            catch (InvalidOperationException ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        // ===== Kaydet / mutfağa gönder / böl =====

        // Ortak kontroller, hepsi geçerse sipariş bilgilerini günceller
        private bool SiparisHazirMi()
        {
            if (siparis == null)
            {
                MessageBox.Show("Önce masa seçmelisin.");
                return false;
            }

            if (txtGarson.Text.Trim() == "")
            {
                MessageBox.Show("Garson adını yazmalısın.");
                txtGarson.Focus();
                return false;
            }

            if (siparis.Kalemler.Count == 0)
            {
                MessageBox.Show("Adisyonda ürün yok.");
                return false;
            }

            if (nudKisi.Value > siparis.Masa.Kapasite)
            {
                MessageBox.Show(siparis.Masa.ToString() + " kapasitesi " +
                                siparis.Masa.Kapasite + " kişi.");
                return false;
            }

            siparis.BilgiGuncelle(txtGarson.Text.Trim(), (int)nudKisi.Value, FiltreAdi());
            return true;
        }

        private void KayitListesineEkle()
        {
            if (Veri.Siparisler.Contains(siparis) == false)
            {
                Veri.Siparisler.Add(siparis);
            }
        }

        private void btnSiparisKaydet_Click(object sender, EventArgs e)
        {
            if (SiparisHazirMi() == false)
            {
                return;
            }

            try
            {
                siparis.Kaydet();
                KayitListesineEkle();
                AdisyonuYenile();
                MessageBox.Show("Sipariş kaydedildi.");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Bir hata oluştu: " + ex.Message);
            }
        }

        private void btnMutfak_Click(object sender, EventArgs e)
        {
            if (SiparisHazirMi() == false)
            {
                return;
            }

            // Alerjen filtresi varsa garson onayı iste
            string filtre = FiltreAdi();

            if (filtre != "")
            {
                int sayi = siparis.AlerjenliKalemSayisi(filtre);

                if (sayi > 0)
                {
                    DialogResult cevap = MessageBox.Show(
                        sayi + " üründe " + filtre + " var. Garson onayıyla mutfağa gönderilsin mi?",
                        "Alerjen Uyarısı", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);

                    if (cevap == DialogResult.No)
                    {
                        return;
                    }
                }
            }

            try
            {
                siparis.MutfagaGonder();
                KayitListesineEkle();
                AdisyonuYenile();
                lblUyari.Text = "Sipariş mutfağa gönderildi.";
            }
            catch (InvalidOperationException ex)
            {
                MessageBox.Show(ex.Message);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Bir hata oluştu: " + ex.Message);
            }
        }

       

        private void btnAnaMenu_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void SiparisForm_FormClosing(object sender, FormClosingEventArgs e)
        {
            if (siparis != null && siparis.Kalemler.Count > 0 &&
                Veri.Siparisler.Contains(siparis) == false)
            {
                DialogResult cevap = MessageBox.Show(
                    "Sipariş kaydedilmedi. Yine de çıkılsın mı?", "Onay", MessageBoxButtons.YesNo);

                if (cevap == DialogResult.No)
                {
                    e.Cancel = true;
                }
            }
        }

        private void btnBol_Click_1(object sender, EventArgs e)
        {
            Masa masa = (Masa)cmbMasa.SelectedItem;

            if (masa == null || Veri.AcikSiparisBul(masa) == null)
            {
                MessageBox.Show("Önce masa seçip siparişi mutfağa gönder.");
                return;
            }

            HesapForm panel = new HesapForm();
            panel.MasaSec(masa);
            panel.ShowDialog();
            this.Close();
        }
    }
}