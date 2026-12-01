namespace WarGame.ConsoleApp;

public class BoardOutput
{
    public void Output(Board board)
    {
        Console.Clear();
        for (int x = 0; x < board.Width; x++)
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
        for (int y = 0; y < board.Height; y++)
        {
            if (y < 10)
            {
                Console.Write(" " + y);
            }
            else Console.Write(y);
            for (int x = 0; x < board.Width; x++)
            {
                if (board.IsBlocked(x,y))
                {
                    Console.BackgroundColor = ConsoleColor.Red;
                    Console.Write("   ");
                    Console.ResetColor();
                }
                else Console.Write("   ");
            }
            Console.WriteLine();
        }
        
    }
}