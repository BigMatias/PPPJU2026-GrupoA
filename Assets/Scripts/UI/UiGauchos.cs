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

    private int _gauchos;

    private void Awake()
    {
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
