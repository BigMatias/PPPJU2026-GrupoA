using System.Collections;
using DG.Tweening;
using TMPro;
using UnityEngine;

public class UiPoints : MonoBehaviour
{
    [SerializeField] private float _timeShowingPoints = 2f;
    [SerializeField] private float _liveScoreDuration = 0.75f;
    [SerializeField] private float _totalScoreDuration = 1.5f;

    [Header("Points")]
    [SerializeField] private TextMeshProUGUI _textNeededPoints;
    [SerializeField] private TextMeshProUGUI _textTotalPoints;
    [SerializeField] private TextMeshProUGUI _textPoints;
    [SerializeField] private TextMeshProUGUI _textMult;

    [Header("Game info")]
    [SerializeField] private TextMeshProUGUI _textMoney;

    [Header("Round Info")]
    [SerializeField] private TextMeshProUGUI _textMesa;
    [SerializeField] private TextMeshProUGUI _textChico;
    [SerializeField] private TextMeshProUGUI _textManosRestantes;

    private Coroutine _coroutineShowPoints;
    private Tween _pointsTween;
    private Tween _multTween;
    private Tween _totalTween;
    private float _visualPoints;
    private float _visualMult;
    private float _visualTotalPoints;

    private void OnEnable()
    {
        GameplayEvents.OnMesaStarted += OnMesaStarted;
        GameplayEvents.OnScoreChanged += UpdateLiveScore;
        GameplayEvents.OnScoreCalculated += ShowFinalScore;
        GameplayEvents.OnRunInfoChanged += UpdateRoundInfo;
        GameplayEvents.OnMoneyChanged += UpdateMoney;
    }

    private void OnDisable()
    {
        GameplayEvents.OnMesaStarted -= OnMesaStarted;
        GameplayEvents.OnScoreChanged -= UpdateLiveScore;
        GameplayEvents.OnScoreCalculated -= ShowFinalScore;
        GameplayEvents.OnRunInfoChanged -= UpdateRoundInfo;
        GameplayEvents.OnMoneyChanged -= UpdateMoney;
    }

    private void OnDestroy()
    {
        DOTween.Kill(this);
    }

    private void UpdateLiveScore(float points, float mult)
    {
        AnimatePoints(points);
        AnimateMult(mult);
    }

    private void ShowFinalScore(float points, float mult, float totalPoints)
    {
        if (_coroutineShowPoints != null)
            StopCoroutine(_coroutineShowPoints);
        _coroutineShowPoints = StartCoroutine(FinalScoreCoroutine(points, mult, totalPoints));
    }

    private IEnumerator FinalScoreCoroutine(float points, float mult, float totalPoints)
    {
        AnimatePoints(points);
        AnimateMult(mult);

        _totalTween?.Kill();
        _totalTween = DOTween.To(() => _visualTotalPoints, x => _visualTotalPoints = x, totalPoints, _totalScoreDuration)
            .SetTarget(this).SetEase(Ease.OutQuad)
            .OnUpdate(() => _textTotalPoints.text = _visualTotalPoints.ToString("F0"));

        yield return new WaitForSeconds(_timeShowingPoints);

        _pointsTween?.Kill();
        _multTween?.Kill();
        _visualPoints = 0;
        _visualMult = 0;
        _textPoints.text = "0";
        _textMult.text = "0";
        _coroutineShowPoints = null;
    }

    private void AnimatePoints(float points)
    {
        _pointsTween?.Kill();
        _pointsTween = DOTween.To(() => _visualPoints, p => _visualPoints = p, points, _liveScoreDuration)
            .SetTarget(this).SetEase(Ease.OutQuad)
            .OnUpdate(() => _textPoints.text = _visualPoints.ToString("F0"));
    }

    private void AnimateMult(float mult)
    {
        _multTween?.Kill();
        _multTween = DOTween.To(() => _visualMult, x => _visualMult = x, mult, _liveScoreDuration)
            .SetTarget(this).SetEase(Ease.OutQuad)
            .OnUpdate(() => _textMult.text = _visualMult.ToString("F0"));
    }

    private void UpdateRoundInfo(int mesa, int chico, int manosRestantes)
    {
        _textMesa.text = mesa.ToString();
        _textChico.text = chico.ToString();
        _textManosRestantes.text = manosRestantes.ToString();
    }

    private void OnMesaStarted(int pointsNeeded, float currentScore)
    {
        _totalTween?.Kill();
        _visualTotalPoints = currentScore;
        _textNeededPoints.text = pointsNeeded.ToString("0");
        _textTotalPoints.text = currentScore.ToString("F0");
    }

    private void UpdateMoney(int money) => _textMoney.text = money.ToString("0");
}
