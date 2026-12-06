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
}