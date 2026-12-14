using System.Collections;
using UnityEngine;

public class RoundManager : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private GameManager _gameManager;
    [SerializeField] private RunManager _runManager;
    [SerializeField] private ScoreManager _scoreManager;
    [SerializeField] private MoneySystem _moneySystem;
    [SerializeField] private ShopManager _shopManager;
    [SerializeField] private RunDataSO _runData;

    [Header("Timing")]
    [SerializeField] private float _nextHandDelay = 2f;

    [Header("Audio")]
    [SerializeField] private AudioClip _winGameSound;
    [SerializeField] private AudioClip _loseGameSound;

    public int CurrentChico { get; private set; }
    public int CurrentMesa { get; private set; }
    public int HandsPlayedThisMesa { get; private set; }

    private int HandsPerMesa => _runData.handsPerRound;
    private bool _runOver;

    private void OnEnable()
    {
        GameplayEvents.OnHandEnded += OnHandEnded;
    }

    private void OnDisable()
    {
        GameplayEvents.OnHandEnded -= OnHandEnded;
    }

    public void StartRun()
    {
        CurrentChico = 0;
        CurrentMesa = 0;
        StartMesa();
    }

    public void ContinueRun(SaveData data)
    {
        CurrentChico = data.chico;
        CurrentMesa = data.mesa;

        if (data.inShop)
        {
            NotifyRunInfo();
            OpenShop();
            return;
        }

        HandsPlayedThisMesa = data.handsPlayedThisMesa;
        _scoreManager.SetTotalScore(data.mesaScore);
        NotifyMesaStarted();
        _gameManager.StartNewHand();
    }

    public void WinRun()
    {
        _runOver = true;
        AudioEvents.RaiseStopMusic();
        AudioEvents.RaisePlaySFX(_winGameSound);
        GameplayEvents.RaiseRunWon();
    }

    public void LoseRun()
    {
        _runOver = true;
        AudioEvents.RaiseStopMusic();
        AudioEvents.RaisePlaySFX(_loseGameSound);
        GameplayEvents.RaiseRunLost();
    }

    private void StartMesa()
    {
        HandsPlayedThisMesa = 0;
        _scoreManager.ResetTotalScore();
        NotifyMesaStarted();
        _runManager.SaveRun(false);
        _gameManager.StartNewHand();
    }

    private void OnHandEnded(bool playerWon)
    {
        if (_runOver)
            return;

        _moneySystem.AddMoneyForWinningRound(HandsPerMesa - HandsPlayedThisMesa);
        HandsPlayedThisMesa++;
        NotifyRunInfo();

        if (_scoreManager.CurrentScore >= GetPointsNeededForCurrentMesa())
        {
            CurrentMesa++;
            if (CheckChicoWon())
                EndChico();
            else
                OpenShop();
        }
        else if (HandsPlayedThisMesa >= HandsPerMesa)
        {
            LoseRun();
        }
        else
        {
            _runManager.SaveRun(false);
            StartCoroutine(StartNextHandDelayed());
        }
    }

    private void EndChico()
    {
        CurrentChico++;
        if (CurrentChico >= _runData.chicosNeededToWin)
        {
            WinRun();
            return;
        }

        CurrentMesa = 0;
        OpenShop();
    }

    private void OpenShop()
    {
        _runManager.SaveRun(true);
        _shopManager.OpenShop(StartMesa);
    }

    private bool CheckChicoWon()
    {
        if (CurrentChico >= _runData.chicos.Length) return true;
        return CurrentMesa >= _runData.chicos[CurrentChico].pointsPerMesa.Length;
    }

    private int GetPointsNeededForCurrentMesa()
    {
        RunDataSO.ChicoData chico = _runData.chicos[Mathf.Min(CurrentChico, _runData.chicos.Length - 1)];
        return chico.pointsPerMesa[Mathf.Min(CurrentMesa, chico.pointsPerMesa.Length - 1)];
    }

    private void NotifyMesaStarted()
    {
        GameplayEvents.RaiseMesaStarted(GetPointsNeededForCurrentMesa(), _scoreManager.CurrentScore);
        NotifyRunInfo();
    }

    private void NotifyRunInfo()
    {
        GameplayEvents.RaiseRunInfoChanged(CurrentMesa + 1, CurrentChico + 1, HandsPerMesa - HandsPlayedThisMesa);
    }

    private IEnumerator StartNextHandDelayed()
    {
        yield return new WaitForSeconds(_nextHandDelay);
        _gameManager.StartNewHand();
    }
}
