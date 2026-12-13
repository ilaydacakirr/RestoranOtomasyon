using System;
using System.Collections.Generic;
using System.Text;

namespace RestoranOtomasyon
{
    public enum SiparisDurumu
    {
        Taslak,
        Kaydedildi,
        Gonderildi,
        Odendi
    }

    public enum KalemDurumu
    {
        Taslak,        // adisyonda, henüz mutfağa gitmedi
        Yeni,          // mutfağa gönderildi
        Hazirlaniyor,
        Hazir,
        ServisEdildi,
        Iptal
    }
}
