namespace WarGame.ConsoleApp
{
    public class Program
    {
        static void Main(string[] args)
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8;
            Console.WriteLine("Создание нового игрового поля");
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
            Console.ReadKey();
        }
    }
}