using DG.Tweening;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class UiGauchoVisuals : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler
{
    [SerializeField] private Image _image;
    [SerializeField] private TextMeshProUGUI _bonusText;
    [SerializeField] private float _hoverScale = 1.1f;
    [SerializeField] private float _hoverTime = 0.15f;

    private UiGauchoTooltip _tooltip;
    private GauchoDataSO _data;
    private Vector3 _baseScale;

    private void Awake()
    {
        _baseScale = transform.localScale;
        _bonusText.alpha = 0f;
        Clear();
    }

    private void OnDestroy()
    {
        transform.DOKill();
        _bonusText.DOKill();
        _bonusText.rectTransform.DOKill();
    }

    public void SetUp(GauchoDataSO data, UiGauchoTooltip tooltip)
    {
        _data = data;
        _tooltip = tooltip;
        _image.sprite = data.sprite;
        _image.color = Color.white;
        transform.DOKill();
        transform.localScale = _baseScale * 0.6f;
        transform.DOScale(_baseScale, 0.35f).SetEase(Ease.OutBack).SetUpdate(true);
    }

    public void PlayActivation(string bonus, Color color)
    {
        transform.DOKill(true);
        transform.localScale = _baseScale;
        transform.DOPunchScale(_baseScale * 0.25f, 0.4f, 8, 0.7f);
        transform.DOShakeRotation(0.4f, new Vector3(0f, 0f, 12f), 12, 90f, true);

        RectTransform bonusRect = _bonusText.rectTransform;
        _bonusText.DOKill();
        bonusRect.DOKill();
        _bonusText.text = bonus;
        _bonusText.color = color;
        _bonusText.alpha = 1f;
        bonusRect.anchoredPosition = Vector2.zero;
        bonusRect.localScale = Vector3.one * 0.5f;
        bonusRect.DOScale(1f, 0.2f).SetEase(Ease.OutBack);
        bonusRect.DOAnchorPosY(40f, 0.8f).SetEase(Ease.OutQuad);
        _bonusText.DOFade(0f, 0.3f).SetDelay(0.5f);
    }

    public void OnPointerEnter(PointerEventData eventData)
    {
        if (_data == null)
            return;

        transform.DOScale(_baseScale * _hoverScale, _hoverTime).SetUpdate(true);
        _tooltip.Show(_data, (RectTransform)transform, false);
    }

    public void OnPointerExit(PointerEventData eventData)
    {
        if (_data == null)
            return;

        transform.DOScale(_baseScale, _hoverTime).SetUpdate(true);
        _tooltip.Hide();
    }

    public void Clear()
    {
        transform.DOKill();
        transform.localScale = _baseScale;
        _data = null;
        _image.sprite = null;
        _image.color = new Color(1f, 1f, 1f, 0f);
    }
}
