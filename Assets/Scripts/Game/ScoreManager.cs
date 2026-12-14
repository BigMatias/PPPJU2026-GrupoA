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

    public void AddPoints(float points)
    {
        _currentPoints += points;
        GameplayEvents.RaiseScoreChanged(_currentPoints, _currentMult, "+" + points.ToString("0.##"));
        AudioEvents.RaisePlaySFX(_pointTickSound);
    }

    public void AddMult(float mult)
    {
        _currentMult += mult;
        GameplayEvents.RaiseScoreChanged(_currentPoints, _currentMult, "+" + mult.ToString("0.##") + " Mult");
        AudioEvents.RaisePlaySFX(_multBumpSound);
    }

    public void MultiplyMult(float mult)
    {
        _currentMult *= mult;
        GameplayEvents.RaiseScoreChanged(_currentPoints, _currentMult, "x" + mult.ToString("0.##") + " Mult");
        AudioEvents.RaisePlaySFX(_multBumpSound);
    }

    public void NotifyFinalScore()
    {
        CurrentScore += _currentPoints * _currentMult;
        GameplayEvents.RaiseScoreCalculated(_currentPoints, _currentMult, CurrentScore);
        AudioEvents.RaisePlaySFX(_scoreTallySound);
    }

    public void AddCardPoints(Card card) => AddPoints(card.cardDataSO.strength * _runData.cardPointMultiplier);

    public void AddRoundWonPoints() => AddPoints(_runData.pointsOnRoundWon);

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

    public void AddEnvidoPoints(EnvidoState state)
    {
        AddPoints(state switch
        {
            EnvidoState.Envido => _runData.envidoPoints,
            EnvidoState.EnvidoEnvido => _runData.envidoEnvidoPoints,
            EnvidoState.RealEnvido => _runData.realEnvidoPoints,
            EnvidoState.FaltaEnvido => _runData.faltaEnvidoPoints,
            _ => 0f
        });
    }

    public void AddEnvidoDeniedPoints(EnvidoState state)
    {
        AddPoints(state switch
        {
            EnvidoState.Envido => _runData.envidoDeniedPoints,
            EnvidoState.EnvidoEnvido => _runData.envidoEnvidoDeniedPoints,
            EnvidoState.RealEnvido => _runData.realEnvidoDeniedPoints,
            EnvidoState.FaltaEnvido => _runData.faltaEnvidoDeniedPoints,
            _ => 0f
        });
    }
}
