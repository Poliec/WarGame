using WarGame.ConsoleApp;

namespace WarGame.Tests;

[TestClass]
public sealed class MatchStateTests
{
    // ---------- Цели раундов ----------

    [TestMethod]
    public void KillsNeeded_GrowsByRound()
    {
        MatchState match = new MatchState();
        Assert.AreEqual(1, match.KillsNeeded()); // раунд 1: одно убийство
        match.RegisterKill(true); // игрок берёт раунд 1
        Assert.AreEqual(2, match.KillsNeeded()); // раунд 2: два убийства
        match.RegisterKill(false); // враг берёт раунд 2 двумя убийствами
        match.RegisterKill(false);
        Assert.AreEqual(3, match.KillsNeeded()); // решающий раунд 3: три убийства
    }

    // ---------- Раунд 1: одно убийство ----------

    [TestMethod]
    public void FirstKill_WinsRoundOne()
    {
        MatchState match = new MatchState();
        KillResult result = match.RegisterKill(true);
        Assert.AreEqual(KillResult.PlayerRound, result);
        Assert.AreEqual(1, match.PlayerPoints);
        Assert.AreEqual(0, match.EnemyPoints);
        Assert.AreEqual(2, match.RoundNumber);
        Assert.AreEqual(0, match.PlayerKills); // убийства сброшены для нового раунда
    }

    // ---------- Раунд 2: два убийства ----------

    [TestMethod]
    public void RoundTwo_NeedsTwoKills()
    {
        MatchState match = new MatchState();
        match.RegisterKill(false); // враг берёт раунд 1

        KillResult first = match.RegisterKill(true); // 1:0 по убийствам в раунде - ещё не победа
        Assert.AreEqual(KillResult.Nothing, first);
        KillResult second = match.RegisterKill(true); // 2:0 - раунд за игроком
        Assert.AreEqual(KillResult.PlayerRound, second);
        Assert.AreEqual(1, match.PlayerPoints);
        Assert.AreEqual(1, match.EnemyPoints);
    }

    // ---------- Автопобеда 2:0 без третьего раунда ----------

    [TestMethod]
    public void WinRoundsOneAndTwo_MatchOverImmediately()
    {
        MatchState match = new MatchState();
        match.RegisterKill(true);   // раунд 1 за игроком (1 убийство)
        match.RegisterKill(true);   // раунд 2...
        KillResult result = match.RegisterKill(true); // ...второе убийство - раунд 2 за игроком

        Assert.AreEqual(KillResult.PlayerRound, result);
        Assert.AreEqual(2, match.PlayerPoints);
        Assert.IsTrue(match.IsMatchOver());
        Assert.IsTrue(match.PlayerWonMatch());
        Assert.AreEqual(2, match.RoundNumber); // третий раунд не начинался
    }

    // ---------- Третий решающий раунд ----------

    [TestMethod]
    public void SplitRounds_ThirdRoundDecidesMatch()
    {
        MatchState match = new MatchState();
        match.RegisterKill(true);  // раунд 1 за игроком
        match.RegisterKill(false); // раунд 2 за врагом (2 убийства)
        match.RegisterKill(false);

        Assert.AreEqual(1, match.PlayerPoints);
        Assert.AreEqual(1, match.EnemyPoints);
        Assert.IsFalse(match.IsMatchOver());
        Assert.AreEqual(3, match.RoundNumber);

        // враг делает 2 убийства в решающем раунде - раунд ещё не взят
        match.RegisterKill(false);
        KillResult before = match.RegisterKill(false);
        Assert.AreEqual(KillResult.Nothing, before);
        Assert.IsFalse(match.IsMatchOver());

        // третье убийство врага - раунд и матч за врагом
        KillResult last = match.RegisterKill(false);
        Assert.AreEqual(KillResult.EnemyRound, last);
        Assert.IsTrue(match.IsMatchOver());
        Assert.IsFalse(match.PlayerWonMatch());
    }

    // ---------- Пример из заявки: раунд 2, игрок 1 убийство, враг 2 - раунд врага ----------

    [TestMethod]
    public void ExampleFromSpec_EnemyWinsRoundTwoWithTwoKills()
    {
        MatchState match = new MatchState();
        Assert.AreEqual(KillResult.PlayerRound, match.RegisterKill(true)); // раунд 1 за игроком

        Assert.AreEqual(KillResult.Nothing, match.RegisterKill(true));  // игрок 1 убийство
        Assert.AreEqual(KillResult.Nothing, match.RegisterKill(false)); // враг 1 убийство
        Assert.AreEqual(KillResult.EnemyRound, match.RegisterKill(false)); // враг 2 убийства - раунд его

        Assert.AreEqual(1, match.PlayerPoints);
        Assert.AreEqual(1, match.EnemyPoints);

        // раунд 3: игрок 3 убийства против 2 вражеских - игрок выигрывает матч
        Assert.AreEqual(KillResult.Nothing, match.RegisterKill(true));
        Assert.AreEqual(KillResult.Nothing, match.RegisterKill(false));
        Assert.AreEqual(KillResult.Nothing, match.RegisterKill(true));
        Assert.AreEqual(KillResult.Nothing, match.RegisterKill(false));
        Assert.AreEqual(KillResult.PlayerRound, match.RegisterKill(true));

        Assert.IsTrue(match.IsMatchOver());
        Assert.IsTrue(match.PlayerWonMatch());
        Assert.AreEqual(2, match.PlayerPoints);
        Assert.AreEqual(1, match.EnemyPoints);
    }
}
