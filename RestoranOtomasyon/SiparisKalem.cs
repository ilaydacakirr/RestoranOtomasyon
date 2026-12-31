using RestoranOtomasyon;

public class SiparisKalem
{
    public const string Bekliyor = "Bekliyor";
    public const string Yeni = "Yeni";
    public const string Hazirlaniyor = "Hazırlanıyor";
    public const string Hazir = "Hazır";
    public const string ServisEdildi = "Servis edildi";

    private MenuOgesi urun;
    private int adet;
    private string durum;
    private string notMetni;
    private DateTime gonderimZamani;
    private int kisiNo;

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

    public int KisiNo
    {
        get { return kisiNo; }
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

    public void KisiAta(int no)
    {
        kisiNo = no;
    }

    public void MutfagaGonder()
    {
        durum = Yeni;
        gonderimZamani = DateTime.Now;
    }
    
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
}