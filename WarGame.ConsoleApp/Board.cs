namespace WarGame.ConsoleApp;

public class Board
{
    public int Height { get; set; }
    public int Width { get; set; }
    public List<Barrier> barriers = new List<Barrier>{};
    public bool IsBlocked(int x, int y)
    {
     foreach (Barrier b in barriers)
     {
        if (b.X == x && b.Y == y)
        {
            return true;
        }
     }  
     return false; 
    }

    public void AddBarrier(int x, int y)
    {
        barriers.Add(new Barrier(x,y));
    }
}