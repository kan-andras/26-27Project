using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HotelShopping.Model
{
	internal class Ceg : Szallas
	{
		public string CegTipus { get; set; }
        public string CegJegyzekSzam { get; set; }
		public string Szekhely { get; set; }
		public string MukodesiForma { get; set; }

		public override bool Valid()
			{
				if (string.IsNullOrEmpty(CegTipus) || string.IsNullOrEmpty(CegJegyzekSzam) || string.IsNullOrEmpty(MukodesiForma))
					return false;

				return true;
			}

			public override int GetAr()
			{
				return 0;
			}

		public Ceg(string nev, string cim, int alapAr, double ertekeles, Felszereltseg[] felszereltseg,
				   string cegTipus, string cegJegyzekSzam, string szekhely, string mukodesiForma)
			: base(nev, cim, alapAr, ertekeles, felszereltseg)
		{
			CegTipus = cegTipus;
			CegJegyzekSzam = cegJegyzekSzam;
			Szekhely = szekhely;
			MukodesiForma = mukodesiForma;
		}
	}
}
