using System;
using System.Collections.Generic;
using System.Text;

namespace RestoranOtomasyon
{
    public class Icecek : MenuOgesi
    {
        private bool soguk;

        public bool Soguk
        {
            get { return soguk; }
        }

        public Icecek(string ad, decimal fiyat, string kategori, bool soguk)
            : base(ad, fiyat, kategori)
        {
            this.soguk = soguk;
        }

        public override string Detay()
        {
            string sicaklik = "Sıcak";

            if (soguk)
            {
                sicaklik = "Soğuk";
            }

            return ad + "  ·  " + fiyat.ToString("0.00") + " TL  ·  " + sicaklik;
        }
    }
}