using TMPro;
using UnityEngine;

public class UiGauchos : MonoBehaviour
{
    [SerializeField] private GauchosManager _gauchosManager;
    [SerializeField] private UiGauchoVisuals[] _slots;
    [SerializeField] private UiGauchoTooltip _tooltip;
    [SerializeField] private TextMeshProUGUI _textCount;
    [SerializeField] private Color _pointsColor = new(0.12f, 0.35f, 0.78f);
    [SerializeField] private Color _multColor = new(0.78f, 0.16f, 0.12f);

    [Header("Activation Sound")]
    [SerializeField] private AudioSource _activationSource;
    [SerializeField] private AudioClip _activationSound;
    [SerializeField] private float _startPitch = 0.6f;
    [SerializeField] private float _pitchStep = 0.12f;
    [SerializeField] private float _maxPitch = 1.6f;

    private int _gauchos;
    private float _currentPitch;

    private void Awake()
    {
        _currentPitch = _startPitch;
        UpdateCount();
    }

    private void OnEnable()
    {
        GameplayEvents.OnGauchoAdded += AddGaucho;
        GameplayEvents.OnGauchoSold += OnGauchoSold;
    }

    private void OnDisable()
    {
        GameplayEvents.OnGauchoAdded -= AddGaucho;
        GameplayEvents.OnGauchoSold -= OnGauchoSold;
    }

    public void PlayActivation(int slot, string bonus, bool isMult)
    {
        if (slot < 0 || slot >= _gauchos)
            return;

        _slots[slot].PlayActivation(bonus, isMult ? _multColor : _pointsColor);
        PlayActivationSound();
    }

    public void ResetActivationPitch()
    {
        _currentPitch = _startPitch;
    }

    private void PlayActivationSound()
    {
        if (_activationSource == null || _activationSound == null)
            return;

        _activationSource.Stop();
        _activationSource.clip = _activationSound;
        _activationSource.pitch = _currentPitch;
        _activationSource.Play();
        _currentPitch = Mathf.Min(_currentPitch + _pitchStep, _maxPitch);
    }

    private void AddGaucho(GauchoDataSO data)
    {
        if (_gauchos >= _slots.Length)
            return;

        _slots[_gauchos].SetUp(data, _tooltip);
        _gauchos++;
        UpdateCount();
    }

    private void OnGauchoSold(GauchoDataSO data)
    {
        _gauchos = 0;
        foreach (UiGauchoVisuals slot in _slots)
            slot.Clear();

        foreach (GauchoInstance gaucho in _gauchosManager.Gauchos)
            AddGaucho(gaucho.data);

        UpdateCount();
    }

    private void UpdateCount() => _textCount.text = $"{_gauchos}/{_slots.Length}";
}
