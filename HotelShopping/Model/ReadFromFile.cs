using System;
using System.Collections.Generic;
using System.Data;
using System.Globalization;
using System.IO;
using ExcelDataReader;

namespace HotelShopping.Model
{
    internal class ReadFromFile
    {
        public static List<Szallas> Beolvas(string fajlnev)
        {
            var szallasok = new List<Szallas>();

            try
            {
                if (!File.Exists(fajlnev))
                {
                    Console.WriteLine("A fájl nem található: " + fajlnev);
                    return szallasok;
                }

                using (var stream = File.Open(
                    fajlnev,
                    FileMode.Open,
                    FileAccess.Read,
                    FileShare.ReadWrite))
                using (var reader = ExcelReaderFactory.CreateReader(stream))
                {
                    var dataSet = reader.AsDataSet(new ExcelDataSetConfiguration
                    {
                        ConfigureDataTable = _ => new ExcelDataTableConfiguration
                        {
                            UseHeaderRow = false
                        }
                    });

                    if (dataSet.Tables.Count == 0)
                    {
                        Console.WriteLine("Az Excel-fájl nem tartalmaz munkalapot.");
                        return szallasok;
                    }

                    DataTable tabla = dataSet.Tables[0];

                    // Az első sor a fejléc.
                    for (int sorIndex = 1; sorIndex < tabla.Rows.Count; sorIndex++)
                    {
                        DataRow sor = tabla.Rows[sorIndex];

                        if (sor.ItemArray.Length < 12)
                            continue;

                        string nev = GetCell(sor, 0);
                        string cim = GetCell(sor, 1);
                        int szobakszama = ParseIntSafe(GetCell(sor, 2));
                        int alapar = ParseIntSafe(GetCell(sor, 3));
                        string cegtipus = GetCell(sor, 4);
                        string cegjegyzek = GetCell(sor, 5);
                        string szekhely = GetCell(sor, 6);
                        string mukodesiforma = GetCell(sor, 7);
                        string adoszam = GetCell(sor, 8);
                        string telephely = GetCell(sor, 9);
                        double ertekeles = ParseDoubleSafe(GetCell(sor, 10));

                        Felszereltseg felszereltseg =
                            ParseFelszereltseg(GetCell(sor, 11));

                        Felszereltseg[] felszereltsegek =
                        {
                            felszereltseg
                        };

                        Szallas szallas;

                        if (nev.IndexOf("Kemping", StringComparison.OrdinalIgnoreCase) >= 0)
                        {
                            szallas = new Kemping(
                                nev,
                                cim,
                                alapar,
                                ertekeles,
                                felszereltsegek,
                                cegtipus,
                                cegjegyzek,
                                szekhely,
                                mukodesiforma,
                                szobakszama);
                        }
                        else if (nev.IndexOf("Nyaralohajo", StringComparison.OrdinalIgnoreCase) >= 0)
                        {
                            szallas = new Nyaralohajo(
                                nev,
                                cim,
                                alapar,
                                ertekeles,
                                felszereltsegek,
                                cegtipus,
                                cegjegyzek,
                                szekhely,
                                mukodesiforma,
                                szobakszama);
                        }
                        else if (nev.IndexOf("Hotel", StringComparison.OrdinalIgnoreCase) >= 0)
                        {
                            szallas = new Szalloda(
                                nev,
                                cim,
                                alapar,
                                ertekeles,
                                felszereltsegek,
                                cegtipus,
                                cegjegyzek,
                                szekhely,
                                mukodesiforma,
                                false);
                        }
                        else if (nev.IndexOf("Panzio", StringComparison.OrdinalIgnoreCase) >= 0)
                        {
                            szallas = new Panzio(
                                nev,
                                cim,
                                alapar,
                                ertekeles,
                                felszereltsegek,
                                cegtipus,
                                cegjegyzek,
                                szekhely,
                                mukodesiforma,
                                felszereltseg.Konyha);
                        }
                        else if (nev.IndexOf("Nyaralo", StringComparison.OrdinalIgnoreCase) >= 0)
                        {
                            szallas = new Nyaralo(
                                nev,
                                cim,
                                alapar,
                                ertekeles,
                                felszereltsegek,
                                adoszam,
                                telephely,
                                false,
                                0);
                        }
                        else if (nev.IndexOf("Maganhaz", StringComparison.OrdinalIgnoreCase) >= 0)
                        {
                            szallas = new Maganhaz(
                                nev,
                                cim,
                                alapar,
                                ertekeles,
                                felszereltsegek,
                                adoszam,
                                telephely,
                                false,
                                0);
                        }
                        else
                        {
                            szallas = new Apartman(
                                nev,
                                cim,
                                alapar,
                                ertekeles,
                                felszereltsegek,
                                adoszam,
                                telephely,
                                szobakszama,
                                false);
                        }

                        szallasok.Add(szallas);
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("Hiba az Excel-fájl beolvasása közben:");
                Console.WriteLine(ex.Message);
            }

            return szallasok;
        }

        private static int ParseIntSafe(string s)
        {
            //Egész szám formátumának lekérése
            if (s == null) return 0;
            return int.TryParse(s.Trim(), out int eredmeny) ? eredmeny : 0;
        }

        private static double ParseDoubleSafe(string s)
        {
            //Double formátumának lekérése
            if (s == null) return 0;
            s = s.Trim().Replace(',', '.');
            return double.TryParse(s, NumberStyles.Float, CultureInfo.InvariantCulture, out double d) ? d : 0;
        }

        private static Felszereltseg ParseFelszereltseg(string s)
        {
            //Felszereltség formátumának lekérése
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

        private static string GetCell(DataRow sor, int index)
        {
            if (index >= sor.ItemArray.Length || sor[index] == null)
                return string.Empty;

            return Convert.ToString(sor[index]).Trim();
        }
    }
}
