using DG.Tweening;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;

public class UiGauchoVisuals : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler
{
    [SerializeField] private float _selectedSize = 1.3f;
    [SerializeField] private float _time = 0.5f;
    [SerializeField] private GameObject _descriptionPanel;

    [Header("Texts")]
    [SerializeField] private TextMeshProUGUI _textName;
    [SerializeField] private TextMeshProUGUI _textEffect;
    [SerializeField] private TextMeshProUGUI _textDescription;

    private Vector3 _initSizes;
    private Vector3 _maxSize;
    private bool _isActive = false;

    private void Awake()
    {
        _initSizes = transform.localScale;
        _maxSize = _initSizes * _selectedSize;
        _descriptionPanel.SetActive(false);
    }

    private void OnDestroy()
    {
        transform.DOKill();
    }

    public void Activate() => _isActive = true;
    public void DeActivate() => _isActive = false;

    public void SetUp(GauchoDataSO data)
    {
        _textName.text = data.jokerName;
        _textEffect.text = data.effectDescription;
        _textDescription.text = data.funDescription;
    }

    public void OnPointerEnter(PointerEventData eventData)
    {
        if (!_isActive)
            return;
        transform.DOKill();
        transform.DOScale(_maxSize, _time).SetUpdate(true);
        _descriptionPanel.SetActive(true);
    }

    public void OnPointerExit(PointerEventData eventData)
    {
        if (!_isActive)
            return;
        transform.DOKill();
        transform.DOScale(_initSizes, _time).SetUpdate(true);
        _descriptionPanel.SetActive(false);
    }
}
