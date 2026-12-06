namespace WarGame.ConsoleApp;

public class BoardOutput
{
    public void Output(Board board, List<Figure> figures)
    {
        Console.Clear();
        Console.WriteLine("Создание новой игры");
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
                    Console.ForegroundColor = f.Color; //вывод фигур по краям поля
                    if (f.IsPlayer)
                    {
                        Console.Write(" " + f.Symbol + " ");
                    }
                    else Console.Write("[" + f.Symbol + "]");
                    Console.ResetColor();
                }
                else
                {
                    if (board.IsBlocked(x, y)) //преграда = кррасный прямоугольник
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
}