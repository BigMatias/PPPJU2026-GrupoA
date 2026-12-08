using DG.Tweening;
using System;
using UnityEngine;
using UnityEngine.EventSystems;

public class CardView : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler, IPointerClickHandler
{
    public event Action<CardView> OnCardClicked;

    [SerializeField] private Sprite flippedCardImage;
    [SerializeField] private float _maxIncreaseInSize = 1.3f;
    [SerializeField] private float _time = 0.5f;
    [SerializeField] private Vector3 _tableSize = new(1f, 1f, 1f);
    [SerializeField] private ParticleSystem _particles;

    public Card card;
    private SpriteRenderer _renderer;
    private SpriteRenderer outlineSR;

    private Color yellowColor = Color.yellow;
    private int _baseSortingOrder;

    private Vector3 _initPos;
    private Vector3 _initSize;
    private Vector3 _maxSize;

    private bool _canBeSelected = false;

    private void Awake()
    {
        _renderer = GetComponent<SpriteRenderer>();
        _baseSortingOrder = _renderer.sortingOrder;
        CreateOutline();
    }

    private void Start()
    {
        DOTween.Init();
        _initPos = transform.localPosition;
        _initSize = transform.localScale;
        _maxSize = transform.localScale * _maxIncreaseInSize;
    }

    private void OnDestroy()
    {
        transform.DOKill();
    }

    // Children game object with SpriteRenderer for outline effect
    private void CreateOutline()
    {
        GameObject outlineGO = new("Outline");
        outlineGO.transform.SetParent(transform);
        outlineGO.transform.localPosition = Vector3.zero;
        outlineGO.transform.localScale = Vector3.one * 1.04f;

        outlineSR = outlineGO.AddComponent<SpriteRenderer>();
        outlineSR.color = yellowColor;
        outlineSR.sortingLayerName = _renderer.sortingLayerName;
        outlineSR.sortingOrder = _renderer.sortingOrder - 1; // Behind card

        outlineGO.SetActive(false);
    }

    public void Setup(Card card)
    {
        this.card = card;
        _renderer.sortingOrder = _baseSortingOrder;
        outlineSR.sortingOrder = _baseSortingOrder - 1;
        ShowFront();
    }

    public void ShowFront()
    {
        if (card == null || card.cardDataSO == null) return;
        _renderer.sprite = card.cardDataSO.artwork;
        outlineSR.sprite = card.cardDataSO.artwork;
    }

    public void ShowBack()
    {
        _renderer.sprite = flippedCardImage;
        outlineSR.sprite = flippedCardImage;
    }

    public void SetInitialPosition(Vector3 pos) => _initPos = pos;

    public void SetSelected()
    {
        _canBeSelected = false;
        transform.DOKill();
        transform.DOScale(_tableSize, 0.15f).SetLink(gameObject);
        SetOutline(false);
        SetOffParticles();
    }

    public void OnPointerEnter(PointerEventData eventData)
    {
        if (gameObject.layer != (int)Layers.Player) return;

        SetOutline(true);
        OnCardPointed_ChangeSize(true);
    }

    public void OnPointerExit(PointerEventData eventData)
    {
        SetOutline(false);
        OnCardPointed_ChangeSize(false);
    }

    public void OnPointerClick(PointerEventData eventData)
    {
        if (eventData.button != PointerEventData.InputButton.Left) return;
        if (gameObject.layer != (int)Layers.Player) return;

        OnCardClicked?.Invoke(this);
    }

    private void SetOutline(bool visible)
    {
        if (outlineSR != null)
            outlineSR.gameObject.SetActive(visible);
    }

    private void OnCardPointed_ChangeSize(bool isPointerEnter)
    {
        if (!_canBeSelected) return;
        transform.DOKill();
        Vector3 goal = isPointerEnter ? _maxSize : _initSize;
        transform.DOScale(goal, _time).SetLink(gameObject);
    }

    public void SetForPlayer() => _canBeSelected = true;

    private void SetOffParticles() => _particles.Play();

    public void SetCardToWinner()
    {
        transform.DOKill();
        transform.localScale = _tableSize;
        _renderer.sortingOrder = _baseSortingOrder + 1;
        outlineSR.sortingOrder = _baseSortingOrder;
        transform.DOPunchScale(_tableSize * 1.05f, 1f, 3, .35f).SetLink(gameObject);
    }

    public void CardDenided()
    {
        transform.DOKill();
        transform.localPosition = _initPos;

        Vector3 moveHor = UnityEngine.Random.value < 0.5f ? new(0.2f, 0f, 0f) : new(-0.2f, 0f, 0f);
        transform.DOPunchPosition(moveHor, 0.25f).SetLink(gameObject);
    }
}