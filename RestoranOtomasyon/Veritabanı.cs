using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Text;

namespace RestoranOtomasyon
{
    public static class Veritabani
    {
        private static string baglantiMetni =
            @"Server=(local)\SQLEXPRESS;Database=RestoranDB;Integrated Security=True";

        public static void BaglantiTest()
        {
            using (SqlConnection baglanti = new SqlConnection(baglantiMetni))
            {
                baglanti.Open();
            }
        }

        public static void RezervasyonEkle(Rezervasyon r)
        {
            using (SqlConnection baglanti = new SqlConnection(baglantiMetni))
            {
                baglanti.Open();

                string sql = "INSERT INTO Rezervasyonlar (AdSoyad, Telefon, TarihSaat, KisiSayisi, MasaNo, NotMetni) " +
                             "OUTPUT INSERTED.Id VALUES (@ad, @tel, @tarih, @kisi, @masa, @not)";

                SqlCommand komut = new SqlCommand(sql, baglanti);
                komut.Parameters.AddWithValue("@ad", r.AdSoyad);
                komut.Parameters.AddWithValue("@tel", r.Telefon);
                komut.Parameters.AddWithValue("@tarih", r.TarihSaat);
                komut.Parameters.AddWithValue("@kisi", r.KisiSayisi);
                komut.Parameters.AddWithValue("@masa", r.Masa.No);
                komut.Parameters.AddWithValue("@not", r.NotMetni);

                r.Id = (int)komut.ExecuteScalar();
            }
        }

        public static void RezervasyonIptal(Rezervasyon r)
        {
            using (SqlConnection baglanti = new SqlConnection(baglantiMetni))
            {
                baglanti.Open();

                SqlCommand komut = new SqlCommand(
                    "UPDATE Rezervasyonlar SET IptalEdildi = 1 WHERE Id = @id", baglanti);
                komut.Parameters.AddWithValue("@id", r.Id);
                komut.ExecuteNonQuery();
            }
        }

        public static void RezervasyonlariYukle()
        {
            if (Veri.Rezervasyonlar.Count > 0)
            {
                return;
            }

            using (SqlConnection baglanti = new SqlConnection(baglantiMetni))
            {
                baglanti.Open();

                SqlCommand komut = new SqlCommand(
                    "SELECT * FROM Rezervasyonlar WHERE IptalEdildi = 0", baglanti);

                using (SqlDataReader okuyucu = komut.ExecuteReader())
                {
                    while (okuyucu.Read())
                    {
                        int masaNo = (int)okuyucu["MasaNo"];

                        foreach (Masa m in Veri.Masalar)
                        {
                            if (m.No == masaNo)
                            {
                                Rezervasyon r = new Rezervasyon(
                                    okuyucu["AdSoyad"].ToString(),
                                    okuyucu["Telefon"].ToString(),
                                    (DateTime)okuyucu["TarihSaat"],
                                    (int)okuyucu["KisiSayisi"],
                                    m,
                                    okuyucu["NotMetni"].ToString());

                                r.Id = (int)okuyucu["Id"];
                                Veri.Rezervasyonlar.Add(r);
                            }
                        }
                    }
                }
            }
        }

