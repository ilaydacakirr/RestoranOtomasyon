using System;
using System.Collections.Generic;
using System.Text;

namespace RestoranOtomasyon
{
    public static class Veri
    {
        public static List<Masa> Masalar = new List<Masa>();
        public static List<Rezervasyon> Rezervasyonlar = new List<Rezervasyon>();
        public static List<Alerjen> Alerjenler = new List<Alerjen>();
        public static List<Icerik> Icerikler = new List<Icerik>();
        public static List<MenuOgesi> MenuOgeleri = new List<MenuOgesi>();
        public static List<Siparis> Siparisler = new List<Siparis>();

        private static int sonSiparisNo = 1041;


        
        public static int YeniSiparisNo() 
        {
            sonSiparisNo++;
            return sonSiparisNo;
        }

        public static Siparis AcikSiparisBul(Masa masa)
        {
            foreach (Siparis s in Siparisler)
            {
                if (s.Masa == masa && s.Kapali == false)
                {
                    return s;
                }
            }

            return null;
        }

        public static void OrnekVeriYukle() 
        {
            if (Masalar.Count > 0)
            {
                return;
            }

            int[] kapasiteler = { 2, 4, 4, 6, 4, 2, 8, 2, 4 };

            for (int i = 0; i < kapasiteler.Length; i++)
            {
                Masalar.Add(new Masa(i + 1, kapasiteler[i]));
            }
        }

       
        }
    }
