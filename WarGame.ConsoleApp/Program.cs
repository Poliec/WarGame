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
            BoardOutput ouyput = new BoardOutput();
            ouyput.Output(board);
            Console.ReadKey();
        }
    }
}