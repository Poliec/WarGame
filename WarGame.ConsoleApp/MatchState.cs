namespace WarGame.ConsoleApp;

// Что произошло после убийства
public enum KillResult
{
    Nothing,      // просто убийство, раунд продолжается
    PlayerRound,  // игрок набрал нужное число убийств и взял раунд
    EnemyRound    // враг набрал нужное число убийств и взял раунд
}

// Счёт матча: бест-оф-3 раундов. За взятый раунд даётся 1 очко,
// для победы в матче нужно 2 очка. Цель по убийствам в раунде = номер раунда:
// раунд 1 - одно убийство, раунд 2 - два, раунд 3 - три.
// Взял первые два раунда - матч выигран, третий не играется.
public class MatchState
{
    public int PlayerPoints { get; set; }
    public int EnemyPoints { get; set; }
    public int RoundNumber { get; set; } = 1;
    public int PlayerKills { get; set; }
    public int EnemyKills { get; set; }

    public const int PointsToWin = 2;
    public const int MaxRounds = 3;

    public int KillsNeeded()
    {
        return RoundNumber;
    }

    public bool IsMatchOver()
    {
        return PlayerPoints >= PointsToWin || EnemyPoints >= PointsToWin;
    }

    public bool PlayerWonMatch()
    {
        return PlayerPoints >= PointsToWin;
    }

    // Регистрируем убийство. playerScored = true, если убил игрок.
    // Возвращает, взял ли кто-то раунд этим убийством.
    public KillResult RegisterKill(bool playerScored)
    {
        if (playerScored)
        {
            PlayerKills++;
            if (PlayerKills >= KillsNeeded())
            {
                PlayerPoints++;
                StartNextRound();
                return KillResult.PlayerRound;
            }
        }
        else
        {
            EnemyKills++;
            if (EnemyKills >= KillsNeeded())
            {
                EnemyPoints++;
                StartNextRound();
                return KillResult.EnemyRound;
            }
        }
        return KillResult.Nothing;
    }

    // Сброс убийств и переход к следующему раунду
    private void StartNextRound()
    {
        PlayerKills = 0;
        EnemyKills = 0;
        if (!IsMatchOver() && RoundNumber < MaxRounds)
        {
            RoundNumber++;
        }
    }
}
