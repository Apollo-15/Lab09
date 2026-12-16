namespace FirstDungeonMap.Core.Maps;

public class DungeonMap
{
    private readonly char[,] fields;

    public int Width => fields.GetLength(1);
    public int Height => fields.GetLength(0);

    public DungeonMap(int width, int height)
    {
        width = Math.Max(width, 3);
        height = Math.Max(height, 3);

        fields = new char[height, width];

        for (var y = 0; y < Height; y++)
        {
            for (var x = 0; x < Width; x++)
            {
                fields[y, x] = IsEdge(x, y) ? '#' : '.';
            }
        }
    }

    private bool IsEdge(int x, int y)
    {
        return x == 0 || y == 0 || x == Width - 1 || y == Height - 1;
    }

    public static DungeonMap Create(int width, int height)
    {
        return new DungeonMap(width, height);
    }

    public static DungeonMap CreateSample()
    {
        var map = new DungeonMap(12, 7);

        map.SetField(10, 1, '>');
        map.SetField(4, 3, '#');
        map.SetField(5, 3, '#');
        map.SetField(8, 4, '$');

        return map;
    }

    public bool IsInside(int x, int y)
    {
        return x >= 0 && x < Width && y >= 0 && y < Height;
    }

    public bool IsWalkable(int x, int y)
    {
        if (!IsInside(x, y))
        {
            return false;
        }

        return GetField(x, y) != '#';
    }

    public int Count(char symbol)
    {
        var count = 0;

        for (var y = 0; y < Height; y++)
        {
            for (var x = 0; x < Width; x++)
            {
                if (fields[y, x] == symbol)
                {
                    count++;
                }
            }
        }

        return count;
    }

    public bool TryFind(char symbol, out int foundX, out int foundY)
    {
        for (var y = 0; y < Height; y++)
        {
            for (var x = 0; x < Width; x++)
            {
                if (fields[y, x] == symbol)
                {
                    foundX = x;
                    foundY = y;
                    return true;
                }
            }
        }

        foundX = -1;
        foundY = -1;

        return false;
    }

    public char GetField(int x, int y)
    {
        if (!IsInside(x, y))
        {
            return '#';
        }

        return fields[y, x];
    }

    public void SetField(int x, int y, char value)
    {
        if (IsInside(x, y))
        {
            fields[y, x] = value;
        }
    }
}