        public static void MenuKaydet()
        {
            using (SqlConnection baglanti = new SqlConnection(baglantiMetni))
            {
                baglanti.Open();

                SqlTransaction islem = baglanti.BeginTransaction();

                new SqlCommand("DELETE FROM Icerikler; DELETE FROM Urunler", baglanti, islem).ExecuteNonQuery();

                foreach (Icerik i in Veri.Icerikler)
                {
                    string alerjenler = "";

                    foreach (Alerjen a in i.Alerjenler)
                    {
                        alerjenler += a.Ad + ";";
                    }

                    SqlCommand komut = new SqlCommand("INSERT INTO Icerikler VALUES (@ad, @alerjen)", baglanti, islem);
                    komut.Parameters.AddWithValue("@ad", i.Ad);
                    komut.Parameters.AddWithValue("@alerjen", alerjenler);
                    komut.ExecuteNonQuery();
                }

                foreach (MenuOgesi m in Veri.MenuOgeleri)
                {
                    string istasyon = "";
                    int dakika = 0;
                    bool soguk = false;

                    if (m is Yemek)
                    {
                        istasyon = ((Yemek)m).Istasyon;
                        dakika = ((Yemek)m).HazirlamaDk;
                    }

                    if (m is Icecek)
                    {
                        soguk = ((Icecek)m).Soguk;
                    }

                    string icerikler = "";

                    foreach (Icerik i in m.Icerikler)
                    {
                        icerikler += i.Ad + ";";
                    }

                    SqlCommand komut = new SqlCommand(
                        "INSERT INTO Urunler VALUES (@ad, @fiyat, @kategori, @istasyon, @dk, @soguk, @icerik)",
                        baglanti, islem);
                    komut.Parameters.AddWithValue("@ad", m.Ad);
                    komut.Parameters.AddWithValue("@fiyat", m.Fiyat);
                    komut.Parameters.AddWithValue("@kategori", m.Kategori);
                    komut.Parameters.AddWithValue("@istasyon", istasyon);
                    komut.Parameters.AddWithValue("@dk", dakika);
                    komut.Parameters.AddWithValue("@soguk", soguk);
                    komut.Parameters.AddWithValue("@icerik", icerikler);
                    komut.ExecuteNonQuery();
                }

                islem.Commit();
            }
        }

        public static void MenuYukle()
        {
            using (SqlConnection baglanti = new SqlConnection(baglantiMetni))
            {
                baglanti.Open();

                SqlCommand say = new SqlCommand("SELECT COUNT(*) FROM Urunler", baglanti);

                if ((int)say.ExecuteScalar() == 0)
                {
                    return;
                }

                Veri.Icerikler.Clear();
                Veri.MenuOgeleri.Clear();

                using (SqlDataReader oku = new SqlCommand("SELECT * FROM Icerikler", baglanti).ExecuteReader())
                {
                    while (oku.Read())
                    {
                        Icerik icerik = new Icerik(oku["Ad"].ToString());
                        string[] adlar = oku["Alerjenler"].ToString().Split(';');

                        foreach (string ad in adlar)
                        {
                            foreach (Alerjen a in Veri.Alerjenler)
                            {
                                if (a.Ad == ad)
                                {
                                    icerik.AlerjenEkle(a);
                                }
                            }
                        }

                        Veri.Icerikler.Add(icerik);
                    }
                }

                using (SqlDataReader oku = new SqlCommand("SELECT * FROM Urunler", baglanti).ExecuteReader())
                {
                    while (oku.Read())
                    {
                        string ad = oku["Ad"].ToString();
                        decimal fiyat = (decimal)oku["Fiyat"];
                        string kategori = oku["Kategori"].ToString();
                        MenuOgesi urun;

                        if (kategori == "İçecek")
                        {
                            urun = new Icecek(ad, fiyat, kategori, (bool)oku["Soguk"]);
                        }
                        else
                        {
                            urun = new Yemek(ad, fiyat, kategori, (int)oku["HazirlamaDk"], oku["Istasyon"].ToString());
                        }

                        string[] adlar = oku["Icerikler"].ToString().Split(';');

                        foreach (string icerikAdi in adlar)
                        {
                            foreach (Icerik i in Veri.Icerikler)
                            {
                                if (i.Ad == icerikAdi)
                                {
                                    urun.IcerikEkle(i);
                                }
                            }
                        }

                        Veri.MenuOgeleri.Add(urun);
                    }
                }
            }
        }

        public static void OdemeKaydet(int adisyonNo, int masaNo, decimal tutar, string tip)
        {
            using (SqlConnection baglanti = new SqlConnection(baglantiMetni))
            {
                baglanti.Open();

                SqlCommand komut = new SqlCommand(
                    "INSERT INTO Odemeler (AdisyonNo, MasaNo, Tutar, OdemeTipi) " +
                    "VALUES (@adisyon, @masa, @tutar, @tip)", baglanti);
                komut.Parameters.AddWithValue("@adisyon", adisyonNo);
                komut.Parameters.AddWithValue("@masa", masaNo);
                komut.Parameters.AddWithValue("@tutar", tutar);
                komut.Parameters.AddWithValue("@tip", tip);
                komut.ExecuteNonQuery();
            }
        }
    }
}