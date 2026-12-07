namespace WarGame.ConsoleApp;

public class BoardOutput
{
    const int CellWidth = 4; // ширина клетки, чтобы помещалась надпись "Враг"

    public void Output(Board board, List<Figure> figures, List<Pickup> pickups, MatchState match, Figure player, Figure enemy)
    {
        Console.Clear();
        DrawHud(match, player, enemy);
        Console.WriteLine();
        for (int x = 0; x < board.Width; x++) //вывод номеров колонок по горизонтали
        {
            Console.Write($"{x, CellWidth}");
        }
        Console.WriteLine();
        for (int y = 0; y < board.Height; y++)
        {
            Console.Write($"{y, 2}"); //номер строки по вертикали
            for (int x = 0; x < board.Width; x++)
            {
                Figure? f = FindFigure(figures, x, y);
                if (f != null)
                {
                    // оба бойца чёрные, отличаются только формой фигуры
                    Console.ForegroundColor = f.Color;
                    Console.Write(Cell(" " + f.Symbol + " "));
                    Console.ResetColor();
                    continue;
                }
                // надписи Ты / Враг над фигурами (на одну клетку выше)
                string? label = LabelAt(player, enemy, x, y);
                if (label != null)
                {
                    Console.ForegroundColor = ConsoleColor.White;
                    Console.Write(Cell(label));
                    Console.ResetColor();
                    continue;
                }
                Pickup? p = FindPickup(pickups, x, y);
                if (p != null) //подборка = цветной кружок
                {
                    Console.ForegroundColor = p.Color();
                    Console.Write(Cell(" " + p.Symbol() + " "));
                    Console.ResetColor();
                    continue;
                }
                if (board.IsBlocked(x, y)) //преграда = красный прямоугольник
                {
                    Console.BackgroundColor = ConsoleColor.Red;
                    Console.Write(Cell(""));
                    Console.ResetColor();
                    continue;
                }
                Console.Write(Cell(""));
            }
            Console.WriteLine();
        }
    }

    // Дополнить текст пробелами до ширины клетки
    private string Cell(string text)
    {
        return text.PadRight(CellWidth);
    }

    // Надпись над бойцом, если клетка свободна и не на верхнем краю поля
    private string? LabelAt(Figure player, Figure enemy, int x, int y)
    {
        if (player.IsAlive() && player.X == x && player.Y - 1 == y)
        {
            return "Ты";
        }
        if (enemy.IsAlive() && enemy.X == x && enemy.Y - 1 == y)
        {
            return "Враг";
        }
        return null;
    }

    // Счёт сверху: очки матча, номер раунда, убийства в раунде, HP, атака и броня
    private void DrawHud(MatchState match, Figure player, Figure enemy)
    {
        Console.WriteLine($"МАТЧ (до {MatchState.PointsToWin} очков): ты {match.PlayerPoints} : {match.EnemyPoints} враг");
        Console.WriteLine($"Раунд {match.RoundNumber} (для победы нужно убийств: {match.KillsNeeded()}): убийства ты {match.PlayerKills} : {match.EnemyKills} враг");
        Console.WriteLine($"Ты ({player.RaceName()}):   {HpBar(player)}  {player.HP}/{player.MaxHP} HP  Атака: {player.EffectiveDamage()}  Броня: {player.ArmorPercent()}%{BuffText(player)}");
        Console.WriteLine($"Враг ({enemy.RaceName()}): {HpBar(enemy)}  {enemy.HP}/{enemy.MaxHP} HP  Атака: {enemy.EffectiveDamage()}  Броня: {enemy.ArmorPercent()}%{BuffText(enemy)}");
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
