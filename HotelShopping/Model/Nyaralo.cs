using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HotelShopping.Model
{
	internal class Nyaralo : Maganszemely
	{
		private bool tengerpart;
		private int tengerpartMessze;

		public Nyaralo(string nev, string cim, int alapAr, double ertekeles, Felszereltseg[] felszereltseg,
						string adoszam, string telephely,
						bool tengerpart, int tengerpartMessze)
			: base(nev, cim, alapAr, ertekeles, felszereltseg, adoszam, telephely)
		{
			Tengerpart = tengerpart;   // előbb ezt kell beállítani
			if (tengerpart)
				TengerpartMessze = tengerpartMessze;
		}

		public bool Tengerpart
		{
			get { return tengerpart; }
			set
			{
				tengerpart = value;
				if (!value)
					tengerpartMessze = 0;   // ha nincs tengerpart, nincs távolság
			}
		}

		public int TengerpartMessze
		{
			get { return tengerpartMessze; }
			set
			{
				if (!Tengerpart)
					throw new InvalidOperationException("A TengerpartMessze csak akkor állítható, ha a Tengerpart igaz.");
				tengerpartMessze = value;
			}
		}
	}
}
