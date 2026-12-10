using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using HotelShopping.Model;

namespace HotelShopping
{
    internal class Program
    {
        private const string OutputFileName = "valasztas.txt";

        private static void Main(string[] args)
        {
            string fajlnev = Path.Combine(
                AppDomain.CurrentDomain.BaseDirectory,
                "HotelShopping.xlsx");

            List<Szallas> szallasok = ReadFromFile.Beolvas(fajlnev);

            if (szallasok.Count == 0)
            {
                Console.WriteLine("Nem sikerült szálláshelyet beolvasni.");
                Console.ReadKey();
                return;
            }
            while (true)
            {
                Console.Clear();
                Console.WriteLine("== Szálláshely választó ==");
                Console.WriteLine("1 - Hotel");
                Console.WriteLine("2 - Panzió");
                Console.WriteLine("3 - Kemping");
                Console.WriteLine("4 - Nyaralóhajó");
                Console.WriteLine("5 - Nyaraló");
                Console.WriteLine("6 - Magánház");
                Console.WriteLine("7 - Apartman");
                Console.WriteLine("0 - Kilépés");
                Console.Write("Válasszon egy lehetőséget: ");

                string menu = Console.ReadLine();

                if (menu == "0")
                {
                    break;
                }
                List<Szallas> kivalasztottTipus = SzallasokSzures(szallasok, menu);

                if (kivalasztottTipus == null)
                {
                    Console.WriteLine("Érvénytelen menüpont.");
                    Szunet();
                    continue;
                }

                if (kivalasztottTipus.Count == 0)
                {
                    Console.WriteLine("Ebben a kategóriában nincs szálláshely.");
                    Szunet();
                    continue;
                }

                Szallas kivalasztottSzallas = SzallasKivalasztasa(kivalasztottTipus);

                if (kivalasztottSzallas == null)
                    continue;

                SzallasAdatai(kivalasztottSzallas);

                Console.WriteLine("Nyomjon meg egy billentyűt az értékelés megadásához...");
                Console.ReadKey();

                double ertekeles = ErtekelesBekrese();

                string osszegzes = "A választott szálláshely: " + kivalasztottSzallas.GetNev() + "\nCím: " + kivalasztottSzallas.GetCim() + "\nAlapár: " + kivalasztottSzallas.GetAlapAr() + "\nKorábbi értékelés: " + kivalasztottSzallas.GetErtekeles().ToString("0.##", CultureInfo.InvariantCulture) + "\nA megadott értékelés: " + ertekeles.ToString("0.##", CultureInfo.InvariantCulture);

                Console.WriteLine();
                Console.WriteLine("Összegzés");
                Console.WriteLine(osszegzes);

                try
                {
                    File.WriteAllText(OutputFileName, osszegzes);
                    Console.WriteLine();
                    Console.WriteLine("Az összegzés el lett mentve ide: " + OutputFileName);
                }
                catch (IOException ex)
                {
                    Console.WriteLine("Nem sikerült elmenteni az összegzést: " + ex.Message);
                }

                Szunet();
            }
        }

        private static List<Szallas> SzallasokSzures(
            List<Szallas> szallasok,
            string menu)
        {
            //Szűrés a szálláshely típusára a menüpont alapján LINQ használátával
            switch (menu)
            {
                case "1":
                    return szallasok
                        .Where(szallas => szallas is Szalloda)
                        .ToList();

                case "2":
                    return szallasok
                        .Where(szallas => szallas is Panzio)
                        .ToList();

                case "3":
                    return szallasok
                        .Where(szallas => szallas is Kemping)
                        .ToList();

                case "4":
                    return szallasok
                        .Where(szallas => szallas is Nyaralohajo)
                        .ToList();

                case "5":
                    return szallasok
                        .Where(szallas => szallas is Nyaralo)
                        .ToList();

                case "6":
                    return szallasok
                        .Where(szallas => szallas is Maganhaz)
                        .ToList();

                case "7":
                    return szallasok
                        .Where(szallas => szallas is Apartman)
                        .ToList();

                default:
                    return null;
            }
        }

        private static Szallas SzallasKivalasztasa(List<Szallas> szallasok)
        {
            Console.Clear();
            Console.WriteLine("Elérhető szálláshelyek");

            for (int i = 0; i < szallasok.Count; i++)
            {
                Console.WriteLine(
                    "{0} - {1}",
                    i + 1,
                    szallasok[i].GetNev());
            }

            Console.WriteLine("0 - Vissza");
            Console.Write("Válasszon szálláshelyet: ");

            int sorszam;

            if (!int.TryParse(Console.ReadLine(), out sorszam))
            {
                Console.WriteLine("Érvénytelen választás.");
                Szunet();
                return null;
            }

            if (sorszam == 0)
                return null;

            if (sorszam < 1 || sorszam > szallasok.Count)
            {
                Console.WriteLine("Nincs ilyen sorszám.");
                Szunet();
                return null;
            }

            return szallasok[sorszam - 1];
        }

