using System;
using System.Collections.Generic;
using System.Text;

namespace RestoranOtomasyon
{
    public static class Veri
    {
        // Panel 1
        public static List<Masa> Masalar = new List<Masa>();
        public static List<Rezervasyon> Rezervasyonlar = new List<Rezervasyon>();

        // Panel 2
        public static List<Alerjen> Alerjenler = new List<Alerjen>();
        public static List<Icerik> Icerikler = new List<Icerik>();
        public static List<MenuOgesi> MenuOgeleri = new List<MenuOgesi>();
        
        // Panel 3
        public static List<Siparis> Siparisler = new List<Siparis>();
        private static int sonSiparisNo = 1041;

        public static int YeniSiparisNo()
        {
            sonSiparisNo++;
            return sonSiparisNo;
        }

        // Masanın kapanmamış adisyonunu bulur, yoksa null döner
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
        // Program açılırken masaları oluşturur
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

        // Yeni içerik oluşturup içerik listesine ekler
        private static Icerik YeniIcerik(string ad)
        {
            Icerik icerik = new Icerik(ad);
            Icerikler.Add(icerik);
            return icerik;
        }

        // Alerjenleri, içerikleri ve örnek menüyü oluşturur
        public static void MenuVerisiYukle()
        {
            if (Alerjenler.Count > 0)
            {
                return;
            }

            string[] alerjenAdlari = { "Gluten", "Süt", "Yumurta", "Fıstık", "Fındık", "Soya", "Balık",
                                       "Kabuklu", "Susam", "Kereviz", "Hardal", "Sülfit", "Acıbakla", "Yumuşakça" };

            foreach (string ad in alerjenAdlari)
            {
                Alerjenler.Add(new Alerjen(ad));
            }

            Alerjen gluten = Alerjenler[0];
            Alerjen sut = Alerjenler[1];
            Alerjen yumurta = Alerjenler[2];
            Alerjen findik = Alerjenler[4];
            Alerjen soya = Alerjenler[5];
            Alerjen balik = Alerjenler[6];
            Alerjen hardal = Alerjenler[10];

            // ===== İçerikler =====
            Icerik un = YeniIcerik("Un");
            un.AlerjenEkle(gluten);

            Icerik makarna = YeniIcerik("Makarna");
            makarna.AlerjenEkle(gluten);

            Icerik yufka = YeniIcerik("Yufka");
            yufka.AlerjenEkle(gluten);

            Icerik kruton = YeniIcerik("Kruton");
            kruton.AlerjenEkle(gluten);

            Icerik kediDili = YeniIcerik("Kedi dili bisküvi");
            kediDili.AlerjenEkle(gluten);
            kediDili.AlerjenEkle(yumurta);

            Icerik mozzarella = YeniIcerik("Mozzarella");
            mozzarella.AlerjenEkle(sut);

            Icerik parmesan = YeniIcerik("Parmesan");
            parmesan.AlerjenEkle(sut);

            Icerik mascarpone = YeniIcerik("Mascarpone");
            mascarpone.AlerjenEkle(sut);

            Icerik tereyagi = YeniIcerik("Tereyağı");
            tereyagi.AlerjenEkle(sut);

            Icerik yogurt = YeniIcerik("Yoğurt");
            yogurt.AlerjenEkle(sut);

            Icerik sutIcerik = YeniIcerik("Süt");
            sutIcerik.AlerjenEkle(sut);

            Icerik yumurtaIcerik = YeniIcerik("Yumurta");
            yumurtaIcerik.AlerjenEkle(yumurta);

            Icerik sezarSos = YeniIcerik("Sezar sos");
            sezarSos.AlerjenEkle(yumurta);
            sezarSos.AlerjenEkle(balik);

            Icerik salataSosu = YeniIcerik("Salata sosu");
            salataSosu.AlerjenEkle(hardal);

            Icerik cikolata = YeniIcerik("Çikolata");
            cikolata.AlerjenEkle(sut);
            cikolata.AlerjenEkle(soya);

            Icerik ceviz = YeniIcerik("Ceviz");
            ceviz.AlerjenEkle(findik);

            // Alerjeni olmayan içerikler
            Icerik domatesSosu = YeniIcerik("Domates sosu");
            Icerik domates = YeniIcerik("Domates");
            Icerik feslegen = YeniIcerik("Fesleğen");
            Icerik danaKiyma = YeniIcerik("Dana kıyma");
            Icerik tavuk = YeniIcerik("Tavuk");
            Icerik pirinc = YeniIcerik("Pirinç");
            Icerik mevsimSebze = YeniIcerik("Mevsim sebze");
            Icerik mercimek = YeniIcerik("Mercimek");
            Icerik marul = YeniIcerik("Marul");
            Icerik limon = YeniIcerik("Limon");
            Icerik cay = YeniIcerik("Çay yaprağı");
            Icerik kahve = YeniIcerik("Kahve");

            // ===== Çorbalar =====
            Yemek mercimekCorba = new Yemek("Mercimek Çorbası", 90, "Çorbalar", 8, "Ocak");
            mercimekCorba.IcerikEkle(mercimek);
            mercimekCorba.IcerikEkle(tereyagi);

            Yemek domatesCorba = new Yemek("Domates Çorbası", 85, "Çorbalar", 8, "Ocak");
            domatesCorba.IcerikEkle(domates);
            domatesCorba.IcerikEkle(un);
            domatesCorba.IcerikEkle(tereyagi);

            // ===== Ana Yemek =====
            Yemek pizza = new Yemek("Margherita Pizza", 280, "Ana Yemek", 12, "Fırın");
            pizza.IcerikEkle(un);
            pizza.IcerikEkle(mozzarella);
            pizza.IcerikEkle(domatesSosu);
            pizza.IcerikEkle(feslegen);

            Yemek penne = new Yemek("Penne Arrabbiata", 240, "Ana Yemek", 10, "Ocak");
            penne.IcerikEkle(makarna);
            penne.IcerikEkle(domatesSosu);

            Yemek kofte = new Yemek("Izgara Köfte", 320, "Ana Yemek", 15, "Izgara");
            kofte.IcerikEkle(danaKiyma);

            Yemek tavukSote = new Yemek("Tavuk Sote", 260, "Ana Yemek", 14, "Ocak");
            tavukSote.IcerikEkle(tavuk);
            tavukSote.IcerikEkle(domates);

            Yemek manti = new Yemek("Mantı", 230, "Ana Yemek", 12, "Ocak");
            manti.IcerikEkle(un);
            manti.IcerikEkle(yumurtaIcerik);
            manti.IcerikEkle(danaKiyma);
            manti.IcerikEkle(yogurt);

            Yemek risotto = new Yemek("Sebzeli Risotto", 250, "Ana Yemek", 15, "Ocak");
            risotto.IcerikEkle(pirinc);
            risotto.IcerikEkle(mevsimSebze);
            risotto.IcerikEkle(tereyagi);

            // ===== Salata =====
            Yemek mevsimSalata = new Yemek("Mevsim Salata", 150, "Salata", 5, "Soğuk");
            mevsimSalata.IcerikEkle(marul);
            mevsimSalata.IcerikEkle(domates);
            mevsimSalata.IcerikEkle(salataSosu);

            Yemek sezar = new Yemek("Sezar Salata", 190, "Salata", 7, "Soğuk");
            sezar.IcerikEkle(marul);
            sezar.IcerikEkle(tavuk);
            sezar.IcerikEkle(kruton);
            sezar.IcerikEkle(parmesan);
            sezar.IcerikEkle(sezarSos);

            // ===== İçecek =====
            Icecek kola = new Icecek("Kola", 60, "İçecek", true);

            Icecek ayran = new Icecek("Ayran", 40, "İçecek", true);
            ayran.IcerikEkle(yogurt);

            Icecek limonata = new Icecek("Limonata", 55, "İçecek", true);
            limonata.IcerikEkle(limon);

            Icecek cayIcecek = new Icecek("Çay", 25, "İçecek", false);
            cayIcecek.IcerikEkle(cay);

            Icecek turkKahvesi = new Icecek("Türk Kahvesi", 60, "İçecek", false);
            turkKahvesi.IcerikEkle(kahve);

            // ===== Tatlı =====
            Yemek tiramisu = new Yemek("Tiramisu", 120, "Tatlı", 5, "Soğuk");
            tiramisu.IcerikEkle(mascarpone);
            tiramisu.IcerikEkle(kediDili);
            tiramisu.IcerikEkle(yumurtaIcerik);
            tiramisu.IcerikEkle(kahve);

            Yemek sutlac = new Yemek("Fırın Sütlaç", 95, "Tatlı", 5, "Fırın");
            sutlac.IcerikEkle(sutIcerik);
            sutlac.IcerikEkle(pirinc);

            Yemek baklava = new Yemek("Cevizli Baklava", 150, "Tatlı", 5, "Fırın");
            baklava.IcerikEkle(yufka);
            baklava.IcerikEkle(ceviz);
            baklava.IcerikEkle(tereyagi);

            Yemek sufle = new Yemek("Çikolatalı Sufle", 130, "Tatlı", 12, "Fırın");
            sufle.IcerikEkle(un);
            sufle.IcerikEkle(yumurtaIcerik);
            sufle.IcerikEkle(cikolata);
            sufle.IcerikEkle(tereyagi);

            // ===== Menüye ekle =====
            MenuOgeleri.Add(mercimekCorba);
            MenuOgeleri.Add(domatesCorba);
            MenuOgeleri.Add(pizza);
            MenuOgeleri.Add(penne);
            MenuOgeleri.Add(kofte);
            MenuOgeleri.Add(tavukSote);
            MenuOgeleri.Add(manti);
            MenuOgeleri.Add(risotto);
            MenuOgeleri.Add(mevsimSalata);
            MenuOgeleri.Add(sezar);
            MenuOgeleri.Add(kola);
            MenuOgeleri.Add(ayran);
            MenuOgeleri.Add(limonata);
            MenuOgeleri.Add(cayIcecek);
            MenuOgeleri.Add(turkKahvesi);
            MenuOgeleri.Add(tiramisu);
            MenuOgeleri.Add(sutlac);
            MenuOgeleri.Add(baklava);
            MenuOgeleri.Add(sufle);
        }

        // Masanın ödenmemiş siparişini bulur, yoksa null döner
       
    }
}