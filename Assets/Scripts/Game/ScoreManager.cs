using System.Collections.Generic;
using UnityEngine;

public class ScoreManager : MonoBehaviour
{
    [SerializeField] private RunDataSO _runData;

    [Header("Sounds")]
    [SerializeField] private AudioClip _pointTickSound;
    [SerializeField] private AudioClip _multBumpSound;
    [SerializeField] private AudioClip _scoreTallySound;

    private float _currentPoints;
    private float _currentMult;

    public float CurrentScore { get; private set; }

    private void Awake()
    {
        Reset();
    }

    public void Reset()
    {
        _currentPoints = _runData.basePoints;
        _currentMult = _runData.baseMult;
        GameplayEvents.RaiseScoreChanged(_currentPoints, _currentMult, "");
    }

    public void ResetTotalScore() => CurrentScore = 0;

    public void SetTotalScore(float score) => CurrentScore = score;

    public void AddPoints(float points, string label = "")
    {
        float previousPoints = _currentPoints;
        _currentPoints = Mathf.Max(0f, _currentPoints + points);

        float change = _currentPoints - previousPoints;
        string bonus = (change >= 0f ? "+" : "") + change.ToString("0.##");
        GameplayEvents.RaiseScoreChanged(_currentPoints, _currentMult, label == "" ? bonus : label + ": " + bonus);
        AudioEvents.RaisePlaySFX(_pointTickSound);
    }

    public void AddMult(float mult)
    {
        _currentMult += mult;
        GameplayEvents.RaiseScoreChanged(_currentPoints, _currentMult, "+" + mult.ToString("0.##") + " Mult");
        AudioEvents.RaisePlaySFX(_multBumpSound);
    }

    public void MultiplyMult(float mult, string label = "")
    {
        _currentMult *= mult;
        string bonus = "x" + mult.ToString("0.##");
        GameplayEvents.RaiseScoreChanged(_currentPoints, _currentMult, label == "" ? bonus + " Mult" : label + ": " + bonus);
        AudioEvents.RaisePlaySFX(_multBumpSound);
    }

    public void NotifyFinalScore()
    {
        CurrentScore += _currentPoints * _currentMult;
        GameplayEvents.RaiseScoreCalculated(_currentPoints, _currentMult, CurrentScore);
        AudioEvents.RaisePlaySFX(_scoreTallySound);
    }

    public float GetCardPoints(Card card) => card.cardDataSO.strength * _runData.cardPointMultiplier;

    public void AddCardPoints(Card card) => AddPoints(GetCardPoints(card));

    public void AddRoundWonPoints()
    {
        if (_runData.pointsOnRoundWon > 0f)
            AddPoints(_runData.pointsOnRoundWon);
    }

    public void AddRoundWonCardPoints(Card card)
    {
        if (_runData.roundWonCardPercent <= 0f)
            return;

        AddPoints(GetCardPoints(card) * _runData.roundWonCardPercent, "Baza ganada");
    }

    public void AddUnusedCardsPoints(IReadOnlyList<Card> cards)
    {
        float total = 0f;
        foreach (Card card in cards)
            total += GetCardPoints(card) * _runData.unusedCardPercent;

        if (total > 0f)
            AddPoints(total, "Cartas restantes");
    }

    public void ApplyTrucoResult(TrucoState acceptedState, bool playerWon)
    {
        if (acceptedState == TrucoState.None)
            return;

        if (playerWon)
            MultiplyMult(GetTrucoWinMult(acceptedState), GetTrucoName(acceptedState) + " ganado");
        else
            MultiplyMult(GetTrucoLoseMult(acceptedState), GetTrucoName(acceptedState) + " perdido");
    }

    public void ApplyTrucoDenied(TrucoState deniedState)
    {
        MultiplyMult(GetTrucoDeniedMult(deniedState), GetTrucoName(deniedState) + " rechazado");
    }

    public float GetTrucoWinMult(TrucoState state) => state switch
    {
        TrucoState.Truco => _runData.trucoWinMult,
        TrucoState.Retruco => _runData.retrucoWinMult,
        TrucoState.ValeCuatro => _runData.valeCuatroWinMult,
        _ => 1f
    };

    public float GetTrucoLoseMult(TrucoState state) => state switch
    {
        TrucoState.Truco => _runData.trucoLoseMult,
        TrucoState.Retruco => _runData.retrucoLoseMult,
        TrucoState.ValeCuatro => _runData.valeCuatroLoseMult,
        _ => 1f
    };

    public float GetTrucoDeniedMult(TrucoState state) => state switch
    {
        TrucoState.Truco => _runData.trucoDeniedMult,
        TrucoState.Retruco => _runData.retrucoDeniedMult,
        TrucoState.ValeCuatro => _runData.valeCuatroDeniedMult,
        _ => 1f
    };

    public void AddEnvidoPoints(EnvidoState state) => AddPoints(GetEnvidoWinPoints(state), "Envido ganado");

    public void RemoveEnvidoPoints(EnvidoState state) => AddPoints(-GetEnvidoLostPoints(state), "Envido perdido");

    public void AddEnvidoDeniedPoints(EnvidoState state) => AddPoints(GetEnvidoDeniedPoints(state), "Envido rechazado");

    public float GetEnvidoWinPoints(EnvidoState state) => state switch
    {
        EnvidoState.Envido => _runData.envidoPoints,
        EnvidoState.EnvidoEnvido => _runData.envidoEnvidoPoints,
        EnvidoState.RealEnvido => _runData.realEnvidoPoints,
        EnvidoState.FaltaEnvido => _runData.faltaEnvidoPoints,
        _ => 0f
    };

    public float GetEnvidoLostPoints(EnvidoState state) => state switch
    {
        EnvidoState.Envido => _runData.envidoLostPoints,
        EnvidoState.EnvidoEnvido => _runData.envidoEnvidoLostPoints,
        EnvidoState.RealEnvido => _runData.realEnvidoLostPoints,
        EnvidoState.FaltaEnvido => _runData.faltaEnvidoLostPoints,
        _ => 0f
    };

    private float GetEnvidoDeniedPoints(EnvidoState state) => state switch
    {
        EnvidoState.Envido => _runData.envidoDeniedPoints,
        EnvidoState.EnvidoEnvido => _runData.envidoEnvidoDeniedPoints,
        EnvidoState.RealEnvido => _runData.realEnvidoDeniedPoints,
        EnvidoState.FaltaEnvido => _runData.faltaEnvidoDeniedPoints,
        _ => 0f
    };

    private string GetTrucoName(TrucoState state) => state switch
    {
        TrucoState.Retruco => "Retruco",
        TrucoState.ValeCuatro => "Vale Cuatro",
        _ => "Truco"
    };
}
