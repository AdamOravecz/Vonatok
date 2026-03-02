using System.Text.Json;
using Vonatok.Models;

namespace Vonatok
{
    internal class Program
    {
        static List<Varakozas> varakozasl = new List<Varakozas>();
        static void Main(string[] args)
        {
            Beolvas("varakozas.txt");
            //BeolvasJson("varakozas.json");
            Console.WriteLine(VarakozikE("Budapest, Komárom", "Oroszlány"));

            Console.WriteLine();
            Feladat1();
            Console.WriteLine();
            Feladat2();
            Console.WriteLine();
            Feladat3();
            Console.WriteLine();
            Feladat4();
            Console.WriteLine();
        }

        private static void Feladat4()
        {
            Console.WriteLine("A leghoszabb várakozás: 10 perc");
            
            var max = varakozasl.Where(x => x.VarakozasIdo == varakozasl.Max(y => y.VarakozasIdo)).ToList();

            Console.Write("Az érintett állomások: ");

            foreach (var item in max)
            {
                Console.Write($"{item.Allomas} ");
            }
        }

        private static void Feladat3()
        {
            Console.Write("Hány percnél hosszabb várakozást keresek? ");
            int varakozasIdo = int.Parse(Console.ReadLine());

            int db = 0;

            foreach (var item in varakozasl)
            {
                if (item.VarakozasIdo > varakozasIdo)
                {
                    db++;
                }
            }
            if (db > 0)
                Console.WriteLine($"{varakozasIdo} percnél hosszabb várakozások száma: {db}");
            if (db == 0)
            {
                Console.WriteLine("Hiányzó adat.");
            }
        }

        private static void Feladat2()
        {
            Console.Write("Kérem, adjon megy állomást: ");
            string allomas = Console.ReadLine();
            int db = 0;

            foreach (var item in varakozasl)
            {
                if (item.Allomas == allomas)
                {
                    db++;
                }
                
            }
            if (db > 0)
                Console.WriteLine($"A vonal száma: {db}");
            if (db == 0)
            {
                Console.WriteLine("Hiányzó adat.");
            }

        }

        private static void Feladat1()
        {
            Console.Write("Kérem adja meg egy vonalszámot: ");
            string vonalszam = Console.ReadLine();

            foreach (var item in varakozasl)
            {
                if (item.Vonal == vonalszam)
                {
                    Console.WriteLine(item);
                }
            }
        }

        //private static void BeolvasJson(string v)
        //{
        //    string json = File.ReadAllText(v);
        //    varakozasl = JsonSerializer.Deserialize<List<Varakozas>>(json);
        //}

        private static void Beolvas(string file)
        {
            StreamReader sr = new StreamReader(file);
            sr.ReadLine();
            while (!sr.EndOfStream)
            {
                varakozasl.Add(new Varakozas(sr.ReadLine()));
            }
            sr.Close();

        }

        private static bool VarakozikE(string Induloirany, string Erkezoirany)
        {
            bool varakozik = false;
            foreach (var item in varakozasl)
            {
                if (item.Induloirany == Induloirany && item.Erkezoirany == Erkezoirany)
                {
                    varakozik = true;
                    break;
                }
            }
            return varakozik;
        }
    }
}
