using DG.Tweening;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class ButtonsVfx : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler, IPointerDownHandler
{
    [SerializeField] private float _hoverScale = 1.1f;
    [SerializeField] private float _time = 0.15f;

    private Selectable _selectable;
    private Vector3 _initSize;

    private void Awake()
    {
        _selectable = GetComponent<Selectable>();
        _initSize = transform.localScale;
    }

    private void OnDisable()
    {
        transform.DOKill();
        transform.localScale = _initSize;
    }

    public void OnPointerEnter(PointerEventData eventData)
    {
        if (!IsInteractable())
            return;

        transform.DOKill();
        transform.DOScale(_initSize * _hoverScale, _time).SetUpdate(true);
    }

    public void OnPointerExit(PointerEventData eventData)
    {
        transform.DOKill();
        transform.DOScale(_initSize, _time).SetUpdate(true);
    }

    public void OnPointerDown(PointerEventData eventData)
    {
        if (!IsInteractable())
            return;

        transform.DOKill();
        transform.localScale = _initSize * _hoverScale;
        transform.DOPunchScale(_initSize * -0.1f, _time, 4, 0.5f).SetUpdate(true);
    }

    private bool IsInteractable() => _selectable == null || _selectable.IsInteractable();
}
