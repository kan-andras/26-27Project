using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HotelShopping.Model
{
    internal abstract class Maganszemely :Szallas
    {
		protected Maganszemely(string nev, string cim, int alapAr, double ertekeles, Felszereltseg[] felszereltseg, string adoszam, string telephely)
			: base(nev, cim, alapAr, ertekeles, felszereltseg)
		{
			Adoszam = adoszam;
			Telephely = telephely;
		}

		public string Adoszam {  get; set; }
        public string Telephely{ get; set; }
    }
}
