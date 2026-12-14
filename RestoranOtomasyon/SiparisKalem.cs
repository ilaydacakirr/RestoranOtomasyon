using RestoranOtomasyon;

public class SiparisKalem
{
    // Kalem durumları (enum yerine sabit)
    public const string Bekliyor = "Bekliyor";          // adisyonda, mutfağa gönderilmedi
    public const string Yeni = "Yeni";
    public const string Hazirlaniyor = "Hazırlanıyor";
    public const string Hazir = "Hazır";
    public const string ServisEdildi = "Servis edildi";

    private MenuOgesi urun;
    private int adet;
    private string durum;
    private string notMetni;
    private DateTime gonderimZamani;

    public MenuOgesi Urun
    {
        get { return urun; }
    }

    public int Adet
    {
        get { return adet; }
    }

    public string Durum
    {
        get { return durum; }
    }

    public string Not
    {
        get { return notMetni; }
    }

    public DateTime GonderimZamani
    {
        get { return gonderimZamani; }
    }

    public SiparisKalem(MenuOgesi urun)
    {
        this.urun = urun;
        this.adet = 1;
        this.durum = Bekliyor;
        this.notMetni = "";
    }

    public decimal Tutar()
    {
        return urun.Fiyat * adet;
    }

    public void AdetArtir()
    {
        adet++;
    }

    public void AdetAzalt()
    {
        if (durum != Bekliyor)
        {
            throw new InvalidOperationException("Mutfağa gönderilen ürün adisyondan çıkarılamaz.");
        }

        adet--;
    }

    public void NotYaz(string metin)
    {
        if (durum != Bekliyor)
        {
            throw new InvalidOperationException("Mutfağa gönderilmiş ürünün notu değiştirilemez.");
        }

        notMetni = metin;
    }

    // Garson "Mutfağa Gönder" deyince çağrılır
    public void MutfagaGonder()
    {
        durum = Yeni;
        gonderimZamani = DateTime.Now;
    }

    // Mutfak ekranı için: Yeni, Hazırlanıyor, Hazır, Servis edildi
    public void DurumIlerlet()
    {
        if (durum == Yeni)
        {
            durum = Hazirlaniyor;
        }
        else if (durum == Hazirlaniyor)
        {
            durum = Hazir;
        }
        else if (durum == Hazir)
        {
            durum = ServisEdildi;
        }
    }

    // Adisyon listesinde görünen satır
    public override string ToString()
    {
        string metin = adet + "x " + urun.Ad + "  " + Tutar().ToString("N2") + " TL";

        if (notMetni != "")
        {
            metin = metin + "  (" + notMetni + ")";
        }

        if (durum != Bekliyor)
        {
            metin = metin + "  · " + durum;
        }

        return metin;
    }



         private int kisiNo;   // 0: henüz atanmadı

    public int KisiNo { get { return kisiNo; } }

    public void KisiAta(int no)
    {
        kisiNo = no;
    }


}
