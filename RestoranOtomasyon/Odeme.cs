using System;
using System.Collections.Generic;
using System.Text;

namespace RestoranOtomasyon
{
    public abstract class Odeme
    {
        private long kurus;

        public long Kurus { get { return kurus; } }

        public Odeme(long kurus)
        {
            this.kurus = kurus;
        }

        public abstract string Tip();
    }

    public class NakitOdeme : Odeme
    {
        public NakitOdeme(long kurus) : base(kurus) { }

        public override string Tip()
        {
            return "Nakit";
        }
    }

    public class KartOdeme : Odeme
    {
        public KartOdeme(long kurus) : base(kurus) { }

        public override string Tip()
        {
            return "Kart";
        }
    }
}