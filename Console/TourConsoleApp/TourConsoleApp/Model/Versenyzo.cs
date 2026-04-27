using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TourConsoleApp.Model
{
    internal class Versenyzo
    {
        public Versenyzo(int szakasz, TimeSpan ido, string nev, string nemzetiseg, string csapatNev)
        {
            Szakasz = szakasz;
            Ido = ido;
            Nev = nev;
            Nemzetiseg = nemzetiseg;
            CsapatNev = csapatNev;
        }

        public int Szakasz { get; set; }
        public TimeSpan Ido { get; set; }
        public string Nev { get; set; }
        public string Nemzetiseg { get; set; }
        public string CsapatNev { get; set; }


        public double Masodperc()
        { 
            return Ido.TotalSeconds;
        }

        public bool Kintuntetes()
        { 
            if(Nemzetiseg == "USA" && Masodperc() < 10800)
            {
                return true;
            }
            return false;
        }
    }
}
