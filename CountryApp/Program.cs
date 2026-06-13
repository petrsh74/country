using System;
using System.Linq;
using CountryModel;
using CountryData;

namespace CountryApp
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8;

            using (var db = new CountryContext())
            {
                db.Database.EnsureCreated();

                db.Countries.Add(new Country
                {
                    Name = "Україна",
                    Capital = "Київ",
                    Population = 40000000,
                    Area = 603700,
                    Continent = "Європа"
                });
                db.SaveChanges();

                Console.WriteLine("Всі країни:");
                var countries = db.Countries.ToList();
                foreach (var c in countries)
                    Console.WriteLine($"{c.Name} - {c.Capital}, {c.Population} жителів");

                var country = db.Countries.FirstOrDefault(c => c.Name == "Україна");
                if (country != null)
                {
                    country.Population = 41000000;
                    db.SaveChanges();
                    Console.WriteLine("Оновлено населення України");
                }

                var deleteCountry = db.Countries.FirstOrDefault(c => c.Name == "Україна");
                if (deleteCountry != null)
                {
                    db.Countries.Remove(deleteCountry);
                    db.SaveChanges();
                    Console.WriteLine("Україну видалено з бази");
                }
            }

            Console.WriteLine("Робота завершена");
            Console.ReadKey();
        }
    }
}