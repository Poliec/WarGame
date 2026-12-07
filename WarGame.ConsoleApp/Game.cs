using System.Runtime.InteropServices;
using WarGame.ConsoleApp;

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
}