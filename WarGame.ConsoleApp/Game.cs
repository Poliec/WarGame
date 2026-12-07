namespace WarGame.ConsoleApp;
public class Game
{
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

    public bool TryAttack(Board board, List<Figure> figures, Figure attaсker)
    {
        foreach (Figure target in figures)
        {
            if (!target.IsAlive() || target.IsPlayer == attaсker.IsPlayer){continue;}
            if (target.X != attaсker.X && target.Y != attaсker.Y){continue;}
            int distance = Math.Abs(target.X - attaсker.X) + Math.Abs(target.Y - attaсker.Y);
            if (distance > attaсker.Range){continue;}
            target.TakeDamage(attaсker.Damage);
            int stepX = Math.Sign(target.X - attaсker.X); //даёт -1, 0 или 1
            int stepY = Math.Sign(target.Y - attaсker.Y);
            int cx = attaсker.X + stepX; //первая клетка после атакующего
            int cy = attaсker.Y + stepY;
            while (cx != target.Y && cy != target.Y)
            {
                if (board.IsBlocked(cx, cy))
                {
                    continue;
                }
                cx += stepX;
                cy += stepY;
            }
            return true;
        }
        return false;
    }
}