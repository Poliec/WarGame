using System.Security.Cryptography.X509Certificates;

namespace WarGame.ConsoleApp
{
    public class Program
    {
        static void Main(string[] args)
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8;
            Console.WriteLine("Создание нового игрового поля");
            Board board = new Board(22,15);
            board.AddBarrier(3,4);
            board.AddBarrier(0,0);
            board.AddBarrier(10,6);
            board.AddBarrier(22,10);
            BoardOutput ouyput = new BoardOutput();
            ouyput.Output(board);
            Console.ReadKey();
        }
    }
}