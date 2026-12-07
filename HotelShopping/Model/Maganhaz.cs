using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HotelShopping.Model
{
	internal class Maganhaz : Maganszemely
	{
		private bool lakhatasHosszuIdore;
		private int mennyiIdoMin;

		public Maganhaz(string nev, string cim, int alapAr, double ertekeles, Felszereltseg[] felszereltseg,
						string adoszam, string telephely, 
						bool lakhatasHosszuIdore, int mennyiIdoMin)
			: base(nev, cim, alapAr, ertekeles, felszereltseg, adoszam, telephely )
		{
			LakhatasHosszuIdore = lakhatasHosszuIdore;  
			if (lakhatasHosszuIdore)
				MennyiIdoMin = mennyiIdoMin;
		}

		public bool LakhatasHosszuIdore
		{
			get { return lakhatasHosszuIdore; }
			set
			{
				lakhatasHosszuIdore = value;
				if (!value)
					mennyiIdoMin = 0;   // ha nem hosszú távú, nincs minimum idő
			}
		}

		public int MennyiIdoMin
		{
			get { return mennyiIdoMin; }
			set
			{
				if (!LakhatasHosszuIdore)
					throw new InvalidOperationException("A mennyiIdoMin csak akkor állítható, ha a lakhatasHosszuIdore igaz.");
				mennyiIdoMin = value;
			}
		}
	}
}
