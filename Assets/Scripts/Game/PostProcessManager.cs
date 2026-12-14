using System.Collections;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

[RequireComponent(typeof(Volume))]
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

    private Coroutine _coroutineBloom;
    private Coroutine _coroutineCA;

    private void Awake()
    {
        Volume volume = GetComponent<Volume>();
        volume.profile.TryGet(out _bloom);
        volume.profile.TryGet(out _chromaticAberration);
    }

    private void OnEnable()
    {
        GameplayEvents.OnCardRoundResolved += OnCardRoundResolved;
    }

    private void OnDisable()
    {
        GameplayEvents.OnCardRoundResolved -= OnCardRoundResolved;
        StopAllCoroutines();
    }

    private void OnCardRoundResolved(RoundWon result)
    {
        if (result == RoundWon.Player)
        {
            if (_coroutineBloom != null)
                StopCoroutine(_coroutineBloom);
            _coroutineBloom = StartCoroutine(Pulse(_bloom.intensity, _maxIntensityBloom, _repetitionsBloom, _durationBloom));
        }
        else if (result == RoundWon.Enemy)
        {
            if (_coroutineCA != null)
                StopCoroutine(_coroutineCA);
            _coroutineCA = StartCoroutine(Pulse(_chromaticAberration.intensity, _maxIntensityCA, _repetitionsCA, _durationCA));
        }
    }

    private IEnumerator Pulse(FloatParameter intensity, float maxIntensity, int repetitions, float duration)
    {
        float halfDuration = duration / 2;
        for (int i = 0; i < repetitions; i++)
        {
            float clock = 0f;
            while (clock < halfDuration)
            {
                clock += Time.deltaTime;
                intensity.Override(clock / halfDuration * maxIntensity);
                yield return null;
            }
            while (clock > 0)
            {
                clock -= Time.deltaTime;
                intensity.Override(clock / halfDuration * maxIntensity);
                yield return null;
            }
        }
    }
}
