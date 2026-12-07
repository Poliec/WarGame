namespace WarGame.ConsoleApp;

public class BoardOutput
{
    public void Output(Board board, List<Figure> figures, List<Pickup> pickups, MatchState match, Figure player, Figure enemy)
    {
        Console.Clear();
        DrawHud(match, player, enemy);
        Console.WriteLine();
        for (int x = 0; x < board.Width; x++) //вывод 1 2 3... по горизонтали
        {
            if (x > 9)
            {
                Console.Write(" ");
                Console.Write(x);
            }
            else 
            {
                Console.Write("  ");
                Console.Write(x);
            }
        }
        Console.WriteLine();
        for (int y = 0; y < board.Height; y++) //вывод 123... по вертикали
        {
            if (y < 10)
            {
                Console.Write(" " + y);
            }
            else Console.Write(y);
            for (int x = 0; x < board.Width; x++)
            {
                Figure? f = FindFigure(figures, x, y);
                if (f != null)
                {
                    Console.ForegroundColor = f.Color; //вывод фигур
                    if (f.IsPlayer)
                    {
                        Console.Write(" " + f.Symbol + " ");
                    }
                    else Console.Write("[" + f.Symbol + "]");
                    Console.ResetColor();
                }
                else
                {
                    Pickup? p = FindPickup(pickups, x, y);
                    if (p != null) //подборка = цветной кружок
                    {
                        Console.ForegroundColor = p.Color();
                        Console.Write(" " + p.Symbol() + " ");
                        Console.ResetColor();
                    }
                    else if (board.IsBlocked(x, y)) //преграда = красный прямоугольник
                    {
                        Console.BackgroundColor = ConsoleColor.Red;
                        Console.Write("   ");
                        Console.ResetColor();
                    }
                    else Console.Write("   ");
                }
            }
            Console.WriteLine();
        }
    }

    // Счёт сверху: очки матча, номер раунда, убийства в раунде, HP и усиления
    private void DrawHud(MatchState match, Figure player, Figure enemy)
    {
        Console.WriteLine($"МАТЧ (до {MatchState.PointsToWin} очков): ты {match.PlayerPoints} : {match.EnemyPoints} враг");
        Console.WriteLine($"Раунд {match.RoundNumber} (для победы нужно убийств: {match.KillsNeeded()}): убийства ты {match.PlayerKills} : {match.EnemyKills} враг");
        Console.WriteLine($"Ты ({player.RaceName()}):   {HpBar(player)}  {player.HP}/{player.MaxHP} HP{BuffText(player)}");
        Console.WriteLine($"Враг ({enemy.RaceName()}): {HpBar(enemy)}  {enemy.HP}/{enemy.MaxHP} HP{BuffText(enemy)}");
    }

    private string HpBar(Figure f)
    {
        int total = 20;
        int filled = f.MaxHP > 0 ? f.HP * total / f.MaxHP : 0;
        return "[" + new string('█', filled) + new string(' ', total - filled) + "]";
    }

    private string BuffText(Figure f)
    {
        string s = "";
        if (f.AttackBuff) s += "  [Атака +50%]";
        if (f.ArmorBuff) s += "  [Броня +50%]";
        return s;
    }

    public static Figure? FindFigure(List<Figure> figures, int x, int y)
    {
        foreach (Figure f in figures)
        {
            if (f.X == x && f.Y == y && f.HP > 0)
            {
                return f;
            }
        }
        return null;
    }

    public static Pickup? FindPickup(List<Pickup> pickups, int x, int y)
    {
        foreach (Pickup p in pickups)
        {
            if (p.X == x && p.Y == y)
            {
                return p;
            }
        }
        return null;
    }
}
