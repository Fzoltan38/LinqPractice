using System.Data.Common;

namespace Linq
{
    internal class Program
    {
        public static List<Game> games = new List<Game>()
        {
            new Game{Title = "Legend of Zelda", Genre = "Adventure", ReleaseYear = 1986, Rating = 9.5, Price = 20 },
            new Game{Title = "Super Mario Bros", Genre = "Platformer", ReleaseYear = 1985, Rating = 9.2, Price = 50 },
            new Game{Title = "Elden Ring", Genre = "Rpg", ReleaseYear = 2022, Rating = 9.8, Price = 68 },
            new Game{Title = "Stardew Valley", Genre = "Rpg", ReleaseYear = 2016, Rating = 9.0, Price = 15 },
            new Game{Title = "Tetris", Genre = "Platformer", ReleaseYear = 1984, Rating = 8.9, Price = 10 },

        };
        //Sorold fel azokat a műfajokat, amelyekben legalább 2 játék található!
        public static void Osszetett4()
        {
            var result = games
                .GroupBy(x => x.Genre)
                .Where(x => x.Count() >= 2)
                .Select(x => x.Key);

            foreach (var item in result)
            {
                Console.WriteLine(item);
            }
        }

        //Melyik műfajban a legmagasabb az átlagos ár?
        public static void Osszetett3()
        {
            var result = games.GroupBy(x => x.Genre)
                            .Select(x => new { Mufaj = x.Key, AtlagAr = x.Average(y => y.Price) })
                            .OrderByDescending(x => x.AtlagAr)
                            .First();

            Console.WriteLine($"{result.Mufaj} : {result.AtlagAr}");
        }

        //Add vissza a 2 legmagasabb értékelésű játékot!
        public static void Osszetett2()
        {
            var result = games.OrderByDescending(x => x.Price).Select(x=>x.Title).Take(2);

            foreach (var item in result)
            {
                Console.WriteLine(item);
            }

        }

        //Add vissza a 9-nél magasabb értékelésű játékok címeit ABC sorrendben!
        public static void Osszetett1()
        {
            var result = games
                .Where(x => x.Rating > 9)
                .OrderByDescending(x => x.Title)
                .Select(x => x.Title);

            foreach (var title in result)
            {
                Console.WriteLine(title);
            }
        }

        // Csoportosítás kategóriákra
        public static void Csoportositas()
        {
            var groupGame = games.GroupBy(x => x.Genre);

            foreach (var group in groupGame)
            {
                Console.WriteLine(group.Key + ":" + group.Count());


                foreach (var game in group)
                {
                    Console.WriteLine($"{game.Title} - {game.Price}");
                }
                Console.WriteLine("-------------------------------");
            }
        }

        //Legmagasabb ár meghatározása
        public static int LegDragabb()
        {
            return games.Max(x=>x.Price);
        }

        // Adja vissza a játékok átlag árát

        public static double JatekokAtlagAra()
        {
            var avgPrice = games.Average(x => x.Price);
            return avgPrice; 
        }

        // Elemek rendezése
        public static List<Game> Rendezes()
        {
            var sortedByYear = games.OrderBy(x=> x.ReleaseYear);
            return sortedByYear.ToList();
        }

        //Eldönti hogy található e adott feltétellel elem(True / False)
        public static bool MegVanEBenne()
        {
            var existingGame = games.Any(game => game.ReleaseYear == 1985);
            return existingGame;
        }

        //Az Rpg kategóriába tartozó objektum a listából
        public static void RpgJatekok()
        {
            var rpgGames = games.Where(game => game.Genre == "Rpg");

            foreach (var rpg in rpgGames)
            {
                Console.WriteLine(($"{rpg.Title} - {rpg.Genre}"));
            }
        }

        //Összes Title tulajdonság a listából
        public static void OsszesTitle()
        {
            var gameTitle = games.Select(game => new { game.Title, game.Genre });

            foreach (var game in games)
            {
                Console.WriteLine($"{game.Title} - {game.Genre}");
            }
           
        }
        static void Main(string[] args)
        {
            OsszesTitle();
            Console.WriteLine("-------------------------------");
            RpgJatekok();
            Console.WriteLine("-------------------------------");
            Console.WriteLine(MegVanEBenne());
            Console.WriteLine("-------------------------------");
            foreach(var item in Rendezes())
            {
                Console.WriteLine($"{item.ReleaseYear} - {item.Title} - {item.Price}");
            }
            Console.WriteLine("-------------------------------");
            Console.WriteLine(Rendezes()[Rendezes().Count-1].Title);
            Console.WriteLine("-------------------------------");
            Console.WriteLine("A játékok átlag ára: " + JatekokAtlagAra());
            Console.WriteLine("-------------------------------");
            Console.WriteLine("A legdrágább áték ára: " + LegDragabb());
            Console.WriteLine("-------------------------------");
            Csoportositas();
            Console.WriteLine("-------------------------------");
            Osszetett1();
            Console.WriteLine("-------------------------------");
            Osszetett2();
            Console.WriteLine("-------------------------------");
            Osszetett3();
            Console.WriteLine("-------------------------------");
            Osszetett4();
        }
    }
}
