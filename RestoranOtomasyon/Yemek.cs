using System;
using System.Collections.Generic;
using System.Text;

namespace RestoranOtomasyon
{
     public class Yemek : MenuOgesi
    {
        private int hazirlamaDk;
        private string istasyon;

        public int HazirlamaDk
        {
            get { return hazirlamaDk; }
        }

        public string Istasyon
        {
            get { return istasyon; }
        }

        public Yemek(string ad, decimal fiyat, string kategori, int hazirlamaDk, string istasyon)
            : base(ad, fiyat, kategori)
        {
            this.hazirlamaDk = hazirlamaDk;
            this.istasyon = istasyon;
        }

        public override string Detay()
        {
            return ad + "  ·  " + fiyat.ToString("0.00") + " TL  ·  " + hazirlamaDk + " dk  ·  " + istasyon;
        }
    }
}