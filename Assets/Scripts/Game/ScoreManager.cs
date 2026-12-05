using System;
using UnityEngine;

public class ScoreManager : MonoBehaviour
{
    public event Action<float, float> OnScoreChanged;         // points, mult
    public event Action<float, float, float> OnCalculateScore; // points, mult, totalScore

    [SerializeField] private RunDataSO _runData;

    [Header("Sounds")]
    [SerializeField] private AudioClip _pointTickSound;
    [SerializeField] private AudioClip _multBumpSound;
    [SerializeField] private AudioClip _scoreTallySound;

    private float _basePoints;
    private float _baseMult;
    private float _currentPoints;
    private float _currentMult;
    private float _currentScore = 0;

    public float CurrentPoints => _currentPoints;
    public float CurrentMult => _currentMult;
    public float CurrentScore => _currentScore;
    public float TotalScore => _currentPoints * _currentMult;
    public int CurrentHandPoints => (int)TotalScore;

    private void Awake()
    {
        _basePoints = _runData.basePoints;
        _baseMult = _runData.baseMult;
        Reset();
    }

    // ── Core ───────────────────────────────────────────────────────

    public void Reset()
    {
        _currentPoints = _basePoints;
        _currentMult = _baseMult;
        OnScoreChanged?.Invoke(_currentPoints, _currentMult);
    }

    public void ResetTotalScore() => _currentScore = 0;

    public void AddPoints(float points)
    {
        _currentPoints += points;
        OnScoreChanged?.Invoke(_currentPoints, _currentMult);
        AudioEvents.RaisePlaySFX(_pointTickSound);
    }

    public void MultiplyPoints(float mult)
    {
        _currentPoints *= mult;
        OnScoreChanged?.Invoke(_currentPoints, _currentMult);
        AudioEvents.RaisePlaySFX(_pointTickSound);
    }

    public void AddMult(float mult)
    {
        _currentMult += mult;
        OnScoreChanged?.Invoke(_currentPoints, _currentMult);
        AudioEvents.RaisePlaySFX(_multBumpSound);
    }

    public void MultiplyMult(float mult)
    {
        _currentMult *= mult;
        OnScoreChanged?.Invoke(_currentPoints, _currentMult);
        AudioEvents.RaisePlaySFX(_multBumpSound);
    }

    public void NotifyFinalScore()
    {
        _currentScore += TotalScore;
        OnCalculateScore?.Invoke(_currentPoints, _currentMult, _currentScore);
        AudioEvents.RaisePlaySFX(_scoreTallySound);
    }

    // ── Card ───────────────────────────────────────────────────────

    public void AddCardPoints(Card card)
    {
        float points = GetCardStrength(card) * _runData.cardPointMultiplier;
        AddPoints(points);
    }

    public int GetCardStrength(Card card)
    {
        return card.cardDataSO.strength;
    }

    // ── Truco ──────────────────────────────────────────────────────

    public void ApplyTrucoMult(TrucoState state)
    {
        float mult = state switch
        {
            TrucoState.Truco => _runData.trucoMult,
            TrucoState.Retruco => _runData.retrucoMult,
            TrucoState.ValeCuatro => _runData.valeCuatroMult,
            _ => 1f
        };
        MultiplyMult(mult);
    }

    // ── Envido ─────────────────────────────────────────────────────

    public void AddEnvidoPoints(EnvidoState state)
    {
        AddPoints(GetEnvidoPoints(state));
    }

    public void AddEnvidoDeniedPoints(EnvidoState state, CallOwner callOwner)
    {
        if (callOwner == CallOwner.Player)
            AddPoints(GetEnvidoDeniedPoints(state));
    }

    public void AddRoundWonPoints()
    {
        AddPoints(_runData.pointsOnRoundWon);
    }

    public float GetEnvidoPoints(EnvidoState state) => state switch
    {
        EnvidoState.Envido => _runData.envidoPoints,
        EnvidoState.EnvidoEnvido => _runData.envidoEnvidoPoints,
        EnvidoState.RealEnvido => _runData.realEnvidoPoints,
        EnvidoState.FaltaEnvido => _runData.faltaEnvidoPoints,
        _ => 0f
    };

    public float GetEnvidoDeniedPoints(EnvidoState state) => state switch
    {
        
        EnvidoState.Envido => 1f,
        EnvidoState.EnvidoEnvido => 2f,
        EnvidoState.RealEnvido => 4f,
        _ => 0f
    };
}