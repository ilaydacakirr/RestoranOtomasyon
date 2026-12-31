using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace RestoranOtomasyon
{
    public partial class HesapForm : Form
    {
        private Siparis siparis;

        public HesapForm()
        {
            InitializeComponent();
            Veri.OrnekVeriYukle();

            cmbMasa.SelectedIndexChanged += cmbMasa_SelectedIndexChanged;
            rbEsit.CheckedChanged += Secim_Degisti;
            rbKalem.CheckedChanged += Secim_Degisti;
            nudKisi.ValueChanged += Secim_Degisti;
            btnAta.Click += btnAta_Click;
            btnHesapla.Click += btnHesapla_Click;
            btnAnaMenu.Click += btnAnaMenu_Click;

            KisileriDoldur();
            MasalariDoldur();
        }

        public void MasaSec(Masa masa)
        {
            cmbMasa.SelectedItem = masa;
        }

        private void MasalariDoldur()
        {
            cmbMasa.Items.Clear();

            foreach (Masa masa in Veri.Masalar)
            {
                if (Veri.AcikSiparisBul(masa) != null)
                {
                    cmbMasa.Items.Add(masa);
                }
            }

            if (cmbMasa.Items.Count > 0)
            {
                cmbMasa.SelectedIndex = 0;
            }
            else
            {
                siparis = null;
                EkraniYenile();
            }
        }

        private void KisileriDoldur()
        {
            cmbKisi.Items.Clear();

            for (int i = 1; i <= nudKisi.Value; i++)
            {
                cmbKisi.Items.Add(i + ". Kişi");
            }

            cmbKisi.SelectedIndex = 0;
        }

        private void cmbMasa_SelectedIndexChanged(object sender, EventArgs e)
        {
            siparis = null;

            if (cmbMasa.SelectedItem != null)
            {
                siparis = Veri.AcikSiparisBul((Masa)cmbMasa.SelectedItem);
            }

            EkSiparisKontrol();
            EkraniYenile();
        }

        private void Secim_Degisti(object sender, EventArgs e)
        {
            KisileriDoldur();

            if (siparis != null && OdemeBasladiMi() == false)
            {
                siparis.Hesaplar.Clear();
            }

            EkraniYenile();
        }

        private bool OdemeBasladiMi()
        {
            foreach (KisiHesap h in siparis.Hesaplar)
            {
                if (h.OdendiMi())
                {
                    return true;
                }
            }

            return false;
        }

        private bool BekleyenUrunVarMi()
        {
            foreach (SiparisKalem k in siparis.Kalemler)
            {
                if (k.Durum == SiparisKalem.Bekliyor)
                {
                    return true;
                }
            }

            return false;
        }

        private void EkSiparisKontrol()
        {
            if (siparis == null || siparis.Hesaplar.Count == 0 || BekleyenUrunVarMi())
            {
                return;
            }

            long fark = Para.KurusaCevir(siparis.ToplamHesapla());

            foreach (KisiHesap h in siparis.Hesaplar)
            {
                fark = fark - h.Pay;
            }

            if (fark > 0)
            {
                if (OdemeBasladiMi())
                {
                    KisiHesap ek = new KisiHesap("Ek sipariş");
                    ek.PayEkle(fark);
                    siparis.Hesaplar.Add(ek);
                }
                else
                {
                    siparis.Hesaplar.Clear();
                }
            }
        }

        private void EkraniYenile()
        {
            int secili = lstKalemler.SelectedIndex;
            lstKalemler.Items.Clear();
            lstKisiler.Items.Clear();

            if (siparis == null)
            {
                lblAdisyonNo.Text = "Adisyon #-";
                lblToplam.Text = "Toplam: 0,00 TL";
                lblKalan.Text = "Kalan: 0,00 TL";
                btnAta.Enabled = false;
                btnHesapla.Enabled = false;
                btnOde.Enabled = false;
                return;
            }

            foreach (SiparisKalem k in siparis.Kalemler)
            {
                string satir = k.Adet + "x " + k.Urun.Ad + "  " + Para.Yaz(Para.KurusaCevir(k.Tutar()));

                if (rbKalem.Checked && k.KisiNo > 0)
                {
                    satir = satir + "  → " + k.KisiNo + ". Kişi";
                }

                lstKalemler.Items.Add(satir);
            }

            if (secili < lstKalemler.Items.Count)
            {
                lstKalemler.SelectedIndex = secili;
            }

            long kalan = Para.KurusaCevir(siparis.ToplamHesapla());

            foreach (KisiHesap h in siparis.Hesaplar)
            {
                lstKisiler.Items.Add(h);

                if (h.OdendiMi())
                {
                    kalan = kalan - h.Pay;
                }
            }

            lblAdisyonNo.Text = "Adisyon #" + siparis.Id;
            lblToplam.Text = "Toplam: " + Para.Yaz(Para.KurusaCevir(siparis.ToplamHesapla()));
            lblKalan.Text = "Kalan: " + Para.Yaz(kalan);

            btnHesapla.Enabled = OdemeBasladiMi() == false;
            btnAta.Enabled = rbKalem.Checked && OdemeBasladiMi() == false;
            btnOde.Enabled = siparis.Hesaplar.Count > 0;
        }

        private void btnAta_Click(object sender, EventArgs e)
        {
            if (lstKalemler.SelectedIndex == -1)
            {
                MessageBox.Show("Listeden bir ürün seç.");
                return;
            }

            siparis.Kalemler[lstKalemler.SelectedIndex].KisiAta(cmbKisi.SelectedIndex + 1);
            siparis.Hesaplar.Clear();
            EkraniYenile();
        }

        private void btnHesapla_Click(object sender, EventArgs e)
        {
            if (BekleyenUrunVarMi())
            {
                MessageBox.Show("Mutfağa gönderilmemiş ürün var. Önce gönder ya da adisyondan çıkar.");
                return;
            }

            try
            {
                List<KisiHesap> kisiler = new List<KisiHesap>();

                for (int i = 1; i <= nudKisi.Value; i++)
                {
                    kisiler.Add(new KisiHesap(i + ". Kişi"));
                }

                IBolmeYontemi yontem;

                if (rbEsit.Checked)
                {
                    yontem = new EsitBol();
                }
                else
                {
                    yontem = new KalemBazliBol();
                }

                yontem.Bol(siparis, kisiler);
                siparis.Hesaplar.Clear();

                foreach (KisiHesap h in kisiler)
                {
                    if (h.Pay > 0)
                    {
                        siparis.Hesaplar.Add(h);
                    }
                }

                siparis.Masa.DurumDegistir(Masa.HesapBekliyor);
                EkraniYenile();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void btnAnaMenu_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btnOde_Click_1(object sender, EventArgs e)
        {
            if (BekleyenUrunVarMi())
            {
                MessageBox.Show("Mutfağa gönderilmemiş ürün var.");
                return;
            }

            if (lstKisiler.SelectedIndex == -1)
            {
                MessageBox.Show("Ödeme yapacak kişiyi listeden seç.");
                return;
            }

            KisiHesap kisi = siparis.Hesaplar[lstKisiler.SelectedIndex];

            if (kisi.OdendiMi())
            {
                MessageBox.Show("Bu kişi zaten ödedi.");
                return;
            }


            try
            {
                string tip = rbNakit.Checked ? "Nakit" : "Kart";
                Veritabani.OdemeKaydet(siparis.Id, siparis.Masa.No, kisi.Pay / 100m, tip);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ödeme kaydedilemedi: " + ex.Message);
                return;
            }

            if (rbNakit.Checked)
            {
                kisi.Ode(new NakitOdeme(kisi.Pay));
            }
            else
            {
                kisi.Ode(new KartOdeme(kisi.Pay));
            }

            foreach (KisiHesap h in siparis.Hesaplar)
            {
                if (h.OdendiMi() == false)
                {
                    EkraniYenile();
                    return;
                }
            }

            siparis.Kapat();
            siparis.Masa.DurumDegistir(Masa.Bos);
            MessageBox.Show("Hesap kapandı. " + siparis.Masa + " boşaldı.");
            MasalariDoldur();
        }
    }
}