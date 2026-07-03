using System;
using UnityEngine;

public class TrucoManager : MonoBehaviour
{
    [Header("Gameplay")]
    [SerializeField] private GameManager _gm;
    [SerializeField] private RunDataSO _runData;
    [SerializeField] private UIConsole _uiConsole;
    [SerializeField] private ScoreManager _scoreManager;

    public event Action OnEnemySingTruco;
    public event Action<bool> OnTrucoAccepted;

    [Header("Audio Clips")]
    [SerializeField] private AudioClip _trucoSound;
    [SerializeField] private AudioClip _retrucoSound;
    [SerializeField] private AudioClip _acceptSound;
    [SerializeField] private AudioClip _denySound;

    public TrucoState TrucoState { get; private set; } = TrucoState.None;
    public bool TrucoPlayedThisRound { get; private set; } = false;

    private bool _playerSangTruco = false;
    public void ResetHand()
    {
        TrucoState = TrucoState.None;
        TrucoPlayedThisRound = false;
        _playerSangTruco = false;
    }


    // ── Player ─────────────────────────────────────────────────────

    public void PlayerSingsTruco()
    {
        if (TrucoPlayedThisRound || _gm.CurrentState != GameState.PlayerTurn) return;
        _playerSangTruco = true;
        TrucoState = TrucoState.Truco;
        _gm.SetCurrentCall(CallType.Truco, CallOwner.Player);
        TrucoPlayedThisRound = true;
        _uiConsole.Write("¡Truco!", ConsoleOwner.Player);

        _gm.WaitEnemyResponse();
    }

    public void PlayerSingsRetruco()
    {
        if (_gm.CurrentState != GameState.PlayerTurn) return;
        if (TrucoState != TrucoState.Truco) return;
    
        bool respondingToEnemy = _gm.CurrentCall == CallType.Truco && _gm.CallOwner == CallOwner.Enemy;
        bool raisingAfterAccepted = _gm.CurrentCall == CallType.None;
    
        if (!respondingToEnemy && !raisingAfterAccepted) return;

        _playerSangTruco = true;
        TrucoState = TrucoState.Retruco;
        _gm.SetCurrentCall(CallType.Truco, CallOwner.Player);
        _uiConsole.Write("¡Retruco!", ConsoleOwner.Player);

        _gm.WaitEnemyResponse();
    }

    public void PlayerSingsValeCuatro()
    {
        if (_gm.CurrentState != GameState.PlayerTurn) return;
        if (TrucoState != TrucoState.Retruco) return;

        bool respondingToEnemy = _gm.CurrentCall == CallType.Truco && _gm.CallOwner == CallOwner.Enemy;
        bool raisingAfterAccepted = _gm.CurrentCall == CallType.None;

        if (!respondingToEnemy && !raisingAfterAccepted) return;

        _playerSangTruco = true;
        TrucoState = TrucoState.ValeCuatro;
        _gm.SetCurrentCall(CallType.Truco, CallOwner.Player);
        _uiConsole.Write("¡Vale Cuatro!", ConsoleOwner.Player);

        _gm.WaitEnemyResponse();
    }

    public void PlayerAcceptsTruco()
    {
        _uiConsole.Write("Quiero", ConsoleOwner.Player);
        AudioEvents.RaisePlaySFX(_acceptSound);
        AcceptTruco();
        _gm.ResolveCallEnd();
        OnTrucoAccepted?.Invoke(true); 
    }

    public void PlayerDeniesTruco()
    {
        _uiConsole.Write("No quiero", ConsoleOwner.Player);
        AudioEvents.RaisePlaySFX(_denySound);
        _gm.EndRound(false);
    }

    // ── Enemy ──────────────────────────────────────────────────────

    public void EnemySingsTruco()
    {
        TrucoState = TrucoState.Truco;
        _gm.SetCurrentCall(CallType.Truco, CallOwner.Enemy);
        _gm.SetStateBeforeCall(GameState.EnemyTurn);
        _gm.CancelEnemyTurn();
        _gm.SetState(GameState.PlayerTurn);
        _uiConsole.Write("¡Truco!", ConsoleOwner.Enemy);
        AudioEvents.RaisePlaySFX(_trucoSound);
        OnEnemySingTruco?.Invoke();
    }

    public void EnemyRaisesTruco()
    {
        if (_gm.CurrentCall != CallType.Truco || _gm.CallOwner != CallOwner.Player)
            return;
        if (TrucoState == TrucoState.ValeCuatro) 
            return;

        if (TrucoState == TrucoState.Truco)
        {
            _uiConsole.Write("¡Retruco!", ConsoleOwner.Enemy);
            TrucoState = TrucoState.Retruco;
            AudioEvents.RaisePlaySFX(_retrucoSound);
        }
        else if (TrucoState == TrucoState.Retruco)
        {
            _uiConsole.Write("¡Vale Cuatro!", ConsoleOwner.Enemy);
            TrucoState = TrucoState.ValeCuatro;
        }

        _gm.SetCurrentCall(CallType.Truco, CallOwner.Enemy);
        _gm.CancelEnemyTurn();
        _gm.SetState(GameState.PlayerTurn);
        OnEnemySingTruco?.Invoke();
    }

    public void EnemyAcceptsTruco()
    {
        _uiConsole.Write("Quiero", ConsoleOwner.Enemy);
        AudioEvents.RaisePlaySFX(_acceptSound);
        AcceptTruco();

        if (_playerSangTruco)
        {
            _playerSangTruco = false;
            _gm.CancelEnemyTurn();
            _gm.SetState(GameState.PlayerTurn);
            OnTrucoAccepted?.Invoke(true);
        }
        else
        {
            _playerSangTruco = false;
            _gm.ResolveCallEnd();
            OnTrucoAccepted?.Invoke(false);
        }
    }
    
    public void EnemyDeniesTruco()
    {
        _uiConsole.Write("No quiero", ConsoleOwner.Enemy);
        AudioEvents.RaisePlaySFX(_denySound);
        _gm.EndRound(true);
    }

    // ── Internal ───────────────────────────────────────────────────

    private void AcceptTruco()
    {
        Debug.Log($"AcceptTruco llamado desde: {System.Environment.StackTrace}");
        _scoreManager.ApplyTrucoMult(TrucoState);
        TrucoPlayedThisRound = true;
        _gm.SetCurrentCall(CallType.None, CallOwner.None);
    }
}