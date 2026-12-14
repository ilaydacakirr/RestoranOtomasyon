using RestoranOtomasyon;
using System;
using System.Collections.Generic;
using System.Text;

namespace RestoranOtomasyon
{
    public class Siparis
    {
        private int id;
        private Masa masa;
        private string garson;
        private int kisiSayisi;
        private string alerjenFiltresi;
        private bool kapali;
        private List<SiparisKalem> kalemler = new List<SiparisKalem>();
        private List<KisiHesap> hesaplar = new List<KisiHesap>();

        public List<KisiHesap> Hesaplar { get { return hesaplar; } }
        public int Id
        {
            get { return id; }
        }

        public Masa Masa
        {
            get { return masa; }
        }

        public string Garson
        {
            get { return garson; }
        }

        public int KisiSayisi
        {
            get { return kisiSayisi; }
        }

        public string AlerjenFiltresi
        {
            get { return alerjenFiltresi; }
        }

        public bool Kapali
        {
            get { return kapali; }
        }

        public List<SiparisKalem> Kalemler
        {
            get { return kalemler; }
        }

        public Siparis(Masa masa, string garson, int kisiSayisi)
        {
            this.id = 0;
            this.masa = masa;
            this.garson = garson;
            this.kisiSayisi = kisiSayisi;
            this.alerjenFiltresi = "";
            this.kapali = false;
        }

        public void BilgiGuncelle(string garson, int kisiSayisi, string alerjenFiltresi)
        {
            this.garson = garson;
            this.kisiSayisi = kisiSayisi;
            this.alerjenFiltresi = alerjenFiltresi;
        }

        // Aynı ürün mutfağa gönderilmemişse adedini artırır, yoksa yeni satır açar
        public void KalemEkle(MenuOgesi urun)
        {
            foreach (SiparisKalem k in kalemler)
            {
                if (k.Urun == urun && k.Durum == SiparisKalem.Bekliyor)
                {
                    k.AdetArtir();
                    return;
                }
            }

            kalemler.Add(new SiparisKalem(urun));
        }

        public void KalemAzalt(SiparisKalem kalem)
        {
            kalem.AdetAzalt();

            if (kalem.Adet == 0)
            {
                kalemler.Remove(kalem);
            }
        }

        public decimal ToplamHesapla()
        {
            decimal toplam = 0;

            foreach (SiparisKalem k in kalemler)
            {
                toplam = toplam + k.Tutar();
            }

            return toplam;
        }

        // Verilen alerjeni içeren kaç kalem var?
        public int AlerjenliKalemSayisi(string alerjenAdi)
        {
            int sayi = 0;

            foreach (SiparisKalem k in kalemler)
            {
                if (k.Urun.AlerjenVarMi(alerjenAdi))
                {
                    sayi++;
                }
            }

            return sayi;
        }

        public void Kaydet()
        {
            if (kalemler.Count == 0)
            {
                throw new InvalidOperationException("Adisyonda ürün yok.");
            }

            NumaraVeMasaAyarla();
        }

        public void MutfagaGonder()
        {
            int gonderilen = 0;

            foreach (SiparisKalem k in kalemler)
            {
                if (k.Durum == SiparisKalem.Bekliyor)
                {
                    k.MutfagaGonder();
                    gonderilen++;
                }
            }

            if (gonderilen == 0)
            {
                throw new InvalidOperationException("Mutfağa gönderilecek yeni ürün yok.");
            }

            NumaraVeMasaAyarla();
        }

        // Adisyon numarası verir, masayı Dolu yapar
        private void NumaraVeMasaAyarla()
        {
            if (id == 0)
            {
                id = Veri.YeniSiparisNo();
            }

            masa.DurumDegistir(Masa.Dolu);
        }

        // Hesap ödenince (Panel 5) çağrılacak
        public void Kapat()
        {
            kapali = true;
        }
    }
}
