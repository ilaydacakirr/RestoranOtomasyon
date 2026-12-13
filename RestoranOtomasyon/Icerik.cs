using System;
using System.Collections.Generic;
using System.Text;

namespace RestoranOtomasyon
{
    public class Icerik
    {
        private string ad;
        private List<Alerjen> alerjenler = new List<Alerjen>();

        public string Ad
        {
            get { return ad; }
        }

        public List<Alerjen> Alerjenler
        {
            get { return alerjenler; }
        }

        public Icerik(string ad)
        {
            this.ad = ad;
        }

        public void AlerjenEkle(Alerjen a)
        {
            if (alerjenler.Contains(a) == false)
            {
                alerjenler.Add(a);
            }
        }

   
        public bool AlerjenVarMi(Alerjen a)
        {
            return alerjenler.Contains(a);
        }

     
        public string AlerjenMetni()
        {
            if (alerjenler.Count == 0)
            {
                return "-";
            }

            string metin = "";

            foreach (Alerjen a in alerjenler)
            {
                if (metin != "")
                {
                    metin = metin + ", ";
                }
                metin = metin + a.Ad;
            }

            return metin;
        }
        public static string ListeAlerjenMetni(List<Icerik> liste)
        {
            List<Alerjen> bulunanlar = new List<Alerjen>();

            foreach (Icerik i in liste)
            {
                foreach (Alerjen a in i.Alerjenler)
                {
                    if (bulunanlar.Contains(a) == false)
                    {
                        bulunanlar.Add(a);
                    }
                }
            }

            if (bulunanlar.Count == 0)
            {
                return "-";
            }

            string metin = "";

            foreach (Alerjen a in bulunanlar)
            {
                if (metin != "")
                {
                    metin = metin + ", ";
                }
                metin = metin + a.Ad;
            }

            return metin;
        }
        // İçeriğin alerjenlerini sıfırlar (düzeltme yapılırken kullanılır)
        public void AlerjenleriTemizle()
        {
            alerjenler.Clear();
        }
        public override string ToString()
        {
            return ad;
        }
    }
}