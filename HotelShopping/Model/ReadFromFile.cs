using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.IO;
using System.Globalization;

namespace HotelShopping.Model
{
    internal class ReadFromFile
    {
        public static List<Szallas> Beolvas(string fajlnev)
        {
            var szallasok = new List<Szallas>();

            try
            {
                using (var sr = new StreamReader(fajlnev))
                {
                    sr.ReadLine(); // fejléc átugrása

                    string line;
                    while ((line = sr.ReadLine()) != null)
                    {
                        if (string.IsNullOrWhiteSpace(line))
                            continue;

                        var cols = line.Split(';');
                        if (cols.Length < 12)
                            continue; // hibás, rövid sor

                        string nev = cols[0].Trim();
                        string cim = cols[1].Trim();
                        int szobakszama = ParseIntSafe(cols[2]);
                        int alapar = ParseIntSafe(cols[3]);
                        string szallasado = cols[4].Trim();
                        string cegjegyzek = cols[5].Trim();
                        string szekhely = cols[6].Trim();
                        string mukodesiforma = cols[7].Trim();
                        string adoszam = cols[8].Trim();
                        string telephely = cols[9].Trim();
                        double ertekeles = ParseDoubleSafe(cols[10]);
                        Felszereltseg felszereltseg = ParseFelszereltseg(cols[11]);

                        Szallas sz;

                        // A Nyaralohajo-t a Nyaralo ELŐTT kell vizsgálni,
                        // mert a "Nyaralohajo" szövegben benne van a "Nyaralo".
                        if (nev.Contains("Kemping"))
                            sz = new Kemping(nev, cim, alapar, ertekeles, felszereltseg /*, ... */);
                        else if (nev.Contains("Nyaralohajo"))
                            sz = new Nyaralohajo(nev, cim, alapar, ertekeles, felszereltseg /*, ... */);
                        else if (nev.Contains("Hotel"))
                            sz = new Szalloda(nev, cim, alapar, ertekeles, felszereltseg /*, ... */);
                        else if (nev.Contains("Panzio"))
                            sz = new Panzio(nev, cim, alapar, ertekeles, felszereltseg /*, ... */);
                        else if (nev.Contains("Nyaralo"))
                            sz = new Nyaralo(nev, cim, alapar, ertekeles, felszereltseg /*, ... */);
                        else if (nev.Contains("Maganhaz"))
                            sz = new Maganhaz(nev, cim, alapar, ertekeles, felszereltseg /*, ... */);
                        else
                            sz = new Apartman(nev, cim, alapar, ertekeles, felszereltseg /*, ... */);

                        szallasok.Add(sz);
                    }
                }
            }
            catch (Exception ex) when (ex is IOException || ex is UnauthorizedAccessException)
            {
                Console.WriteLine(ex.Message);
            }

            return szallasok;
        }

        private static int ParseIntSafe(string s)
        {
            if (s == null) return 0;
            return int.TryParse(s.Trim(), out int eredmeny) ? eredmeny : 0;
        }

        private static double ParseDoubleSafe(string s)
        {
            if (s == null) return 0;
            s = s.Trim().Replace(',', '.');
            return double.TryParse(s, NumberStyles.Float, CultureInfo.InvariantCulture, out double d) ? d : 0;
        }

        private static Felszereltseg ParseFelszereltseg(string s)
        {
            var f = new Felszereltseg();
            if (string.IsNullOrWhiteSpace(s)) return f;

            foreach (var elem in s.Split(','))
            {
                var resz = elem.Trim().Split(':');
                string kulcs = resz[0].Trim();
                int ertek = resz.Length > 1 ? ParseIntSafe(resz[1]) : 0;

                switch (kulcs)
                {
                    case "konyha": f.Konyha = true; break;
                    case "szekreny": f.Szekreny = true; break;
                    case "szefErtekmegorzo": f.SzefErtekmegorzo = true; break;
                    case "tv": f.Tv = true; break;
                    case "furdoWcKulon": f.FurdoWcKulon = true; break;
                    case "huto": f.Huto = true; break;
                    case "wc": f.Wc = ertek; break;
                    case "furdo": f.Furdo = ertek; break;
                    case "konnektor": f.Konnektor = ertek; break;
                }
            }
            return f;
        }
    }
}
