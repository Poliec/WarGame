using WarGame.ConsoleApp;

namespace WarGame.Tests;

[TestClass]
public sealed class SaveManagerTests
{
    private string tempFile = "";

    [TestInitialize]
    public void Setup()
    {
        // каждый тест пишет в свой временный файл
        tempFile = Path.Combine(Path.GetTempPath(), $"wargame_test_{Guid.NewGuid()}.json");
    }

    [TestCleanup]
    public void Cleanup()
    {
        if (File.Exists(tempFile))
        {
            File.Delete(tempFile);
        }
    }

    [TestMethod]
    public void SaveAndLoad_RoundTrip_RestoresEverything()
    {
        Board board = new Board(22, 15);
        board.AddBarrier(5, 5);
        board.AddBarrier(10, 3);
        List<Figure> figures = new List<Figure>
        {
            new Figure(FigureType.Blue, 0, 3, true),
            new Figure(FigureType.Magenta, 21, 8, false)
        };
        figures[0].HP = 35; // подбитая фигура - проверяем, что HP сохраняется

        SaveManager.Save(tempFile, board, figures);
        var loaded = SaveManager.Load(tempFile);

        Assert.IsNotNull(loaded);
        Assert.AreEqual(22, loaded.Value.board.Width);
        Assert.AreEqual(15, loaded.Value.board.Height);
        Assert.HasCount(2, loaded.Value.board.barriers);
        Assert.IsTrue(loaded.Value.board.IsBlocked(5, 5));
        Assert.IsTrue(loaded.Value.board.IsBlocked(10, 3));

        Assert.HasCount(2, loaded.Value.figures);
        Figure blue = loaded.Value.figures[0];
        Assert.AreEqual(FigureType.Blue, blue.Type);
        Assert.AreEqual(0, blue.X);
        Assert.AreEqual(3, blue.Y);
        Assert.IsTrue(blue.IsPlayer);
        Assert.AreEqual(35, blue.HP);

        Figure enemy = loaded.Value.figures[1];
        Assert.AreEqual(FigureType.Magenta, enemy.Type);
        Assert.IsFalse(enemy.IsPlayer);
        Assert.AreEqual(80, enemy.HP); // статы по умолчанию из конструктора
    }

    [TestMethod]
    public void Load_MissingFile_ReturnsNull()
    {
        var loaded = SaveManager.Load(Path.Combine(Path.GetTempPath(), $"wargame_no_such_file_{Guid.NewGuid()}.json"));
        Assert.IsNull(loaded);
    }

    [TestMethod]
    public void Load_BrokenJson_ReturnsNull()
    {
        File.WriteAllText(tempFile, "{ это вообще не json !!!");
        var loaded = SaveManager.Load(tempFile);
        Assert.IsNull(loaded);
    }
}
