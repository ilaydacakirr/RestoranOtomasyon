using System;
using System.Collections.Generic;
using System.Text;

namespace RestoranOtomasyon
{
    // Para hesabı kuruş (tam sayı) olarak yapılır
    public static class Para
    {
        public static long KurusaCevir(decimal tutar)
        {
            return (long)(tutar * 100);
        }

        public static string Yaz(long kurus)
        {
            return (kurus / 100m).ToString("N2") + " TL";
        }
    }

    public class KisiHesap
    {
        private string ad;
        private long pay;
        private Odeme odeme;

        public string Ad { get { return ad; } }
        public long Pay { get { return pay; } }

        public KisiHesap(string ad)
        {
            this.ad = ad;
        }

        public void PayEkle(long kurus)
        {
            pay = pay + kurus;
        }

        public bool OdendiMi()
        {
            return odeme != null;
        }

        public void Ode(Odeme yeniOdeme)
        {
            odeme = yeniOdeme;
        }

        public override string ToString()
        {
            string durum = "bekliyor";

            if (OdendiMi())
            {
                durum = odeme.Tip() + " ödendi";
            }

            return ad + "  ·  " + Para.Yaz(pay) + "  ·  " + durum;
        }
    }
}