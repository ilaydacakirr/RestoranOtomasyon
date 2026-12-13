using System;
using System.Collections.Generic;
using System.Text;

namespace RestoranOtomasyon
{
    public abstract class MenuOgesi
    {
       
        protected string ad;
        protected decimal fiyat;
        protected string kategori;

        
        private List<Icerik> icerikler = new List<Icerik>();

        public string Ad
        {
            get { return ad; }
        }

        public decimal Fiyat
        {
            get { return fiyat; }
        }

        public string Kategori
        {
            get { return kategori; }
        }

        public List<Icerik> Icerikler
        {
            get { return icerikler; }
        }

        public MenuOgesi(string ad, decimal fiyat, string kategori)
        {
            this.ad = ad;
            this.fiyat = fiyat;
            this.kategori = kategori;
        }

        public void IcerikEkle(Icerik i)
        {
            if (icerikler.Contains(i) == false)
            {
                icerikler.Add(i);
            }
        }

        public void IcerikSil(Icerik i)
        {
            icerikler.Remove(i);
        }

        public List<Alerjen> AlerjenleriGetir()
        {
            List<Alerjen> sonuc = new List<Alerjen>();

            foreach (Icerik i in icerikler)
            {
                foreach (Alerjen a in i.Alerjenler)
                {
                    if (sonuc.Contains(a) == false)
                    {
                        sonuc.Add(a);
                    }
                }
            }

            return sonuc;
        }

        public string AlerjenMetni()
        {
            return Icerik.ListeAlerjenMetni(icerikler);

        }
        // Ürün bu alerjeni içeriyor mu?
        public bool AlerjenVarMi(string alerjenAdi)
        {
            foreach (Alerjen a in AlerjenleriGetir())
            {
                if (a.Ad == alerjenAdi)
                {
                    return true;
                }
            }

            return false;
        }

        public abstract string Detay();

        public override string ToString()
        {
            return Detay();
        }
    }
}