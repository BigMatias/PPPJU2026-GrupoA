using System;
using UnityEngine;

public class TrucoManager : MonoBehaviour
{
    [Header("Gameplay")]
    [SerializeField] private GameManager _gm;
    [SerializeField] private RunDataSO _runData;
    [SerializeField] private UIConsole _uiConsole;
    [SerializeField] private ScoreManager _scoreManager;

    [Header("Audio Clips")]
    [SerializeField] private AudioClip _trucoSound;
    [SerializeField] private AudioClip _retrucoSound;
    [SerializeField] private AudioClip _valeCuatroSound;
    [SerializeField] private AudioClip _acceptSound;
    [SerializeField] private AudioClip _denySound;

    public event Action OnEnemySingTruco;
    
    public TrucoState TrucoState { get; private set; } = TrucoState.None;
    public bool TrucoPlayedThisRound { get; private set; } = false;

    public void ResetHand()
    {
        TrucoState = TrucoState.None;
        TrucoPlayedThisRound = false;
    }

    // ── Player ─────────────────────────────────────────────────────

    public void PlayerSingsTruco()
    {
        if (TrucoPlayedThisRound || _gm.CurrentState != GameState.PlayerTurn) return;
        
        TrucoState = TrucoState.Truco;
        _gm.SetCurrentCall(CallType.Truco, CallOwner.Player);
        TrucoPlayedThisRound = true;
        _uiConsole.Write("¡Truco!", ConsoleOwner.Player);
        AudioEvents.RaisePlaySFX(_trucoSound);

        _gm.WaitEnemyResponse();
    }

    public void PlayerSingsRetruco()
    {
        if (_gm.CurrentCall != CallType.Truco || _gm.CallOwner != CallOwner.Enemy || _gm.CurrentState != GameState.PlayerTurn) return;

        TrucoState = TrucoState.Retruco;
        _gm.SetCurrentCall(CallType.Truco, CallOwner.Player);
        _uiConsole.Write("¡Retruco!", ConsoleOwner.Player);
        AudioEvents.RaisePlaySFX(_retrucoSound);

        _gm.WaitEnemyResponse();
    }

    public void PlayerSingsValeCuatro()
    {
        if (TrucoState != TrucoState.Retruco || _gm.CallOwner != CallOwner.Enemy || _gm.CurrentState != GameState.PlayerTurn) return;

        TrucoState = TrucoState.ValeCuatro;
        _uiConsole.Write("¡Vale Cuatro!", ConsoleOwner.Player);
        AudioEvents.RaisePlaySFX(_valeCuatroSound);

        _gm.WaitEnemyResponse();
    }

    public void PlayerAcceptsTruco()
    {
        _uiConsole.Write("Quiero", ConsoleOwner.Player);
        AudioEvents.RaisePlaySFX(_acceptSound);
        AcceptTruco();
        _gm.ResolveCallEnd();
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
        _gm.ResolveCallEnd();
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
        switch (TrucoState)
        {
            case TrucoState.Truco: _scoreManager.ApplyTrucoMult(TrucoState); break;
            case TrucoState.Retruco: _scoreManager.ApplyTrucoMult(TrucoState); break;
            case TrucoState.ValeCuatro: _scoreManager.ApplyTrucoMult(TrucoState); break;
        }
        TrucoPlayedThisRound = true;
        _gm.SetCurrentCall(CallType.None, CallOwner.None);
    }
}