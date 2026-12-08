using System;
using System.Collections.Generic;
using System.Text;

namespace RestoranOtomasyon
{
    public class Masa
    {
        // Masa durumları
        public const string Bos = "Boş";
        public const string Dolu = "Dolu";
        public const string Rezerve = "Rezerve";
        public const string HesapBekliyor = "Hesap bekliyor";

        // Alanlar
        private int no;
        private int kapasite;
        private string durum;

        // Özellikler
        public int No
        {
            get { return no; }
        }

        public int Kapasite
        {
            get { return kapasite; }
        }

        public string Durum
        {
            get { return durum; }
        }

        // Yapıcı metot
        public Masa(int no, int kapasite)
        {
            this.no = no;
            this.kapasite = kapasite;
            this.durum = Bos;
        }

        public void DurumDegistir(string yeniDurum)
        {
            this.durum = yeniDurum;
        }

        public override string ToString()
        {
            return "Masa " + no;
        }
    }
}