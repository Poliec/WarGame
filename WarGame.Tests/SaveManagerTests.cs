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
            new Figure(Race.Ork, 0, 3, true),
            new Figure(Race.Tau, 21, 8, false)
        };
        figures[0].HP = 35; // подбитая фигура - проверяем, что HP сохраняется
        figures[0].AttackBuff = true; // и усиления тоже
        figures[1].ArmorBuff = true;

        List<Pickup> pickups = new List<Pickup>
        {
            new Pickup(PickupType.Heal, 3, 3),
            new Pickup(PickupType.AttackBoost, 7, 7)
        };

        MatchState match = new MatchState
        {
            PlayerPoints = 1,
            EnemyPoints = 0,
            RoundNumber = 2,
            PlayerKills = 1,
            EnemyKills = 0
        };

        SaveManager.Save(tempFile, board, figures, pickups, match);
        var loaded = SaveManager.Load(tempFile);

        Assert.IsNotNull(loaded);
        Assert.AreEqual(22, loaded.Value.board.Width);
        Assert.AreEqual(15, loaded.Value.board.Height);
        Assert.HasCount(2, loaded.Value.board.barriers);
        Assert.IsTrue(loaded.Value.board.IsBlocked(5, 5));
        Assert.IsTrue(loaded.Value.board.IsBlocked(10, 3));

        Assert.HasCount(2, loaded.Value.figures);
        Figure ork = loaded.Value.figures[0];
        Assert.AreEqual(Race.Ork, ork.Race);
        Assert.AreEqual(0, ork.X);
        Assert.AreEqual(3, ork.Y);
        Assert.IsTrue(ork.IsPlayer);
        Assert.AreEqual(35, ork.HP);
        Assert.IsTrue(ork.AttackBuff);
        Assert.IsFalse(ork.ArmorBuff);

        Figure enemy = loaded.Value.figures[1];
        Assert.AreEqual(Race.Tau, enemy.Race);
        Assert.IsFalse(enemy.IsPlayer);
        Assert.AreEqual(100, enemy.HP); // статы по умолчанию из конструктора
        Assert.IsTrue(enemy.ArmorBuff);
        Assert.AreEqual(4, enemy.Range); // дальность тау сохраняется из конструктора

        Assert.HasCount(2, loaded.Value.pickups);
        Assert.AreEqual(PickupType.Heal, loaded.Value.pickups[0].Type);
        Assert.AreEqual(3, loaded.Value.pickups[0].X);

        Assert.AreEqual(1, loaded.Value.match.PlayerPoints);
        Assert.AreEqual(0, loaded.Value.match.EnemyPoints);
        Assert.AreEqual(2, loaded.Value.match.RoundNumber);
        Assert.AreEqual(1, loaded.Value.match.PlayerKills);
        Assert.AreEqual(0, loaded.Value.match.EnemyKills);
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
