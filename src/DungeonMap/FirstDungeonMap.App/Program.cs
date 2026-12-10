using FirstDungeonMap.App.UI;
using FirstDungeonMap.Core.Maps;

namespace FirstDungeonMap.App;

public static class Program
{
    private const int PlayerX = 2;
    private const int PlayerY = 2;

    public static void Main()
    {
        Console.WriteLine("=== PIERWSZA MAPA LOCHU ===");
        Console.WriteLine("Wybierz zadanie 1–7:");

        if (!int.TryParse(Console.ReadLine(), out int taskNumber) || taskNumber < 1 || taskNumber > 7)
        {
            Console.WriteLine("Niepoprawny numer zadania.");
            return;
        }

        switch (taskNumber)
        {
            case 1: Task1(); break;
            case 2: Task2(); break;
            case 3: Task3(); break;
            case 4: Task4(); break;
            case 5: Task5(); break;
            case 6: Task6(); break;
            case 7: Task7(); break;
        }
    }

    private static void Task1()
    {
        char[,] map =
        {
            { '#', '#', '#', '#', '#' },
            { '#', '.', '.', '>', '#' },
            { '#', '.', '.', '.', '#' },
            { '#', '#', '#', '#', '#' }
        };

        
        for (int y = 0; y < map.GetLength(0); y++)
        {
            for (int x = 0; x < map.GetLength(1); x++)
            {
                System.Console.Write(map[y, x] + " ");
            }

            System.Console.WriteLine();
        }
        
        Console.WriteLine($"Mapa ma {map.GetLength(0)} wiersze i {map.GetLength(1)} kolumn.");
    }
    
    private static void Task2()
    {
        char[,] map = new char[7, 12];

        for (int y = 0; y < map.GetLength(0); y++)
        {
            for (int x = 0; x < map.GetLength(1); x++)
            {
                if (y == 0 || y == map.GetLength(0) - 1 ||
                    x == 0 || x == map.GetLength(1) - 1)
                {
                    map[y, x] = '#';
                }
                else
                {
                    map[y, x] = '.';
                }
            }
        }

        MapRenderer.Print(map);
    }

    private static void Task3()
    {
        char[,] map = DungeonMap.Create(12, 7);

        map[1, 10] = '>';
        map[2, 4] = '$';
        map[3, 6] = '#';
        map[4, 8] = '#';

        MapRenderer.Print(map);
    }

    private static void Task4()
    {
        char[,] map = DungeonMap.CreateSample();

        MapRenderer.Print(map, PlayerX, PlayerY);

        System.Console.WriteLine($"Pozycja gracza: X = {PlayerX}, Y = {PlayerY}");
    }
    
    private static void Task5()
    {
        char[,] map = DungeonMap.CreateSample();

        int[,] coordinates =
        {
            { 2, 2 },
            { 0, 0 },
            { 20, 3 },
            { 10, 5 },
            { 4, 3 }
        };

        for (int i = 0; i < coordinates.GetLength(0); i++)
        {
            int x = coordinates[i, 0];
            int y = coordinates[i, 1];

            bool inside = DungeonMap.IsInside(map, x, y);
            bool walkable = DungeonMap.IsWalkable(map, x, y);

            System.Console.WriteLine($"Pozycja ({x}, {y}):");
            System.Console.WriteLine($"  Wewnątrz mapy: {inside}");
            System.Console.WriteLine($"  Można przejść: {walkable}");
        }
    }

    
    private static void Task6()
    {
        char[,] map = DungeonMap.CreateSample();

        MapRenderer.Print(map, PlayerX, PlayerY);

        System.Console.WriteLine();
        System.Console.WriteLine("=== RAPORT MAPY ===");

        System.Console.WriteLine($"Liczba wierszy: {map.GetLength(0)}");
        System.Console.WriteLine($"Liczba kolumn: {map.GetLength(1)}");

        System.Console.WriteLine($"Liczba ścian: {DungeonMap.CountSymbol(map, '#')}");
        System.Console.WriteLine($"Liczba pól: {DungeonMap.CountSymbol(map, '.')}");
        System.Console.WriteLine($"Liczba skarbów: {DungeonMap.CountSymbol(map, '$')}");
        System.Console.WriteLine($"Liczba wyjść: {DungeonMap.CountSymbol(map, '>')}");

        if (DungeonMap.TryFindSymbol(map, '>', out int exitX, out int exitY))
        {
            System.Console.WriteLine($"Wyjście znajduje się na pozycji: ({exitX}, {exitY})");
        }
        else
        {
            System.Console.WriteLine("Nie znaleziono wyjścia.");
        }
    }
    
    
    private static void Task7()
    {
        char[,] map = DungeonMap.Create(12, 7);

        map[1, 10] = '>';

        map[2, 3] = '$';
        map[4, 9] = '$';

        map[2, 6] = '#';
        map[3, 6] = '#';
        map[4, 6] = '#';

        map[3, 3] = '#';
        map[3, 4] = '#';
        
        MapRenderer.Print(map, PlayerX, PlayerY);

        System.Console.WriteLine();
        MapRenderer.PrintLegend();

        System.Console.WriteLine();
        System.Console.WriteLine("=== RAPORT WLASNEJ MAPY ===");

        System.Console.WriteLine($"Liczba scian: {DungeonMap.CountSymbol(map, '#')}");
        System.Console.WriteLine($"Liczba skarbow: {DungeonMap.CountSymbol(map, '$')}");
        System.Console.WriteLine($"Liczba wyjsc: {DungeonMap.CountSymbol(map, '>')}");
    }
}
