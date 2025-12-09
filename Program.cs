using System;
using HouseFactoryLib;

namespace HouseFactoryConsoleApp
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("=== House Factory Method Demo ===");

            var lib = LibraryConnector.Instance; // Singleton доступу

            // Демонстрація: будуємо кілька типів
            var stoneCreator = lib.GetCreator("stone");
            var stoneHouse = stoneCreator.ConstructHouse("10 Stone St.");
            Console.WriteLine(stoneHouse.Describe());

            var woodCreator = lib.GetCreator("wood");
            var woodHouse = woodCreator.ConstructHouse("5 Timber Ave.");
            Console.WriteLine(woodHouse.Describe());

            var brickCreator = lib.GetCreator("brick");
            var brickHouse = brickCreator.ConstructHouse("3 Brick Blvd.");
            Console.WriteLine(brickHouse.Describe());

            // Показати, що Singleton однаковий екземпляр
            Console.WriteLine($"LibraryConnector is single instance: {ReferenceEquals(lib, LibraryConnector.Instance)}");

            Console.WriteLine("Press any key to exit...");
            Console.ReadKey();
        }
    }
}
