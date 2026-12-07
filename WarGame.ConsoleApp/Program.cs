namespace WarGame.ConsoleApp
{
    public class Program
    {
        const string SaveFile = "savegame.json";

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

            Figure selected = figures[0];

            BoardOutput ouyput = new BoardOutput();
            Game games = new Game();
            string message = "";
            while(true)
            {
                ouyput.Output(board, figures);
                Console.Write(message);
                int dx = 0;
                int dy = 0;
                ConsoleKey key = Console.ReadKey(true).Key;
                if (key == ConsoleKey.Escape)
                {
                    break;
                }
                switch (key)
                {
                    case ConsoleKey.W: case ConsoleKey.UpArrow:
                        dx = 0;
                        dy = -1;
                        break;
                    case ConsoleKey.A: case ConsoleKey.LeftArrow:
                        dx = -1;
                        dy = 0;
                        break;
                    case ConsoleKey.S: case ConsoleKey.DownArrow:
                        dx = 0;
                        dy = + 1;
                        break;
                    case ConsoleKey.D: case ConsoleKey.RightArrow:
                        dx = +1;
                        dy = 0;
                        break;
                    case ConsoleKey.Spacebar:
                        bool attacked = games.TryAttack(board, figures, selected);
                        if (attacked == false)
                        {
                            message = "Никого в зоне атаки";
                        }
                        else {message = "Атака!";
                        games.ComputerMove(board, figures);}
                        continue;
                    case ConsoleKey.D1:
                        selected = figures[0];
                        message = "Выбрана синяя фигура";
                        Console.Write(message);
                        continue;
                    case ConsoleKey.D2:
                        selected = figures[1];
                        message = "Выбрана зеленая фигура";
                        Console.Write(message);
                        continue;
                    case ConsoleKey.D3:
                        selected = figures[2];
                        message = "Выбрана розовая фигура";
                        Console.Write(message);
                        continue;
                    case ConsoleKey.F5: //сохранение игры в JSON
                        SaveManager.Save(SaveFile, board, figures);
                        message = "Игра сохранена";
                        Console.Write(message);
                        continue;
                    case ConsoleKey.F9: //загрузка игры из JSON
                        var loaded = SaveManager.Load(SaveFile);
                        if (loaded != null)
                        {
                            board = loaded.Value.board;
                            figures = loaded.Value.figures;
                            if (figures.Count > 0)
                            {
                                selected = figures[0];
                            }
                            message = "Игра загружена";
                        }
                        else message = "Сохранение не найдено";
                        Console.Write(message);
                        continue;
                    default: 
                        message = "Упс Вы нажали не ту кнопку";
                        Console.Write(message); 
                        continue;
                }
                bool moved = games.TryMove(board, figures, selected, dx, dy);
                if (moved == false)
                {
                    message = "Туда нельзя!";
                }
                else {message = "";
                games.ComputerMove(board, figures);}
            }
        }
    }
}
