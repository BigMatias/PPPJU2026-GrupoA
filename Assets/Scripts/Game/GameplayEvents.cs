using System;

public static class GameplayEvents
{
    public static event Action OnGameStateChanged;
    public static event Action<RoundWon> OnCardRoundResolved;
    public static event Action<bool> OnHandEnded;
    public static event Action<float, float, string> OnScoreChanged;
    public static event Action<float, float, float> OnScoreCalculated;
    public static event Action<int> OnMoneyChanged;
    public static event Action<int, float> OnMesaStarted;
    public static event Action<int, int, int> OnRunInfoChanged;
    public static event Action<GauchoDataSO> OnGauchoAdded;
    public static event Action<GauchoDataSO> OnGauchoSold;
    public static event Action<int> OnGauchoActivated;
    public static event Action OnRunWon;
    public static event Action OnRunLost;
    public static event Action<bool> OnPauseChanged;

    public static void RaiseGameStateChanged() => OnGameStateChanged?.Invoke();
    public static void RaiseCardRoundResolved(RoundWon result) => OnCardRoundResolved?.Invoke(result);
    public static void RaiseHandEnded(bool playerWon) => OnHandEnded?.Invoke(playerWon);
    public static void RaiseScoreChanged(float points, float mult, string bonus) => OnScoreChanged?.Invoke(points, mult, bonus);
    public static void RaiseScoreCalculated(float points, float mult, float total) => OnScoreCalculated?.Invoke(points, mult, total);
    public static void RaiseMoneyChanged(int money) => OnMoneyChanged?.Invoke(money);
    public static void RaiseMesaStarted(int pointsNeeded, float currentScore) => OnMesaStarted?.Invoke(pointsNeeded, currentScore);
    public static void RaiseRunInfoChanged(int mesa, int chico, int handsLeft) => OnRunInfoChanged?.Invoke(mesa, chico, handsLeft);
    public static void RaiseGauchoAdded(GauchoDataSO gaucho) => OnGauchoAdded?.Invoke(gaucho);
    public static void RaiseGauchoSold(GauchoDataSO gaucho) => OnGauchoSold?.Invoke(gaucho);
    public static void RaiseGauchoActivated(int slot) => OnGauchoActivated?.Invoke(slot);
    public static void RaiseRunWon() => OnRunWon?.Invoke();
    public static void RaiseRunLost() => OnRunLost?.Invoke();
    public static void RaisePauseChanged(bool isPaused) => OnPauseChanged?.Invoke(isPaused);
}
