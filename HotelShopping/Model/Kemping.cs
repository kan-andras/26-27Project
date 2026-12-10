using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HotelShopping.Model
{
	internal class Kemping : Ceg
	{
		public Kemping(string nev, string cim, int alapAr, double ertekeles, Felszereltseg[] felszereltseg,
			string cegTipus, string cegJegyzekSzam, string szekhely, string mukodesiForma,
			int ferohely)
			: base(nev, cim, alapAr, ertekeles, felszereltseg, cegTipus, cegJegyzekSzam, szekhely, mukodesiForma)
		{
			Ferohely = ferohely;
		}

		public int Ferohely { get; set; }
	}
}
