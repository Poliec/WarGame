using WarGame.ConsoleApp;

namespace WarGame.Tests;

[TestClass]
public sealed class CombatTests
{
    // ---------- Атака ----------

    [TestMethod]
    public void TryAttack_EnemyInRangeOnSameLine_Hits()
    {
        Board board = new Board(10, 8);
        Figure player = new Figure(Race.Human, 2, 4, true);
        Figure enemy = new Figure(Race.Ork, 4, 4, false); // на одной строке, дистанция 2
        List<Figure> figures = new List<Figure> { player, enemy };
        Game game = new Game();

        Figure? hit = game.TryAttack(board, figures, player);

        Assert.IsNotNull(hit);
        Assert.AreEqual(100 - player.Damage, enemy.HP); // чистый урон без кубиков
    }

    [TestMethod]
    public void TryAttack_EnemyTooFar_Misses()
    {
        Board board = new Board(10, 8);
        Figure player = new Figure(Race.Human, 0, 4, true); // Range = 2
        Figure enemy = new Figure(Race.Ork, 5, 4, false); // дистанция 5
        List<Figure> figures = new List<Figure> { player, enemy };
        Game game = new Game();

        Figure? hit = game.TryAttack(board, figures, player);

        Assert.IsNull(hit);
        Assert.AreEqual(100, enemy.HP);
    }

    [TestMethod]
    public void TryAttack_EnemyNotOnSameLine_Misses()
    {
        Board board = new Board(10, 8);
        Figure player = new Figure(Race.Human, 2, 2, true);
        Figure enemy = new Figure(Race.Ork, 4, 5, false); // по диагонали, ни строка ни столбец
        List<Figure> figures = new List<Figure> { player, enemy };
        Game game = new Game();

        Figure? hit = game.TryAttack(board, figures, player);

        Assert.IsNull(hit);
    }

    [TestMethod]
    public void TryAttack_BarrierBetween_Misses()
    {
        Board board = new Board(10, 8);
        board.AddBarrier(3, 4); // преграда строго между атакующим и целью
        Figure player = new Figure(Race.Tau, 1, 4, true);
        Figure enemy = new Figure(Race.Ork, 5, 4, false); // дистанция 4, у тау Range = 4
        List<Figure> figures = new List<Figure> { player, enemy };
        Game game = new Game();

        Figure? hit = game.TryAttack(board, figures, player);

        Assert.IsNull(hit); // сквозь преграду стрелять нельзя
        Assert.AreEqual(100, enemy.HP);
    }

    [TestMethod]
    public void TryAttack_DeadEnemy_Ignored()
    {
        Board board = new Board(10, 8);
        Figure player = new Figure(Race.Human, 2, 4, true);
        Figure enemy = new Figure(Race.Ork, 4, 4, false);
        enemy.HP = 0;
        List<Figure> figures = new List<Figure> { player, enemy };
        Game game = new Game();

        Figure? hit = game.TryAttack(board, figures, player);

        Assert.IsNull(hit);
    }

    // ---------- Усиления ----------

    [TestMethod]
    public void AttackBuff_IncreasesDamageBy50Percent()
    {
        Figure f = new Figure(Race.Human, 0, 0, true); // урон 20
        Assert.AreEqual(20, f.EffectiveDamage());
        f.AttackBuff = true;
        Assert.AreEqual(30, f.EffectiveDamage()); // +50%
    }

    [TestMethod]
    public void ArmorBuff_HalvesIncomingDamage()
    {
        Figure f = new Figure(Race.Ork, 0, 0, false);
        f.ArmorBuff = true;
        f.ReceiveAttack(20);
        Assert.AreEqual(90, f.HP); // 20 / 2 = 10 урона
    }

