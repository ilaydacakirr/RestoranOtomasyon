using System;
using System.Collections.Generic;
using System.Text;

namespace RestoranOtomasyon
{
    public class Alerjen
    {
        private string ad;

        public string Ad
        {
            get { return ad; }
        }

        public Alerjen(string ad)
        {
            this.ad = ad;
        }

        public override string ToString()
        {
            return ad;
        }
    }
}