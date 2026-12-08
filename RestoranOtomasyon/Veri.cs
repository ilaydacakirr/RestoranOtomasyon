using System;
using System.Collections.Generic;
using System.Text;

namespace RestoranOtomasyon
{
    public static class Veri
    {
        // Tüm formların ortak kullandığı listeler
        public static List<Masa> Masalar = new List<Masa>();
        public static List<Rezervasyon> Rezervasyonlar = new List<Rezervasyon>();

        // Program açılırken örnek masaları oluşturur
        public static void OrnekVeriYukle()
        {
            int[] kapasiteler = { 2, 4, 4, 6, 4, 2, 8, 2, 4 };

            for (int i = 0; i < kapasiteler.Length; i++)
            {
                Masalar.Add(new Masa(i + 1, kapasiteler[i]));
            }

           
        }
    }
}