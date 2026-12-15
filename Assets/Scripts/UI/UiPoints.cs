using System.Collections;
using System.Collections.Generic;
using DG.Tweening;
using TMPro;
using UnityEngine;

public class UiPoints : MonoBehaviour
{
    [SerializeField] private UiGauchos _gauchos;

    [Header("Timing")]
    [SerializeField] private float _bonusStepTime = 0.25f;
    [SerializeField] private float _gauchoStepTime = 0.55f;
    [SerializeField] private float _timeShowingPoints = 2f;
    [SerializeField] private float _totalScoreDuration = 1f;

    [Header("Points")]
    [SerializeField] private TextMeshProUGUI _textNeededPoints;
    [SerializeField] private TextMeshProUGUI _textTotalPoints;
    [SerializeField] private TextMeshProUGUI _textPoints;
    [SerializeField] private TextMeshProUGUI _textMult;
    [SerializeField] private TextMeshProUGUI _textBonus;

    [Header("Game info")]
    [SerializeField] private TextMeshProUGUI _textMoney;

    [Header("Round Info")]
    [SerializeField] private TextMeshProUGUI _textMesa;
    [SerializeField] private TextMeshProUGUI _textChico;
    [SerializeField] private TextMeshProUGUI _textManosRestantes;

    private struct ScoreStep
    {
        public float points;
        public float mult;
        public string bonus;
        public int gauchoSlot;
        public bool isFinal;
        public float total;
    }

    private readonly List<ScoreStep> _steps = new();
    private Coroutine _stepsCoroutine;
    private Tween _totalTween;
    private float _shownPoints;
    private float _shownMult;
    private float _visualTotalPoints;
    private bool _playingStep;

    public bool IsPlaying => _playingStep || _steps.Count > 0;

    private void OnEnable()
    {
        GameplayEvents.OnMesaStarted += OnMesaStarted;
        GameplayEvents.OnScoreChanged += OnScoreChanged;
        GameplayEvents.OnGauchoActivated += OnGauchoActivated;
        GameplayEvents.OnScoreCalculated += OnScoreCalculated;
        GameplayEvents.OnRunInfoChanged += UpdateRoundInfo;
        GameplayEvents.OnMoneyChanged += UpdateMoney;
        _textBonus.alpha = 0f;
        _stepsCoroutine = StartCoroutine(PlaySteps());
    }

    private void OnDisable()
    {
        GameplayEvents.OnMesaStarted -= OnMesaStarted;
        GameplayEvents.OnScoreChanged -= OnScoreChanged;
        GameplayEvents.OnGauchoActivated -= OnGauchoActivated;
        GameplayEvents.OnScoreCalculated -= OnScoreCalculated;
        GameplayEvents.OnRunInfoChanged -= UpdateRoundInfo;
        GameplayEvents.OnMoneyChanged -= UpdateMoney;
        StopCoroutine(_stepsCoroutine);
        _steps.Clear();
        _playingStep = false;
    }

    private void OnDestroy()
    {
        DOTween.Kill(this);
        _textPoints.transform.DOKill();
        _textMult.transform.DOKill();
        _textTotalPoints.transform.DOKill();
        _textBonus.DOKill();
        _textBonus.transform.DOKill();
    }

    private void OnScoreChanged(float points, float mult, string bonus)
    {
        _steps.Add(new ScoreStep { points = points, mult = mult, bonus = bonus, gauchoSlot = -1 });
    }

    private void OnGauchoActivated(int slot)
    {
        if (_steps.Count == 0)
            return;

        ScoreStep last = _steps[_steps.Count - 1];
        if (last.gauchoSlot >= 0 || last.isFinal || string.IsNullOrEmpty(last.bonus))
            return;

        last.gauchoSlot = slot;
        _steps[_steps.Count - 1] = last;
    }

    private void OnScoreCalculated(float points, float mult, float total)
    {
        _steps.Add(new ScoreStep { points = points, mult = mult, isFinal = true, total = total, gauchoSlot = -1 });
    }

    private IEnumerator PlaySteps()
    {
        while (true)
        {
            if (_steps.Count == 0)
            {
                _gauchos.ResetActivationPitch();
                yield return null;
                continue;
            }

            ScoreStep step = _steps[0];
            _steps.RemoveAt(0);
            _playingStep = true;

            if (step.isFinal)
                yield return PlayFinalStep(step);
            else
                yield return PlayScoreStep(step);

            _playingStep = false;
        }
    }

    private IEnumerator PlayScoreStep(ScoreStep step)
    {
        bool multChanged = !Mathf.Approximately(step.mult, _shownMult);
        bool pointsChanged = !Mathf.Approximately(step.points, _shownPoints);
        ShowScore(step.points, step.mult);

        if (string.IsNullOrEmpty(step.bonus))
            yield break;

        if (pointsChanged) Punch(_textPoints.transform);
        if (multChanged) Punch(_textMult.transform);

        if (step.gauchoSlot >= 0)
        {
            _gauchos.PlayActivation(step.gauchoSlot, step.bonus, multChanged);
            yield return new WaitForSeconds(_gauchoStepTime);
        }
        else
        {
            ShowBonus(step.bonus);
            yield return new WaitForSeconds(_bonusStepTime);
        }
    }

    private IEnumerator PlayFinalStep(ScoreStep step)
    {
        ShowScore(step.points, step.mult);

        _totalTween?.Kill();
        _totalTween = DOTween.To(() => _visualTotalPoints, x => _visualTotalPoints = x, step.total, _totalScoreDuration)
            .SetTarget(this).SetEase(Ease.OutQuad)
            .OnUpdate(() => _textTotalPoints.text = _visualTotalPoints.ToString("F0"))
            .OnComplete(() => Punch(_textTotalPoints.transform));

        yield return new WaitForSeconds(_timeShowingPoints);
        ShowScore(0f, 0f);
    }

    private void ShowScore(float points, float mult)
    {
        _shownPoints = points;
        _shownMult = mult;
        _textPoints.text = points.ToString("0.##");
        _textMult.text = mult.ToString("0.##");
    }

    private void ShowBonus(string bonus)
    {
        _textBonus.DOKill();
        _textBonus.transform.DOKill();
        _textBonus.text = bonus;
        _textBonus.alpha = 1f;
        _textBonus.transform.localScale = Vector3.one * 0.6f;
        _textBonus.transform.DOScale(1f, 0.2f).SetEase(Ease.OutBack);
        _textBonus.DOFade(0f, 0.4f).SetDelay(_bonusStepTime + 0.4f);
    }

    private void Punch(Transform target)
    {
        target.DOKill(true);
        target.DOPunchScale(Vector3.one * 0.35f, 0.3f, 6, 0.6f);
    }

    private void UpdateRoundInfo(int mesa, int chico, int manosRestantes)
    {
        _textMesa.text = mesa.ToString();
        _textChico.text = chico.ToString();
        _textManosRestantes.text = manosRestantes.ToString();
    }

    private void OnMesaStarted(int pointsNeeded, float currentScore)
    {
        _steps.RemoveAll(step => step.isFinal);
        _totalTween?.Kill();
        _visualTotalPoints = currentScore;
        _textNeededPoints.text = pointsNeeded.ToString("0");
        _textTotalPoints.text = currentScore.ToString("F0");
    }

    private void UpdateMoney(int money)
    {
        _textMoney.text = "$" + money;
        Punch(_textMoney.transform);
    }
}
