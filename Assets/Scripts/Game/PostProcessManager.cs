using System.Collections;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

public class PostProcessManager : MonoBehaviour
{
    [Header("Settings for Bloom")]
    [SerializeField] private float _maxIntensityBloom;
    [SerializeField] private int _repetitionsBloom;
    [SerializeField] private float _durationBloom;

    [Header("Settings for Chromatic Aberration")]
    [SerializeField] private float _maxIntensityCA;
    [SerializeField] private int _repetitionsCA;
    [SerializeField] private float _durationCA;

    private Bloom _bloom;
    private ChromaticAberration _chromaticAberration;

    private Volume _vol;

    private IEnumerator _coroutineBloom;
    private IEnumerator _coroutineCA;

    private void Awake()
    {
        _vol = GetComponent<Volume>();
        _vol.profile.TryGet(out _bloom);
        _vol.profile.TryGet(out _chromaticAberration);
    }

    private void OnEnable()
    {
        RunManager.Instance.OnCardsResolved += OnCardsResolved_ActivateEffect;
    }

    private void OnDisable()
    {
        RunManager.Instance.OnCardsResolved -= OnCardsResolved_ActivateEffect;
        StopAllCoroutines();
    }

    private IEnumerator ActivatingBloom()
    {
        float duration = _durationBloom / 2;
        for (int i = 0; i < _repetitionsBloom; i++)
        {
            float clock = 0.0f;
            while (clock < duration) // Increase effect
            {
                clock += Time.deltaTime;
                _bloom.intensity.Override(clock / duration * _maxIntensityBloom);
                yield return null;
            }
            while (clock > 0) // Decrease effect
            {
                clock -= Time.deltaTime;
                _bloom.intensity.Override(clock / duration * _maxIntensityBloom);
                yield return null;
            }
        }

        _coroutineBloom = null;
        yield return null;
    }

    private IEnumerator ActivatingCA()
    {
        float duration = _durationCA / 2;
        for (int i = 0; i < _repetitionsCA; i++)
        {
            float clock = 0.0f;
            while (clock < duration) // Increase effect
            {
                clock += Time.deltaTime;
                _chromaticAberration.intensity.Override(clock / duration * _maxIntensityCA);
                yield return null;
            }
            while (clock > 0) // Decrease effect
            {
                clock -= Time.deltaTime;
                _chromaticAberration.intensity.Override(clock / duration * _maxIntensityCA);
                yield return null;
            }
        }

        _coroutineCA = null;
        yield return null;
    }

    private void OnCardsResolved_ActivateEffect(bool hasPlayerWon)
    {
        if (hasPlayerWon)
        {
            if (_coroutineBloom != null)
                StopCoroutine(_coroutineBloom);

            _coroutineBloom = ActivatingBloom();
            StartCoroutine(_coroutineBloom);
        }
        else
        {
            if (_coroutineCA != null)
                StopCoroutine(_coroutineCA);

            _coroutineCA = ActivatingCA();
            StartCoroutine(_coroutineCA);
        }
    }
}