using FirstDungeonMap.Core.Maps;

namespace FirstDungeonMap.Core.Game;

public class DungeonGame
{
    public DungeonMap Map { get; }
    public Player Player { get; }

    public int RemainingTreasures => Map.Count('$');

    public bool IsAtExit => Map.GetField(Player.X, Player.Y) == '>';

    public bool IsFinished => IsAtExit && RemainingTreasures == 0;

    public DungeonGame(DungeonMap map, Player player)
    {
        Map = map;
        Player = player;
    }
}