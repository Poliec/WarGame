namespace WarGame.ConsoleApp;
public class Game
{
    private Random rnd = new Random();

    public bool TryMove(Board board, List<Figure> figures, Figure f, int dx, int dy)
    {
        int newX = f.X + dx;
        int newY = f.Y + dy;
        if (!board.IsInside(newX, newY) || board.IsBlocked(newX,newY) || BoardOutput.FindFigure(figures, newX, newY) != null)
        {
            return false;
        }
        else
        {
            f.X += dx;
            f.Y += dy;
            return true;
        }
    }

    // Ход на несколько клеток (человек идёт на 2). Останавливаемся на первой заблокированной клетке.
    public int TryMoveSteps(Board board, List<Figure> figures, Figure f, int dx, int dy, int steps)
    {
        int moved = 0;
        for (int i = 0; i < steps; i++)
        {
            if (TryMove(board, figures, f, dx, dy))
            {
                moved++;
            }
            else break;
        }
        return moved;
    }

    // Проверка, что между атакующим и целью на одной линии нет преграды
    public bool HasLineOfSight(Board board, Figure attacker, Figure target)
    {
        int stepX = Math.Sign(target.X - attacker.X); //даёт -1, 0 или 1
        int stepY = Math.Sign(target.Y - attacker.Y);
        int cx = attacker.X + stepX; //первая клетка после атакующего
        int cy = attacker.Y + stepY;
        while (cx != target.X || cy != target.Y)
        {
            if (board.IsBlocked(cx, cy))
            {
                return false; //преграда перекрывает выстрел
            }
            cx += stepX;
            cy += stepY;
        }
        return true;
    }

    // Активная способность (одна у всех): удар по врагу в радиусе Range.
    // Стрелять можно только по прямой (одна строка или один столбец) и не сквозь преграды.
    // Возвращает цель, которую удалось ударить, или null, если в зоне атаки никого нет.
    public Figure? TryAttack(Board board, List<Figure> figures, Figure attacker)
    {
        foreach (Figure target in figures)
        {
            if (!target.IsAlive() || target.IsPlayer == attacker.IsPlayer){continue;}
            if (target.X != attacker.X && target.Y != attacker.Y){continue;}
            int distance = Math.Abs(target.X - attacker.X) + Math.Abs(target.Y - attacker.Y);
            if (distance > attacker.Range){continue;}
            if (!HasLineOfSight(board, attacker, target)){continue;}
            target.ReceiveAttack(attacker.EffectiveDamage());
            return target;
        }
        return null;
    }

    // Если фигура стоит на подборке - применить эффект и убрать подборку с поля
    public bool TryCollectPickup(List<Pickup> pickups, Figure f)
    {
        foreach (Pickup p in pickups)
        {
            if (p.X == f.X && p.Y == f.Y)
            {
                p.Apply(f);
                pickups.Remove(p);
                return true;
            }
        }
        return false;
    }

    // Случайный появ подборки: не больше трёх на поле, на свободной клетке без фигур
    public Pickup? SpawnRandomPickup(Board board, List<Figure> figures, List<Pickup> pickups, int chancePercent = 15)
    {
        if (pickups.Count >= 3)
        {
            return null;
        }
        if (rnd.Next(0, 100) >= chancePercent)
        {
            return null;
        }
        int attempts = 0;
        while (attempts < 50)
        {
            int x = rnd.Next(0, board.Width);
            int y = rnd.Next(0, board.Height);
            if (!board.IsBlocked(x, y)
                && BoardOutput.FindFigure(figures, x, y) == null
                && pickups.All(p => p.X != x || p.Y != y))
            {
                PickupType type = (PickupType)rnd.Next(0, 3);
                Pickup pickup = new Pickup(type, x, y);
                pickups.Add(pickup);
                return pickup;
            }
            attempts++;
        }
        return null;
    }

    public void ComputerMove(Board board, List<Figure> figures)
    {
        List<Figure> compFigures = new List<Figure>{}; //собрать живые фигуры компьютера
        foreach (Figure f in figures)
        {
            if (!f.IsPlayer && f.IsAlive())
            {
                compFigures.Add(f);
            }
        }
        if (compFigures.Count == 0) //если ходить некем, выйти
        {
            return;
        }
        int attempts = 0; //пробовать сходить, не больше 20 раз
        while (attempts < 20)
        {
            Figure choosen = compFigures[rnd.Next(0, compFigures.Count)]; //случайная фигура
            int dir = rnd.Next(0, 4); //случайное направление 0..3
            int dx = 0;
            int dy = 0;
            switch (dir)
            {
                case 0: dy = -1; break;
                case 1: dy = 1; break;
                case 2: dx = -1; break;
                case 3: dx = 1; break;
            }
            if (TryMove(board, figures, choosen, dx, dy))
            {
                return;
            }
            attempts++;
        }
    }

    // Полный ход компьютера: шаг в случайную сторону, подбор подборки,
    // удар по игроку, если тот в зоне атаки. Возвращает цель, если атаковал.
    public Figure? ComputerTurn(Board board, List<Figure> figures, List<Pickup> pickups)
    {
        ComputerMove(board, figures);
        foreach (Figure f in figures)
        {
            if (!f.IsPlayer && f.IsAlive())
            {
                TryCollectPickup(pickups, f);
                Figure? target = TryAttack(board, figures, f);
                f.Regenerate(); //пассивка орка срабатывает и у компьютера
                if (target != null)
                {
                    return target;
                }
            }
        }
        return null;
    }
}
