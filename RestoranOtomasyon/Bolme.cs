using System;
using System.Collections.Generic;
using System.Text;

namespace RestoranOtomasyon
{
    public interface IBolmeYontemi
    {
        void Bol(Siparis siparis, List<KisiHesap> kisiler);
    }

    public class EsitBol : IBolmeYontemi
    {
        public void Bol(Siparis siparis, List<KisiHesap> kisiler)
        {
            long toplam = Para.KurusaCevir(siparis.ToplamHesapla());
            long pay = toplam / kisiler.Count;
            long artan = toplam % kisiler.Count;

            for (int i = 0; i < kisiler.Count; i++)
            {
                kisiler[i].PayEkle(pay);

                // Artan kuruşlar ilk kişilere dağıtılır
                if (i < artan)
                {
                    kisiler[i].PayEkle(1);
                }
            }
        }
    }

    public class KalemBazliBol : IBolmeYontemi
    {
        public void Bol(Siparis siparis, List<KisiHesap> kisiler)
        {
            foreach (SiparisKalem k in siparis.Kalemler)
            {
                if (k.KisiNo < 1 || k.KisiNo > kisiler.Count)
                {
                    throw new InvalidOperationException("Her ürünü bir kişiye atamalısın.");
                }

                kisiler[k.KisiNo - 1].PayEkle(Para.KurusaCevir(k.Tutar()));
            }
        }
    }
}