        private static double ErtekelesBekrese()
        {
            while (true)
            {
                Console.Write("Adjon meg egy értékelést 1 és 5 között: ");

                string input = Console.ReadLine();

                if (input == null)
                    continue;

                input = input.Replace(',', '.');

                double ertekeles;

                //Értékelés bekérése és ellenőrzése, hogy 1 és 5 között van-e
                if (double.TryParse(
                    input,
                    NumberStyles.AllowDecimalPoint,
                    CultureInfo.InvariantCulture,
                    out ertekeles)
                    && ertekeles >= 1
                    && ertekeles <= 5)
                {
                    return ertekeles;
                }

                Console.WriteLine("Az értékelésnek 1 és 5 közötti számnak kell lennie.");
            }
        }

        private static void szallasFelszerelés(Szallas szallas)
        {
            Felszereltseg felszereltseg = szallas.GetFelszereltseg();

            Console.WriteLine("  Konyha: " + (felszereltseg.Konyha ? "van" : "nincs"));
            Console.WriteLine("  Szekrény: " + (felszereltseg.Szekreny ? "van" : "nincs"));
            Console.WriteLine("  Széf értékmegőrző: " + (felszereltseg.SzefErtekmegorzo ? "van" : "nincs"));
            Console.WriteLine("  TV: " + (felszereltseg.Tv ? "van" : "nincs"));
            Console.WriteLine("  Fürdő-WC külön: " + (felszereltseg.FurdoWcKulon ? "van" : "nincs"));
            Console.WriteLine("  Hűtő: " + (felszereltseg.Huto ? "van" : "nincs"));
            Console.WriteLine("  WC: " + felszereltseg.Wc);
            Console.WriteLine("  Fürdő: " + felszereltseg.Furdo);
            Console.WriteLine("  Konnektor: " + felszereltseg.Konnektor);
        }

        private static void SzallasAdatai(Szallas szallas)
        {
            Console.Clear();
            Console.WriteLine("A kiválasztott szálláshely adatai");
            Console.WriteLine("Név: " + szallas.GetNev());
            Console.WriteLine("Cím: " + szallas.GetCim());
            Console.WriteLine(
                "Alapár: " +
                szallas.GetAlapAr().ToString(CultureInfo.InvariantCulture));
            Console.WriteLine(
                "Korábbi értékelés: " +
                szallas.GetErtekeles().ToString("0.##", CultureInfo.InvariantCulture));
            Console.WriteLine("Felszereltség:");

            Felszereltseg felszereltseg = szallas.GetFelszereltseg();

            // A speciális adatok a konkrét szálláshely-típusból olvashatók ki,
            // nem a Felszereltseg osztályból.
            if (szallas is Nyaralohajo)
            {
                szallasFelszerelés(szallas);
                Nyaralohajo nyaralohajo = (Nyaralohajo)szallas;
                Console.WriteLine("  Útvonal: " + nyaralohajo.Utvonal);
            }
            else if (szallas is Szalloda)
            {
                szallasFelszerelés(szallas);
                Szalloda szalloda = (Szalloda)szallas;
                Console.WriteLine(" Bár: " + (szalloda.Bar ? "van" : "nincs"));
            }
            else if (szallas is Kemping)
            {
                szallasFelszerelés(szallas);
                Kemping kemping = (Kemping)szallas;
                Console.WriteLine(" Férőhelyek száma: " + kemping.Ferohely);
            }
            else
            {
                szallasFelszerelés(szallas);
            }


            if (szallas is Ceg)
            {
                Ceg ceg = (Ceg)szallas;

                Console.WriteLine("Céges szálláshely");
                Console.WriteLine("Cég típusa: " + ceg.CegTipus);
                Console.WriteLine("Cégjegyzékszám: " + ceg.CegJegyzekSzam);
                Console.WriteLine("Székhely: " + ceg.Szekhely);
                Console.WriteLine("Működési forma: " + ceg.MukodesiForma);
            }
            else if (szallas is Maganszemely)
            {
                Maganszemely maganszemely = (Maganszemely)szallas;

                Console.WriteLine("Magánszálláshely");
                Console.WriteLine("Adószám: " + maganszemely.Adoszam);
                Console.WriteLine("Telephely: " + maganszemely.Telephely);
            }
            else
            {
                Console.WriteLine("Ismeretlen szálláshelytípus");
            }

            Console.WriteLine("Érvényes adatok: " + (szallas.Valid() ? "igen" : "nem"));
            Console.WriteLine();
        }

        private static void Szunet()
        {
            Console.WriteLine();
            Console.WriteLine("A folytatáshoz nyomjon meg egy billentyűt...");
            Console.ReadKey();
        }
    }
}
