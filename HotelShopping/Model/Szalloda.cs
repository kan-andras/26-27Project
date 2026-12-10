using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HotelShopping.Model
{
	internal class Szalloda : Ceg
	{
		public Szalloda(string nev, string cim, int alapAr, double ertekeles, Felszereltseg[] felszereltseg,
			string cegTipus, string cegJegyzekSzam, string szekhely, string mukodesiForma,
			bool bar)
			: base(nev, cim, alapAr, ertekeles, felszereltseg, cegTipus, cegJegyzekSzam, szekhely, mukodesiForma)
		{
			Bar = bar;
		}

		public bool Bar { get; set; }
	}
}
