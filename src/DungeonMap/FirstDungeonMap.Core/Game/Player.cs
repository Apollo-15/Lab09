using System;
using FirstDungeonMap.Core.Maps;

namespace FirstDungeonMap.Core.Game;

public class Player
{
    public string Name { get; }
    public int X { get; private set; }
    public int Y { get; private set; }

    public int MovesCount { get; private set; }
    public int CollectedTreasures { get; private set; }

    public Player(string name, int x, int y)
    {
        Name = name;
        X = x;
        Y = y;

        MovesCount = 0;
        CollectedTreasures = 0;
    }

    public bool TryMove(int dx, int dy, DungeonMap map)
    {
        if (Math.Abs(dx) + Math.Abs(dy) != 1)
        {
            return false;
        }

        var nextX = X + dx;
        var nextY = Y + dy;

        if (!map.IsWalkable(nextX, nextY))
        {
            return false;
        }

        X = nextX;
        Y = nextY;

        MovesCount++;

        CollectTreasure(map);

        return true;
    }

    private void CollectTreasure(DungeonMap map)
    {
        if (map.GetField(X, Y) == '$')
        {
            CollectedTreasures++;
            map.SetField(X, Y, '.');
        }
    }
}