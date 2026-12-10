using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HotelShopping.Model
{
	internal class Panzio : Ceg
	{
		public Panzio(string nev, string cim, int alapAr, double ertekeles, Felszereltseg[] felszereltseg, string cegTipus,
            string cegJegyzekSzam, string szekhely, string mukodesiForma,
			bool konyha)
			: base(nev, cim, alapAr, ertekeles, felszereltseg, cegTipus, cegJegyzekSzam, szekhely, mukodesiForma)
		{
			Konyha = konyha;
		}

		public bool Konyha { get; set; }
	}
}
