using System.Text.Json;

namespace WarGame.ConsoleApp;

// Данные одной фигуры для сохранения (только то, что нельзя вычислить заново)
public class FigureSaveData
{
    public Race Race { get; set; }
    public int X { get; set; }
    public int Y { get; set; }
    public bool IsPlayer { get; set; }
    public int HP { get; set; }
    public bool AttackBuff { get; set; }
    public bool ArmorBuff { get; set; }
}

// Весь снимок игры: размеры поля, преграды, фигуры, подборки и счёт матча
public class GameSaveData
{
    public int Width { get; set; }
    public int Height { get; set; }
    public List<Barrier> Barriers { get; set; } = new List<Barrier>();
    public List<FigureSaveData> Figures { get; set; } = new List<FigureSaveData>();
    public List<Pickup> Pickups { get; set; } = new List<Pickup>();
    public int PlayerPoints { get; set; }
    public int EnemyPoints { get; set; }
    public int RoundNumber { get; set; }
    public int PlayerKills { get; set; }
    public int EnemyKills { get; set; }
}

public static class SaveManager
{
    private static readonly JsonSerializerOptions options = new JsonSerializerOptions { WriteIndented = true };

    // Сохраняем текущее состояние игры в JSON-файл
    public static void Save(string path, Board board, List<Figure> figures, List<Pickup> pickups, MatchState match)
    {
        GameSaveData data = new GameSaveData
        {
            Width = board.Width,
            Height = board.Height,
            Barriers = new List<Barrier>(board.barriers),
            Figures = figures.Select(f => new FigureSaveData
            {
                Race = f.Race,
                X = f.X,
                Y = f.Y,
                IsPlayer = f.IsPlayer,
                HP = f.HP,
                AttackBuff = f.AttackBuff,
                ArmorBuff = f.ArmorBuff
            }).ToList(),
            Pickups = new List<Pickup>(pickups),
            PlayerPoints = match.PlayerPoints,
            EnemyPoints = match.EnemyPoints,
            RoundNumber = match.RoundNumber,
            PlayerKills = match.PlayerKills,
            EnemyKills = match.EnemyKills
        };
        string json = JsonSerializer.Serialize(data, options);
        File.WriteAllText(path, json);
    }

    // Загружаем игру из JSON-файла. Возвращает null, если файла нет или он битый
    public static (Board board, List<Figure> figures, List<Pickup> pickups, MatchState match)? Load(string path)
    {
        if (!File.Exists(path))
        {
            return null;
        }
        try
        {
            string json = File.ReadAllText(path);
            GameSaveData? data = JsonSerializer.Deserialize<GameSaveData>(json);
            if (data == null)
            {
                return null;
            }
            Board board = new Board(data.Width, data.Height);
            board.barriers = data.Barriers ?? new List<Barrier>();

            List<Figure> figures = new List<Figure>();
            foreach (FigureSaveData f in data.Figures)
            {
                Figure figure = new Figure(f.Race, f.X, f.Y, f.IsPlayer);
                figure.HP = f.HP; // HP и усиления восстанавливаем отдельно, статы задаёт конструктор
                figure.AttackBuff = f.AttackBuff;
                figure.ArmorBuff = f.ArmorBuff;
                figures.Add(figure);
            }

            MatchState match = new MatchState
            {
                PlayerPoints = data.PlayerPoints,
                EnemyPoints = data.EnemyPoints,
                RoundNumber = data.RoundNumber < 1 ? 1 : data.RoundNumber,
                PlayerKills = data.PlayerKills,
                EnemyKills = data.EnemyKills
            };

            return (board, figures, data.Pickups ?? new List<Pickup>(), match);
        }
        catch (JsonException)
        {
            return null; // файл поврежден - не роняем игру
        }
    }
}