    [TestMethod]
    public void ArmorPercent_ReflectsBuff()
    {
        Figure f = new Figure(Race.Human, 0, 0, true);
        Assert.AreEqual(0, f.ArmorPercent()); // без усиления брони нет
        f.ArmorBuff = true;
        Assert.AreEqual(50, f.ArmorPercent()); // розовая подборка: +50% к броне
    }

    // ---------- Хилка ----------

    [TestMethod]
    public void HealPickup_Restores50ButNotAboveMax()
    {
        Figure f = new Figure(Race.Human, 0, 0, true);
        f.HP = 70;
        Pickup heal = new Pickup(PickupType.Heal, 0, 0);
        heal.Apply(f);
        Assert.AreEqual(100, f.HP); // 70 + 50 = 120, но обрезано до MaxHP
    }

    [TestMethod]
    public void BuffPickups_SetFlags()
    {
        Figure f = new Figure(Race.Human, 0, 0, true);
        new Pickup(PickupType.AttackBoost, 0, 0).Apply(f);
        new Pickup(PickupType.ArmorBoost, 0, 0).Apply(f);
        Assert.IsTrue(f.AttackBuff);
        Assert.IsTrue(f.ArmorBuff);
    }

    // ---------- Пассивки ----------

    [TestMethod]
    public void OrkRegen_Restores5PercentOfMaxHp()
    {
        Figure ork = new Figure(Race.Ork, 0, 0, true);
        ork.HP = 50;
        ork.Regenerate();
        Assert.AreEqual(55, ork.HP); // 5% от 100 = 5
    }

    [TestMethod]
    public void Regen_DoesNothingForOtherRaces()
    {
        Figure human = new Figure(Race.Human, 0, 0, true);
        human.HP = 50;
        human.Regenerate();
        Assert.AreEqual(50, human.HP);
    }

    [TestMethod]
    public void Respawn_RestoresHpAndClearsBuffs()
    {
        Figure f = new Figure(Race.Ork, 0, 0, true);
        f.HP = 10;
        f.AttackBuff = true;
        f.ArmorBuff = true;
        f.Respawn();
        Assert.AreEqual(100, f.HP);
        Assert.IsFalse(f.AttackBuff);
        Assert.IsFalse(f.ArmorBuff);
    }

    // ---------- Движение со скоростью ----------

    [TestMethod]
    public void TryMoveSteps_HumanMovesTwoCells()
    {
        Board board = new Board(10, 8);
        Figure human = new Figure(Race.Human, 0, 4, true);
        Figure enemy = new Figure(Race.Ork, 9, 4, false);
        List<Figure> figures = new List<Figure> { human, enemy };
        Game game = new Game();

        int steps = game.TryMoveSteps(board, figures, human, 1, 0, human.Speed);

        Assert.AreEqual(2, steps);
        Assert.AreEqual(2, human.X); // человек прошёл 2 клетки за ход
    }

    [TestMethod]
    public void TryMoveSteps_StopsAtBarrier()
    {
        Board board = new Board(10, 8);
        board.AddBarrier(1, 4); // первая же клетка заблокирована
        Figure human = new Figure(Race.Human, 0, 4, true);
        Figure enemy = new Figure(Race.Ork, 9, 4, false);
        List<Figure> figures = new List<Figure> { human, enemy };
        Game game = new Game();

        int steps = game.TryMoveSteps(board, figures, human, 1, 0, human.Speed);

        Assert.AreEqual(0, steps);
        Assert.AreEqual(0, human.X);
    }

    // ---------- Подборки ----------

    [TestMethod]
    public void TryCollectPickup_AppliesAndRemoves()
    {
        Figure f = new Figure(Race.Human, 3, 3, true);
        f.HP = 20;
        List<Pickup> pickups = new List<Pickup> { new Pickup(PickupType.Heal, 3, 3) };
        Game game = new Game();

        bool collected = game.TryCollectPickup(pickups, f);

        Assert.IsTrue(collected);
        Assert.AreEqual(70, f.HP);
        Assert.IsEmpty(pickups);
    }
}
