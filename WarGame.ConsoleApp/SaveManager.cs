using System.Text.Json;

namespace WarGame.ConsoleApp;

// Данные одной фигуры для сохранения (только то, что нельзя вычислить заново)
public class FigureSaveData
{
    public FigureType Type { get; set; }
    public int X { get; set; }
    public int Y { get; set; }
    public bool IsPlayer { get; set; }
    public int HP { get; set; }
}

// Весь снимок игры: размеры поля, преграды и фигуры
public class GameSaveData
{
    public int Width { get; set; }
    public int Height { get; set; }
    public List<Barrier> Barriers { get; set; } = new List<Barrier>();
    public List<FigureSaveData> Figures { get; set; } = new List<FigureSaveData>();
}

public static class SaveManager
{
    private static readonly JsonSerializerOptions options = new JsonSerializerOptions { WriteIndented = true };

    // Сохраняем текущее состояние игры в JSON-файл
    public static void Save(string path, Board board, List<Figure> figures)
    {
        GameSaveData data = new GameSaveData
        {
            Width = board.Width,
            Height = board.Height,
            Barriers = new List<Barrier>(board.barriers),
            Figures = figures.Select(f => new FigureSaveData
            {
                Type = f.Type,
                X = f.X,
                Y = f.Y,
                IsPlayer = f.IsPlayer,
                HP = f.HP
            }).ToList()
        };
        string json = JsonSerializer.Serialize(data, options);
        File.WriteAllText(path, json);
    }

    // Загружаем игру из JSON-файла. Возвращает null, если файла нет или он битый
    public static (Board board, List<Figure> figures)? Load(string path)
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
                Figure figure = new Figure(f.Type, f.X, f.Y, f.IsPlayer);
                figure.HP = f.HP; // HP восстанавливаем отдельно, остальные статы задаёт конструктор
                figures.Add(figure);
            }
            return (board, figures);
        }
        catch (JsonException)
        {
            return null; // файл поврежден - не роняем игру
        }
    }
}
