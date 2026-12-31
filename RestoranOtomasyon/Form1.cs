namespace RestoranOtomasyon
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
            Veri.OrnekVeriYukle();

            try
            {
                Veritabani.RezervasyonlariYukle();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Veriler yüklenemedi: " + ex.Message);
            }

            KartlariOlustur();
            MasaListesiniGuncelle();
            BugunkuListeyiGuncelle();
        }

        private void KartlariOlustur()
        {
            flpSalon.Controls.Clear();

            foreach (Masa masa in Veri.Masalar)
            {
                Panel kart = new Panel();
                kart.Size = new Size(180, 110);
                kart.Margin = new Padding(6);
                kart.BackColor = DurumRengi(masa.Durum);
                kart.Cursor = Cursors.Hand;
                kart.Tag = masa;

                Color yazi = YaziRengi(masa.Durum);

                Label lblAd = EtiketOlustur(masa.ToString(), 14, FontStyle.Bold, 10, yazi);
                Label lblKisi = EtiketOlustur(masa.Kapasite + " kişi", 10, FontStyle.Regular, 45, yazi);
                Label lblDurum = EtiketOlustur(masa.Durum, 10, FontStyle.Bold, 72, yazi);

                lblAd.Tag = masa;
                lblKisi.Tag = masa;
                lblDurum.Tag = masa;

                kart.Click += Kart_Click;
                lblAd.Click += Kart_Click;
                lblKisi.Click += Kart_Click;
                lblDurum.Click += Kart_Click;

                kart.Controls.Add(lblAd);
                kart.Controls.Add(lblKisi);
                kart.Controls.Add(lblDurum);

                flpSalon.Controls.Add(kart);
            }
        }

        private void Kart_Click(object sender, EventArgs e)
        {
            Control tiklanan = (Control)sender;
            Masa masa = (Masa)tiklanan.Tag;

            string bilgi = masa + "\nKapasite: " + masa.Kapasite + " kişi\nDurum: " + masa.Durum;

            foreach (Rezervasyon r in Veri.Rezervasyonlar)
            {
                if (r.Masa == masa && r.IptalEdildi == false && r.TarihSaat.Date == dtpTarih.Value.Date)
                {
                    bilgi = bilgi + "\nRezervasyon: " + r;

                    if (r.NotMetni != "")
                    {
                        bilgi = bilgi + "\nNot: " + r.NotMetni;
                    }
                }
            }

            MessageBox.Show(bilgi);
        }

        private Label EtiketOlustur(string metin, float punto, FontStyle stil, int y, Color renk)
        {
            Label etiket = new Label();
            etiket.Text = metin;
            etiket.Font = new Font("Segoe UI", punto, stil);
            etiket.ForeColor = renk;
            etiket.AutoSize = false;
            etiket.Size = new Size(180, 28);
            etiket.Location = new Point(0, y);
            etiket.TextAlign = ContentAlignment.MiddleCenter;
            return etiket;
        }

        private Color DurumRengi(string durum)
        {
            if (durum == Masa.Dolu) return Color.FromArgb(255, 179, 179);
            if (durum == Masa.Rezerve) return Color.FromArgb(255, 214, 165);
            if (durum == Masa.HesapBekliyor) return Color.FromArgb(175, 210, 255);
            return Color.FromArgb(178, 235, 200);
        }

        private Color YaziRengi(string durum)
        {
            if (durum == Masa.Dolu) return Color.FromArgb(160, 40, 40);
            if (durum == Masa.Rezerve) return Color.FromArgb(175, 90, 20);
            if (durum == Masa.HesapBekliyor) return Color.FromArgb(40, 80, 160);
            return Color.FromArgb(34, 120, 70);
        }

        private void MasaListesiniGuncelle()
        {
            cmbMasa.Items.Clear();
            int kisi = (int)nudKisiSayisi.Value;

            foreach (Masa masa in Veri.Masalar)
            {
                if (masa.Kapasite >= kisi)
                {
                    cmbMasa.Items.Add(masa);
                }
            }

            if (cmbMasa.Items.Count > 0)
            {
                cmbMasa.SelectedIndex = 0;
            }
        }

        private void BugunkuListeyiGuncelle()
        {
            lstBugun.Items.Clear();

            foreach (Rezervasyon r in Veri.Rezervasyonlar)
            {
                if (r.IptalEdildi == false && r.TarihSaat.Date == DateTime.Today)
                {
                    lstBugun.Items.Add(r);
                }
            }
        }

        private void FormuTemizle()
        {
            txtAdSoyad.Clear();
            txtTelefon.Clear();
            txtNot.Clear();
            nudKisiSayisi.Value = 1;
            MasaListesiniGuncelle();
        }

        private void nudKisiSayisi_ValueChanged(object sender, EventArgs e)
        {
            MasaListesiniGuncelle();
        }

        private void btnKaydet_Click(object sender, EventArgs e)
        {
            try
            {
                if (txtAdSoyad.Text == "")
                {
                    MessageBox.Show("Ad Soyad boş bırakılamaz.");
                    return;
                }

                if (txtTelefon.Text.Length != 11)
                {
                    MessageBox.Show("Telefon 11 haneli olmalıdır.");
                    return;
                }

                foreach (char harf in txtTelefon.Text)
                {
                    if (char.IsDigit(harf) == false)
                    {
                        MessageBox.Show("Telefon sadece rakamlardan oluşmalıdır.");
                        return;
                    }
                }

                if (cmbMasa.SelectedItem == null)
                {
                    MessageBox.Show("Bu kişi sayısına uygun masa yok.");
                    return;
                }

                Masa masa = (Masa)cmbMasa.SelectedItem;
                int kisi = (int)nudKisiSayisi.Value;
                DateTime tarihSaat = dtpTarih.Value.Date + dtpSaat.Value.TimeOfDay;

                if (tarihSaat < DateTime.Now)
                {
                    MessageBox.Show("Geçmiş bir saate rezervasyon yapılamaz.");
                    return;
                }

                Rezervasyon yeni = new Rezervasyon(txtAdSoyad.Text, txtTelefon.Text, tarihSaat, kisi, masa, txtNot.Text);

                foreach (Rezervasyon mevcut in Veri.Rezervasyonlar)
                {
                    if (yeni.CakismaVarMi(mevcut))
                    {
                        MessageBox.Show("Bu masada bu saatte başka bir rezervasyon var.");
                        return;
                    }
                }

                Veritabani.RezervasyonEkle(yeni);
                Veri.Rezervasyonlar.Add(yeni);
                BugunkuListeyiGuncelle();
                FormuTemizle();
                MessageBox.Show("Rezervasyon kaydedildi.");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Bir hata oluştu: " + ex.Message);
            }
        }

        private void btnIptal_Click(object sender, EventArgs e)
        {
            FormuTemizle();
        }

        private void tmrDurum_Tick(object sender, EventArgs e)
        {
            foreach (Rezervasyon r in Veri.Rezervasyonlar)
            {
                if (r.IptalEdildi == false && r.TarihSaat.Date == DateTime.Today)
                {
                    DateTime acilis = r.TarihSaat.AddMinutes(-30);
                    DateTime dusme = r.TarihSaat.AddMinutes(15);

                    if (DateTime.Now >= dusme)
                    {
                        if (r.Masa.Durum == Masa.Rezerve)
                        {
                            r.Masa.DurumDegistir(Masa.Bos);
                        }

                        try
                        {
                            Veritabani.RezervasyonIptal(r);
                            r.Iptal();

                            
                        }
                        catch (Exception ex)
                        {
                            MessageBox.Show("İptal edilemedi: " + ex.Message);
                            return;
                        }
                    }
                    else if (DateTime.Now >= acilis && r.Masa.Durum == Masa.Bos)
                    {
                        r.Masa.DurumDegistir(Masa.Rezerve);
                    }
                }
            }

            KartlariOlustur();
            BugunkuListeyiGuncelle();
        }

        private void flpSalon_Paint(object sender, PaintEventArgs e)
        {
        }

        private void btnRezervasyonIptal_Click(object sender, EventArgs e)
        {
            if (lstBugun.SelectedItem == null)
            {
                MessageBox.Show("İptal edilecek rezervasyonu listeden seç.");
                return;
            }

            Rezervasyon r = (Rezervasyon)lstBugun.SelectedItem;
            r.Iptal();

            if (r.Masa.Durum == Masa.Rezerve && DateTime.Now >= r.TarihSaat.AddMinutes(-30))
            {
                r.Masa.DurumDegistir(Masa.Bos);
            }

            BugunkuListeyiGuncelle();
            KartlariOlustur();
            MessageBox.Show("Rezervasyon iptal edildi.");
        }

        private void btnAnaMenu_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void pnlUst_Paint(object sender, PaintEventArgs e)
        {
        }

       
    }
}