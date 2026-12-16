using FirstDungeonMap.Core.Game;
using FirstDungeonMap.Core.Maps;

namespace FirstDungeonMap.App.UI;

public static class MapRenderer
{
    public static void Print(DungeonGame game)
    {
        Print(game.Map, game.Player.X, game.Player.Y);

        System.Console.WriteLine();
        System.Console.WriteLine($"Ruchy: {game.Player.MovesCount}");
        System.Console.WriteLine($"Zebrane skarby: {game.Player.CollectedTreasures}");
        System.Console.WriteLine($"Pozostale skarby: {game.RemainingTreasures}");
    }

    public static void Print(DungeonMap map, int playerX = -1, int playerY = -1)
    {
        for (var y = 0; y < map.Height; y++)
        {
            for (var x = 0; x < map.Width; x++)
            {
                if (x == playerX && y == playerY)
                {
                    System.Console.Write("@ ");
                }
                else
                {
                    System.Console.Write($"{map.GetField(x, y)} ");
                }
            }

            System.Console.WriteLine();
        }
    }

    public static void PrintLegend()
    {
        System.Console.WriteLine("Legenda: # sciana | . podloga | @ gracz | > wyjscie | $ skarb");
    }
}