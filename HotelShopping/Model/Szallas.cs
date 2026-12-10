using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Threading.Tasks;

namespace HotelShopping.Model
{
	internal class Felszereltseg
	{
		public bool Konyha { get; set; }
		public bool Szekreny { get; set; }
		public bool SzefErtekmegorzo { get; set; }
		public bool Tv { get; set; }
		public bool FurdoWcKulon { get; set; }
		public bool Huto { get; set; }
		public int Wc { get; set; }
		public int Furdo { get; set; }
		public int Konnektor { get; set; }
	}

	internal abstract class Szallas
	{
		protected Szallas(string nev, string cim, int alapAr, double ertekeles, Felszereltseg[] felszereltseg)
		{
			Nev = nev;
			Cim = cim;
			AlapAr = alapAr;
			Ertekeles = ertekeles;
			Felszereltseg = felszereltseg;
		}
		protected Szallas()
		{

		}

		protected string Nev { get; set; }
		protected string Cim { get; set; }
		protected int AlapAr { get; set; }
		protected double Ertekeles { get; set; }
		protected Felszereltseg[] Felszereltseg { get; set; } = new Felszereltseg[0];


		public string GetNev()
		{
			return Nev;
		}

		public string GetCim()
		{
			return Cim;
		}

		public int GetAlapAr()
		{
			return AlapAr;
		}

		public double GetErtekeles()
		{
			return Ertekeles;
		}

		public Felszereltseg GetFelszereltseg()
		{
			if (Felszereltseg == null || Felszereltseg.Length == 0)
				return new Felszereltseg();

			return Felszereltseg[0];
		}

        public abstract int GetAr();
		public abstract bool Valid();
	}
}
