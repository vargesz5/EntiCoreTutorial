using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TourConsoleApp.Model
{
    internal class Feladatok
    {
        public List<Versenyzo> adatok = new();
        public Feladatok() 
        {
            foreach (var lines in File.ReadAllLines("tour.csv", Encoding.UTF8).Skip(1))
            {
                var parts = lines.Trim().Split(";");
                adatok.Add(new(
                    Convert.ToInt32(parts[0]),
                    TimeSpan.Parse(parts[1]),
                    parts[2],
                    parts[3],
                    parts[4]
                ));
            }
        }
        public void Feladat4()
        {
            Console.Write("4.feladat: ");
            var allfive = adatok.Where(x => x.Szakasz == 5).Count();
            Console.WriteLine($"5-ös szakasz versenyzői: {allfive}");
        }

        public void Feladat5()
        {
            Console.Write("5.feladat: ");
            double avgTime = adatok.Where(x=>x.Szakasz ==5).Average(x=>x.Masodperc());
            int above = adatok.Where(x => x.Szakasz == 5 && x.Masodperc() > avgTime).Count();
            Console.WriteLine($"Átlag felett: {above}");
        }
        public void Feladat6()
        {
            Console.Write("6.feladat: Csapatonkénti átlagos idő: ");

            var csapatAtlagok = adatok.GroupBy(x => x.CsapatNev).Select(y => new
            {
                Csapat = y.Key,
                Atlag = y.Average(y => y.Masodperc())
            });
            foreach (var item in csapatAtlagok)
            {
                Console.WriteLine($"{item.Csapat}: {item.Atlag:F1}");
            }
        }
        public void Feladat7()
        {
            Console.Write("7.feladat: ");
            var kituntetesDb = adatok.Count(x => x.Kintuntetes());
            Console.WriteLine($"Kitüntetett versenyzők: {kituntetesDb}");
        }

        public void Feladat8()
        {
            Console.Write("8.feladat: Top 10 versenyzők: ");
            var top10 = adatok.Where(x => x.Szakasz == 5).OrderBy(x => x.Ido).Take(10).ToArray();
            foreach (var item in top10)
            {
                Console.WriteLine($"{item.Nev}, {item.Ido}");
            }
            
        }
    }
}
