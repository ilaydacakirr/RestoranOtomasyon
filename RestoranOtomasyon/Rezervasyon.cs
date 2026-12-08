using System;
using System.Collections.Generic;
using System.Text;

namespace RestoranOtomasyon
{
    public class Rezervasyon
    {
        
        public const int SureDakika = 120;

        private string adSoyad;
        private string telefon;
        private DateTime tarihSaat;
        private int kisiSayisi;
        private Masa masa;
        private string notMetni;
        private bool iptalEdildi;

        public string AdSoyad
        {
            get { return adSoyad; }
        }

        public string Telefon
        {
            get { return telefon; }
        }

        public DateTime TarihSaat
        {
            get { return tarihSaat; }
        }

        public int KisiSayisi
        {
            get { return kisiSayisi; }
        }

        public Masa Masa
        {
            get { return masa; }
        }

        public string NotMetni
        {
            get { return notMetni; }
        }

        public bool IptalEdildi
        {
            get { return iptalEdildi; }
        }

        // Rezervasyonun bittiği zaman 
        public DateTime Bitis
        {
            get { return tarihSaat.AddMinutes(SureDakika); }
        }

        public Rezervasyon(string adSoyad, string telefon, DateTime tarihSaat,
                           int kisiSayisi, Masa masa, string notMetni)
        {
            this.adSoyad = adSoyad;
            this.telefon = telefon;
            this.tarihSaat = tarihSaat;
            this.kisiSayisi = kisiSayisi;
            this.masa = masa;
            this.notMetni = notMetni;
            this.iptalEdildi = false;
        }


        public bool CakismaVarMi(Rezervasyon diger)
        {

            if (this.iptalEdildi || diger.iptalEdildi)
            {
                return false;
            }

            // Masalar farklı 
            if (this.masa.No != diger.masa.No)
            {
                return false;
            }

            // Aynı masada iki zaman kesişiyor mu?
            return this.tarihSaat < diger.Bitis && diger.TarihSaat < this.Bitis;
        }

        public void Iptal()
        {
            this.iptalEdildi = true;
        }

        public override string ToString()
        {
            return tarihSaat.ToString("HH:mm") + "  " + adSoyad + " · " + masa + " · " + kisiSayisi + " kişi";
        }
    }
}
    