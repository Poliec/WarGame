namespace WarGame.ConsoleApp
{
    // Чем закончился матч
    public enum MatchResult
    {
        Exit,      // выход из игры совсем (Esc)
        Surrender, // сдаться и вернуться в меню выбора героя (Q)
        Restart    // начать матч заново с теми же героями (R)
    }

    public class Program
    {
        const string SaveFile = "savegame.json";

        static void Main(string[] args)
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8;
            Random rnd = new Random();
            while (true)
            {
                Race playerRace = ChooseRace(); // меню выбора героя
                Race enemyRace = (Race)rnd.Next(0, 3); // компьютеру раса достаётся случайная

                MatchResult result = RunMatch(playerRace, enemyRace);
                // матч заново: перезапускаем с теми же героями, пока игрок жмёт R
                while (result == MatchResult.Restart)
                {
                    result = RunMatch(playerRace, enemyRace);
                }
                if (result == MatchResult.Exit)
                {
                    break;
                }
                // Surrender - сдаться и вернуться в меню выбора героя
            }
        }

        // Меню выбора расы перед началом матча
        static Race ChooseRace()
        {
            while (true)
            {
                Console.Clear();
                Console.WriteLine("ВЫБОР ПЕРСОНАЖА:");
                Console.WriteLine();
                Console.WriteLine("1 - Человек  (пассивка: быстрое передвижение, 2 клетки за ход)");
                Console.WriteLine("2 - Орк      (пассивка: восстановление 5% HP после каждого действия)");
                Console.WriteLine("3 - Тау      (пассивка: повышенная дальность атаки)");
                Console.WriteLine();
                Console.Write("Нажми 1, 2 или 3: ");
                ConsoleKey key = Console.ReadKey(true).Key;
                switch (key)
                {
                    case ConsoleKey.D1: return Race.Human;
                    case ConsoleKey.D2: return Race.Ork;
                    case ConsoleKey.D3: return Race.Tau;
                }
            }
        }

        // Один матч: до трёх раундов
        static MatchResult RunMatch(Race playerRace, Race enemyRace)
        {
            Board board = new Board(22, 15);
            board.GenerateBarriers(17);

            int playerStartX = 0;
            int playerStartY = board.Height / 2;
            int enemyStartX = board.Width - 1;
            int enemyStartY = board.Height / 2;

            Figure player = new Figure(playerRace, playerStartX, playerStartY, true);
            Figure enemy = new Figure(enemyRace, enemyStartX, enemyStartY, false);
            List<Figure> figures = new List<Figure> { player, enemy };
            List<Pickup> pickups = new List<Pickup>();
            MatchState match = new MatchState();

            BoardOutput output = new BoardOutput();
            Game games = new Game();
            string message = "WASD - движение, Пробел - атака, Q - сдаться, R - матч заново, F5 - сохранить, F9 - загрузить, Esc - выход";

            while (true)
            {
                output.Output(board, figures, pickups, match, player, enemy);
                Console.WriteLine(message);
                message = "";

                if (match.IsMatchOver()) // матч закончен
                {
                    if (match.PlayerWonMatch())
                    {
                        Console.WriteLine("ПОБЕДА! Матч за тобой.");
                    }
                    else Console.WriteLine("ПОРАЖЕНИЕ. Матч за врагом.");
                    Console.WriteLine("R - матч заново, Q - меню выбора героя, Esc - выход");
                    ConsoleKey k = Console.ReadKey(true).Key;
                    if (k == ConsoleKey.R) return MatchResult.Restart;
                    if (k == ConsoleKey.Q) return MatchResult.Surrender;
                    if (k == ConsoleKey.Escape) return MatchResult.Exit;
                    continue;
                }

                int dx = 0;
                int dy = 0;
                ConsoleKey key = Console.ReadKey(true).Key;
                bool acted = false; // игрок совершил действие -> компьютер отвечает ходом
                switch (key)
                {
                    case ConsoleKey.Escape:
                        return MatchResult.Exit;
                    case ConsoleKey.Q: // сдаться и выйти в меню выбора героя
                        return MatchResult.Surrender;
                    case ConsoleKey.R: // начать матч заново с теми же героями
                        return MatchResult.Restart;
                    case ConsoleKey.W: case ConsoleKey.UpArrow:
                        dx = 0; dy = -1; break;
                    case ConsoleKey.A: case ConsoleKey.LeftArrow:
                        dx = -1; dy = 0; break;
                    case ConsoleKey.S: case ConsoleKey.DownArrow:
                        dx = 0; dy = +1; break;
                    case ConsoleKey.D: case ConsoleKey.RightArrow:
                        dx = +1; dy = 0; break;
                    case ConsoleKey.Spacebar: // активная способность - атака
                        Figure? target = games.TryAttack(board, figures, player);
                        if (target == null)
                        {
                            message = "Никого в зоне атаки (враг должен быть на одной линии и без преграды между вами)";
                        }
                        else
                        {
                            acted = true;
                            message = $"Атака! У врага осталось {target.HP} HP";
                            player.Regenerate(); // пассивка орка срабатывает и после атаки
                            if (!target.IsAlive())
                            {
                                HandleDeath(true, board, figures, pickups, match, player, enemy,
                                    playerStartX, playerStartY, enemyStartX, enemyStartY, output);
                            }
                            AfterPlayerAction(); // компьютер отвечает и на атаку тоже
                        }
                        continue;
                    case ConsoleKey.F5: //сохранение игры в JSON
                        SaveManager.Save(SaveFile, board, figures, pickups, match);
                        message = "Игра сохранена";
                        continue;
                    case ConsoleKey.F9: //загрузка игры из JSON
                        var loaded = SaveManager.Load(SaveFile);
                        if (loaded != null)
                        {
                            board = loaded.Value.board;
                            figures = loaded.Value.figures;
                            pickups = loaded.Value.pickups;
                            match = loaded.Value.match;
                            player = figures.Find(f => f.IsPlayer)!;
                            enemy = figures.Find(f => !f.IsPlayer)!;
                            message = "Игра загружена";
                        }
                        else message = "Сохранение не найдено";
                        continue;
                    default:
                        message = "Упс! Вы нажали не ту кнопку";
                        continue;
                }

                // Движение: человек проходит 2 клетки за ход, остальные 1
                int steps = games.TryMoveSteps(board, figures, player, dx, dy, player.Speed);
                if (steps == 0)
                {
                    message = "Туда нельзя!";
                    continue;
                }
                acted = true;

                // Подбор подборки, если наступил на кружок
                if (games.TryCollectPickup(pickups, player))
                {
                    message = "Подобрал усиление с поля!";
                }

                // Пассивка орка: регенерация после своего действия
                int hpBefore = player.HP;
                player.Regenerate();
                if (player.HP > hpBefore && message == "")
                {
                    message = $"Орк восстановил HP: {player.HP}/{player.MaxHP}";
                }

                if (acted)
                {
                    AfterPlayerAction();
                }
            }

            // Общая логика после действия игрока: ответный ход компьютера
            // (движение, подборки, атака) и случайное появление новой подборки
            void AfterPlayerAction()
            {
                Figure? hitByEnemy = games.ComputerTurn(board, figures, pickups);
                if (hitByEnemy != null && !hitByEnemy.IsAlive()) // компьютер убил игрока
                {
                    HandleDeath(false, board, figures, pickups, match, player, enemy,
                        playerStartX, playerStartY, enemyStartX, enemyStartY, output);
                }

                // Подборки появляются в случайном месте в случайный момент
                games.SpawnRandomPickup(board, figures, pickups);
            }
        }

        // Кто-то умер: считаем убийство, возрождаем обоих на стартовые точки, отсчёт 3-2-1
        static void HandleDeath(bool playerScored, Board board, List<Figure> figures, List<Pickup> pickups,
            MatchState match, Figure player, Figure enemy,
            int playerStartX, int playerStartY, int enemyStartX, int enemyStartY, BoardOutput output)
        {
            KillResult result = match.RegisterKill(playerScored);

            player.Respawn();
            enemy.Respawn();
            player.X = playerStartX; player.Y = playerStartY;
            enemy.X = enemyStartX; enemy.Y = enemyStartY;

            output.Output(board, figures, pickups, match, player, enemy);
            if (playerScored)
            {
                Console.WriteLine("Враг повержен!");
            }
            else Console.WriteLine("Тебя убили...");

            if (result == KillResult.PlayerRound)
            {
                Console.WriteLine($"Раунд за тобой! Счёт матча {match.PlayerPoints}:{match.EnemyPoints}");
            }
            else if (result == KillResult.EnemyRound)
            {
                Console.WriteLine($"Раунд за врагом! Счёт матча {match.PlayerPoints}:{match.EnemyPoints}");
            }

            if (!match.IsMatchOver())
            {
                // на счёт три можно двигаться
                for (int i = 3; i >= 1; i--)
                {
                    Console.WriteLine($"Продолжаем через {i}...");
                    Thread.Sleep(700);
                }
            }
            else
            {
                Console.WriteLine("Нажми любую клавишу...");
                Thread.Sleep(1000);
            }
        }
    }
}
