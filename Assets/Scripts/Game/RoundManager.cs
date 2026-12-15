using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class RoundManager : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private GameManager _gameManager;
    [SerializeField] private RunManager _runManager;
    [SerializeField] private ScoreManager _scoreManager;
    [SerializeField] private MoneySystem _moneySystem;
    [SerializeField] private ShopManager _shopManager;
    [SerializeField] private UiPoints _uiPoints;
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

    public void ContinueRun(SaveData data, List<GauchoDataSO> gauchoOffers, List<CardDataSO> cardOffers)
    {
        CurrentChico = data.chico;
        CurrentMesa = data.mesa;

        if (data.inShop)
        {
            NotifyRunInfo();
            _shopManager.OpenSavedShop(StartMesa, gauchoOffers, cardOffers);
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

        StartCoroutine(FinishHand());
    }

    private IEnumerator FinishHand()
    {
        while (_uiPoints.IsPlaying)
            yield return null;

        if (_runOver)
            yield break;

        HandsPlayedThisMesa++;
        NotifyRunInfo();

        if (_scoreManager.CurrentScore >= GetPointsNeededForCurrentMesa())
        {
            int handsLeft = HandsPerMesa - HandsPlayedThisMesa;
            CurrentMesa++;
            bool chicoWon = CheckChicoWon();
            string reward = _moneySystem.AddMesaReward(handsLeft, chicoWon);

            if (chicoWon)
                EndChico(reward);
            else
                OpenShop(reward);
        }
        else if (HandsPlayedThisMesa >= HandsPerMesa)
        {
            LoseRun();
        }
        else
        {
            _runManager.SaveRun(false);
            yield return new WaitForSeconds(_nextHandDelay);
            _gameManager.StartNewHand();
        }
    }

    private void EndChico(string reward)
    {
        CurrentChico++;
        if (CurrentChico >= _runData.chicosNeededToWin)
        {
            WinRun();
            return;
        }

        CurrentMesa = 0;
        OpenShop(reward);
    }

    private void OpenShop(string reward)
    {
        _shopManager.OpenShop(StartMesa, reward);
        _runManager.SaveRun(true);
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
}
