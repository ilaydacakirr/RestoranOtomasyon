using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace RestoranOtomasyon
{
    public partial class MutfakForm : Form
    {
        public MutfakForm()
        {
            InitializeComponent();
            Veri.OrnekVeriYukle();
            Veri.MenuVerisiYukle();

            if (cmbIstasyon.Items.Count > 0)
            {
                cmbIstasyon.SelectedIndex = 0;
            }

            // Olayları kodla bağlıyoruz (tasarımda çift tıklamıyoruz)
            cmbIstasyon.SelectedIndexChanged += cmbIstasyon_SelectedIndexChanged;
            tmrYenile.Tick += tmrYenile_Tick;
            btnAnaMenu.Click += btnAnaMenu_Click;

            KartlariYenile();
        }

        private void cmbIstasyon_SelectedIndexChanged(object sender, EventArgs e)
        {
            KartlariYenile();
        }

        // Her saniye yeni siparişlere ve geçen süreye bakar
        private void tmrYenile_Tick(object sender, EventArgs e)
        {
            // Fare tuşu basılıyken yenileme yapma, tıklama kaybolmasın
            if (Control.MouseButtons != MouseButtons.None)
            {
                return;
            }

            KartlariYenile();
        }

        private void btnAnaMenu_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        // ===== Sütunları doldurma =====

        private void KartlariYenile()
        {
            int yeniSayi = SutunuDoldur(flpYeni, SiparisKalem.Yeni);
            int hazirlaniyorSayi = SutunuDoldur(flpHazirlaniyor, SiparisKalem.Hazirlaniyor);
            int hazirSayi = SutunuDoldur(flpHazir, SiparisKalem.Hazir);

            lblYeniBaslik.Text = "YENİ (" + yeniSayi + ")";
            lblHazirlaniyorBaslik.Text = "HAZIRLANIYOR (" + hazirlaniyorSayi + ")";
            lblHazirBaslik.Text = "HAZIR (" + hazirSayi + ")";
        }

        // Verilen durumdaki kalemleri siparişe göre kart yapıp sütuna dizer
        private int SutunuDoldur(FlowLayoutPanel sutun, string durum)
        {
            sutun.SuspendLayout();

            // Eski kartları temizle
            while (sutun.Controls.Count > 0)
            {
                sutun.Controls[0].Dispose();
            }

            int kartSayisi = 0;
            string istasyon = cmbIstasyon.Text;

            foreach (Siparis s in Veri.Siparisler)
            {
                List<SiparisKalem> secilenler = new List<SiparisKalem>();

                foreach (SiparisKalem k in s.Kalemler)
                {
                    if (k.Durum == durum && IstasyonUygunMu(k.Urun, istasyon))
                    {
                        secilenler.Add(k);
                    }
                }

                if (secilenler.Count > 0)
                {
                    sutun.Controls.Add(KartOlustur(s, secilenler, durum));
                    kartSayisi++;
                }
            }

            if (kartSayisi == 0)
            {
                Label bos = EtiketOlustur("Sipariş yok", 10, 8, 265, false, Color.FromArgb(130, 120, 140));
                bos.Margin = new Padding(5);
                sutun.Controls.Add(bos);
            }

            sutun.ResumeLayout();
            return kartSayisi;
        }

        // ===== Kart =====

        private Panel KartOlustur(Siparis siparis, List<SiparisKalem> kalemler, string durum)
        {
            Color koyu = Color.FromArgb(90, 60, 80);
            Color kirmizi = Color.FromArgb(130, 20, 20);

            // Karttaki en eski gönderim zamanı
            DateTime ilkZaman = kalemler[0].GonderimZamani;

            foreach (SiparisKalem k in kalemler)
            {
                if (k.GonderimZamani < ilkZaman)
                {
                    ilkZaman = k.GonderimZamani;
                }
            }

            int saniye = (int)(DateTime.Now - ilkZaman).TotalSeconds;
            string sure = (saniye / 60).ToString("00") + ":" + (saniye % 60).ToString("00");

            // Hedef süre: karttaki yemeklerin en uzun hazırlama süresi
            int hedefDk = 0;

            foreach (SiparisKalem k in kalemler)
            {
                if (k.Urun is Yemek)
                {
                    Yemek yemek = (Yemek)k.Urun;

                    if (yemek.HazirlamaDk > hedefDk)
                    {
                        hedefDk = yemek.HazirlamaDk;
                    }
                }
            }

            if (hedefDk == 0)
            {
                hedefDk = 3;   // sadece içecek varsa
            }

            bool gecikme = (durum != SiparisKalem.Hazir) && (saniye > hedefDk * 60);

            Panel kart = new Panel();
            kart.Width = 285;
            kart.Margin = new Padding(5);

            if (gecikme)
            {
                kart.BackColor = Color.FromArgb(255, 179, 179);
            }
            else
            {
                kart.BackColor = Color.FromArgb(255, 250, 245);
            }

            int y = 8;

            // Üst satır: masa, adisyon no ve geçen süre
            kart.Controls.Add(EtiketOlustur(siparis.Masa + " · #" + siparis.Id, 10, y, 170, true, koyu));

            Label sureEtiketi = EtiketOlustur(sure, 190, y, 85, true, koyu);
            sureEtiketi.TextAlign = ContentAlignment.MiddleRight;
            kart.Controls.Add(sureEtiketi);

            y = y + 28;

            // Kalemler
            foreach (SiparisKalem k in kalemler)
            {
                string satir = k.Adet + "x " + k.Urun.Ad;

                if (k.Not != "")
                {
                    satir = satir + " (" + k.Not + ")";
                }

                kart.Controls.Add(EtiketOlustur(satir, 10, y, 265, false, koyu));
                y = y + 22;
            }

            // Alerjen uyarısı (garsonun seçtiği filtre varsa)
            string filtre = siparis.AlerjenFiltresi;

            if (filtre != "")
            {
                int alerjenli = 0;

                foreach (SiparisKalem k in kalemler)
                {
                    if (k.Urun.AlerjenVarMi(filtre))
                    {
                        alerjenli++;
                    }
                }

                if (alerjenli > 0)
                {
                    kart.Controls.Add(EtiketOlustur("ALERJEN: " + filtre + " uyarısı", 10, y, 265, true, kirmizi));
                    y = y + 22;
                }
            }

            // Gecikme uyarısı
            if (gecikme)
            {
                kart.Controls.Add(EtiketOlustur("Gecikme: hedef " + hedefDk + " dk", 10, y, 265, true, kirmizi));
                y = y + 22;
            }

            // Durumu ilerleten buton
            Button dugme = new Button();
            dugme.Location = new Point(10, y + 4);
            dugme.Size = new Size(265, 32);
            dugme.FlatStyle = FlatStyle.Flat;
            dugme.FlatAppearance.BorderSize = 0;
            dugme.Cursor = Cursors.Hand;
            dugme.Font = new Font("Segoe UI", 9, FontStyle.Bold);
            dugme.Tag = kalemler;

            if (durum == SiparisKalem.Yeni)
            {
                dugme.Text = "Başla";
                dugme.BackColor = Color.FromArgb(255, 214, 165);
                dugme.ForeColor = Color.FromArgb(175, 90, 20);
            }
            else if (durum == SiparisKalem.Hazirlaniyor)
            {
                dugme.Text = "Hazır";
                dugme.BackColor = Color.FromArgb(178, 235, 200);
                dugme.ForeColor = Color.FromArgb(34, 120, 70);
            }
            else
            {
                dugme.Text = "Servis edildi";
                dugme.BackColor = Color.FromArgb(175, 210, 255);
                dugme.ForeColor = Color.FromArgb(40, 80, 160);
            }

            dugme.Click += DurumButonu_Click;
            kart.Controls.Add(dugme);

            kart.Height = y + 46;
            return kart;
        }

        // Karttaki bütün kalemleri bir sonraki duruma geçirir
        private void DurumButonu_Click(object sender, EventArgs e)
        {
            Button dugme = (Button)sender;
            List<SiparisKalem> kalemler = (List<SiparisKalem>)dugme.Tag;

            foreach (SiparisKalem k in kalemler)
            {
                k.DurumIlerlet();
            }

            KartlariYenile();
        }

        // ===== Yardımcı metotlar =====

        private Label EtiketOlustur(string metin, int x, int y, int genislik, bool kalin, Color renk)
        {
            Label etiket = new Label();
            etiket.Text = metin;
            etiket.AutoSize = false;
            etiket.Location = new Point(x, y);
            etiket.Size = new Size(genislik, 20);
            etiket.ForeColor = renk;

            if (kalin)
            {
                etiket.Font = new Font("Segoe UI", 9, FontStyle.Bold);
            }
            else
            {
                etiket.Font = new Font("Segoe UI", 9, FontStyle.Regular);
            }

            return etiket;
        }

        // Seçili istasyona ait ürün mü?
        private bool IstasyonUygunMu(MenuOgesi urun, string istasyon)
        {
            if (istasyon == "Tümü" || istasyon == "")
            {
                return true;
            }

            return IstasyonAdi(urun) == istasyon;
        }

        // Yemekte kendi istasyonu, içecekte soğuksa Soğuk, değilse Bar
        private string IstasyonAdi(MenuOgesi urun)
        {
            if (urun is Yemek)
            {
                Yemek yemek = (Yemek)urun;
                return yemek.Istasyon;
            }

            Icecek icecek = (Icecek)urun;

            if (icecek.Soguk)
            {
                return "Soğuk";
            }

            return "Bar";
        }
    }
}