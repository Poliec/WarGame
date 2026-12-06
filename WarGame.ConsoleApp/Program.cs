namespace WarGame.ConsoleApp
{
    public class Program
    {
        static void Main(string[] args)
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8;
            Board board = new Board(22,15);
            board.GenerateBarriers(17);

            List<Figure> figures = new List<Figure>{};
            figures.Add(new Figure(FigureType.Blue, 0, 3, true));
            figures.Add(new Figure(FigureType.Green, 0, 5, true));
            figures.Add(new Figure(FigureType.Magenta, 0, 10, true));

            figures.Add(new Figure(FigureType.Green, board.Width - 1, 5, false));
            figures.Add(new Figure(FigureType.Magenta, board.Width - 1, 13, false));
            figures.Add(new Figure(FigureType.Blue, board.Width - 1, 8, false));

            BoardOutput ouyput = new BoardOutput();
            ouyput.Output(board, figures);
            int dx = 0;
            int dy = 0;
            ConsoleKey key = Console.ReadKey(true).Key;
            switch (key)
            {
                case ConsoleKey.W: case ConsoleKey.UpArrow:
                    dx += 0;
                    dy -= 1;
                    break;
                case ConsoleKey.A: case ConsoleKey.LeftArrow:
                    dx -=1;
                    dy += 0;
                    break;
                case ConsoleKey.S: case ConsoleKey.DownArrow:
                    dx += 0;
                    dy += 1;
                    break;
                case ConsoleKey.D: case ConsoleKey.RightArrow:
                    dx += 1;
                    dy += 0;
                    break;
            }
            Game games = new Game();
            bool moved = games.TryMove(board, figures, figures[0], dx, dy);
            if (moved == false)
            {
                Console.Write("Туда нельзя!");
            }
            ouyput.Output(board, figures);
            Console.ReadKey();
        }
    }
}