using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HotelShopping.Model
{
	internal class Nyaralohajo : Ceg
	{
		public Nyaralohajo(string nev, string cim, int alapAr, double ertekeles, Felszereltseg[] felszereltseg, string cegTipus,
            string cegJegyzekSzam, string szekhely, string mukodesiForma,
			int utvonal)
			: base(nev, cim, alapAr, ertekeles, felszereltseg, cegTipus, cegJegyzekSzam, szekhely, mukodesiForma)
		{
			Utvonal = utvonal;
		}

		public int Utvonal { get; set; }
	}
}
