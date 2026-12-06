namespace WarGame.ConsoleApp;

public class Board
{
    public int Height { get; set; }
    public int Width { get; set; }
    public List<Barrier> barriers = new List<Barrier>{};
    public bool IsBlocked(int x, int y) //узнаем есть ли там преграда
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
    public Board(int x, int y)
    {
        Height = y;
        Width = x;
    }
    public bool IsInside(int x, int y) //проверка что преграда внутри поля
    {
        if (x >= 0 && x < Width && y >= 0 && y < Height)
        {
            return true;
        }
        return false;
    }

    public void AddBarrier(int x, int y)
    {
        barriers.Add(new Barrier(x,y));
    }

    public void GenerateBarriers(int count)
    {
        Random rnd = new Random();
        if (count < 0 || count > Width * Height)
        {
            Console.WriteLine("Ошибка!!! Число баррьеров должно быть не меньше 0 и не больше размеров поля!");
            return;
        }
        while (count != 0)
        {
            int rndX = rnd.Next(1, Width-1);
            int rndY = rnd.Next(1, Height-1);
            if (!IsBlocked(rndX, rndY))
            {
                AddBarrier(rndX, rndY);
                count--;
            }
        }
    }
}