using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HotelShopping.Model
{
    internal class Apartman : Maganszemely
    {
		public Apartman(string nev, string cim, int alapAr, double ertekeles, Felszereltseg[] felszereltseg, string adoszam, string telephely,
			int szoba, bool publicIngatlanban)
			: base(nev, cim, alapAr, ertekeles, felszereltseg, adoszam, telephely)
		{
			Szoba = szoba;
			SzobaIngatlanban = publicIngatlanban;
		}

		public int Szoba{ get; set; }
        public bool SzobaIngatlanban {  get; set; }
    }
}
