using DG.Tweening;
using UnityEngine;
using UnityEngine.EventSystems;

public class ButtonsVfx : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler
{
    [SerializeField] private Vector3 _maxSize = new(1.35f, 1.35f, 1.35f);
    [SerializeField] private float _time = 0.5f;

    private Vector3 _initSize;

    private void Awake()
    {
        _initSize = transform.localScale;
    }

    private void OnDestroy()
    {
        transform.DOKill();
    }

    public void OnPointerEnter(PointerEventData eventData)
    {
        transform.DOKill();
        transform.DOScale(_maxSize, _time).SetUpdate(true);
    }

    public void OnPointerExit(PointerEventData eventData)
    {
        transform.DOKill();
        transform.DOScale(_initSize, _time).SetUpdate(true);
    }
}
