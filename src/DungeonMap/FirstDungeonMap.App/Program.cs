using System;
using FirstDungeonMap.App.UI;
using FirstDungeonMap.Core.Game;
using FirstDungeonMap.Core.Maps;

namespace FirstDungeonMap.App;

public static class Program
{
    private const int PlayerX = 2;
    private const int PlayerY = 2;

    public static void Main()
    {
        System.Console.WriteLine("=== PIERWSZA MAPA LOCHU ===");
        System.Console.WriteLine("Wybierz zadanie 1-8:");

        if (!int.TryParse(System.Console.ReadLine(), out var taskNumber) || taskNumber < 1 || taskNumber > 8)
        {
            System.Console.WriteLine("Niepoprawny numer zadania.");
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
            case 8: Task8(); break;
        }
    }

    private static void Task1()
    {
        char[,] map = {
            { '#', '#', '#', '#', '#' },
            { '#', '.', '.', '>', '#' },
            { '#', '.', '.', '.', '#' },
            { '#', '#', '#', '#', '#' }
        };

        for (var y = 0; y < map.GetLength(0); y++)
        {
            for (var x = 0; x < map.GetLength(1); x++)
            {
                System.Console.Write($"{map[y, x]} ");
            }

            System.Console.WriteLine();
        }

        System.Console.WriteLine($"Mapa ma {map.GetLength(0)} wiersze i {map.GetLength(1)} kolumn.");
    }

    private static void Task2()
    {
        var map = DungeonMap.Create(12, 7);

        MapRenderer.Print(map);
    }

    private static void Task3()
    {
        var map = DungeonMap.Create(12, 7);

        map.SetField(10, 1, '>');
        map.SetField(4, 2, '$');
        map.SetField(6, 3, '#');
        map.SetField(8, 4, '#');

        MapRenderer.Print(map);
    }

    private static void Task4()
    {
        var map = DungeonMap.CreateSample();

        MapRenderer.Print(map, PlayerX, PlayerY);

        System.Console.WriteLine($"Pozycja gracza: X = {PlayerX}, Y = {PlayerY}");
    }

    private static void Task5()
    {
        var map = DungeonMap.CreateSample();

        int[,] coordinates = {
            { 2, 2 },
            { 0, 0 },
            { 20, 3 },
            { 10, 5 },
            { 4, 3 }
        };

        for (var i = 0; i < coordinates.GetLength(0); i++)
        {
            var x = coordinates[i, 0];
            var y = coordinates[i, 1];

            var inside = map.IsInside(x, y);
            var walkable = map.IsWalkable(x, y);

            System.Console.WriteLine($"Pozycja ({x}, {y}):");
            System.Console.WriteLine($"Wewnatrz mapy: {inside}");
            System.Console.WriteLine($"Mozna przejsc: {walkable}");
        }
    }

    private static void Task6()
    {
        var map = DungeonMap.CreateSample();

        MapRenderer.Print(map, PlayerX, PlayerY);

        System.Console.WriteLine();
        System.Console.WriteLine("=== RAPORT MAPY ===");

        System.Console.WriteLine($"Liczba wierszy: {map.Height}");
        System.Console.WriteLine($"Liczba kolumn: {map.Width}");

        System.Console.WriteLine($"Liczba scian: {map.Count('#')}");
        System.Console.WriteLine($"Liczba pol: {map.Count('.')}");
        System.Console.WriteLine($"Liczba skarbow: {map.Count('$')}");
        System.Console.WriteLine($"Liczba wyjsc: {map.Count('>')}");

        if (map.TryFind('>', out int exitX, out int exitY))
        {
            System.Console.WriteLine($"Wyjscie znajduje sie na pozycji: ({exitX}, {exitY})");
        }
        else
        {
            System.Console.WriteLine("Nie znaleziono wyjscia.");
        }
    }

    private static void Task7()
    {
        var map = DungeonMap.Create(12, 7);

        map.SetField(10, 1, '>');

        map.SetField(3, 2, '$');
        map.SetField(9, 4, '$');

        map.SetField(6, 2, '#');
        map.SetField(6, 3, '#');
        map.SetField(6, 4, '#');

        map.SetField(3, 3, '#');
        map.SetField(4, 3, '#');

        MapRenderer.Print(map, PlayerX, PlayerY);

        System.Console.WriteLine();
        MapRenderer.PrintLegend();

        System.Console.WriteLine();
        System.Console.WriteLine("=== RAPORT WLASNEJ MAPY ===");

        System.Console.WriteLine($"Liczba scian: {map.Count('#')}");
        System.Console.WriteLine($"Liczba skarbow: {map.Count('$')}");
        System.Console.WriteLine($"Liczba wyjsc: {map.Count('>')}");
    }

    private static void Task8()
    {
        var map = DungeonMap.CreateSample();

        var player = new Player("Player", PlayerX, PlayerY);

        var game = new DungeonGame(map, player);

        System.Console.WriteLine();
        System.Console.WriteLine("=== DUNGEON RIDER ===");
        System.Console.WriteLine("Sterowanie: W - gora, S - dol, A - lewo, D - prawo");
        System.Console.WriteLine("Q - zakoncz gre");
        System.Console.WriteLine("Zbierz wszystkie skarby i znajdz wyjscie.");

        while (!game.IsFinished)
        {
            System.Console.WriteLine();
            MapRenderer.Print(game);

            System.Console.WriteLine();
            System.Console.Write("Podaj ruch: ");

            var command = System.Console.ReadLine();

            if (string.IsNullOrWhiteSpace(command))
            {
                continue;
            }

            command = command.ToUpper();

            if (command == "Q")
            {
                System.Console.WriteLine("Koniec gry.");
                return;
            }

            var dx = 0;
            var dy = 0;

            switch (command)
            {
                case "W":
                    dy = -1;
                    break;

                case "S":
                    dy = 1;
                    break;

                case "A":
                    dx = -1;
                    break;

                case "D":
                    dx = 1;
                    break;

                default:
                    System.Console.WriteLine("Niepoprawny ruch.");
                    continue;
            }

            var nextX = player.X + dx;
            var nextY = player.Y + dy;

            if (map.GetField(nextX, nextY) == '>' && game.RemainingTreasures > 0)
            {
                System.Console.WriteLine("Najpierw zbierz wszystkie skarby!");
                continue;
            }

            if (!player.TryMove(dx, dy, map))
            {
                System.Console.WriteLine("Nie mozna przejsc w tym kierunku.");
                continue;
            }

            if (game.IsAtExit && game.RemainingTreasures > 0)
            {
                System.Console.WriteLine("Musisz zebrac wszystkie skarby przed wyjsciem.");
            }
        }

        System.Console.WriteLine();
        MapRenderer.Print(game);

        System.Console.WriteLine();
        System.Console.WriteLine("Gratulacje! Udalo Ci sie ukonczyc gre.");
        System.Console.WriteLine($"Liczba ruchow: {player.MovesCount}");
        System.Console.WriteLine($"Zebrane skarby: {player.CollectedTreasures}");
    }
}