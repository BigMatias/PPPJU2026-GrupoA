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
    [SerializeField] private Color _outlineColor = Color.yellow;
    [SerializeField] private Color _winnerOutlineColor = new(1f, 0.8f, 0.2f);
    [SerializeField] private float _outlineScale = 1.04f;

    public Card _card;
    private SpriteRenderer _renderer;
    private SpriteRenderer _outlineSR;
    private Material _cardMaterial;

    private int _baseSortingOrder;

    private Vector3 _initPos;
    private Vector3 _initSize;
    private Vector3 _maxSize;

    private bool _canBeSelected = false;

    private static readonly int HoloIntensityID = Shader.PropertyToID("_HoloIntensity");

    private void Awake()
    {
        _renderer = GetComponent<SpriteRenderer>();
        _cardMaterial = _renderer.material;
        _baseSortingOrder = _renderer.sortingOrder;
        CreateOutline();
    }

    private void Start()
    {
        _initPos = transform.localPosition;
        _initSize = transform.localScale;
        _maxSize = transform.localScale * _maxIncreaseInSize;
    }

    private void OnDestroy()
    {
        transform.DOKill();
    }

    private void CreateOutline()
    {
        GameObject outlineGO = new("Outline");
        outlineGO.transform.SetParent(transform);
        outlineGO.transform.localPosition = Vector3.zero;
        outlineGO.transform.localScale = Vector3.one * _outlineScale;

        _outlineSR = outlineGO.AddComponent<SpriteRenderer>();
        _outlineSR.color = _outlineColor;
        _outlineSR.sortingLayerName = _renderer.sortingLayerName;
        _outlineSR.sortingOrder = _renderer.sortingOrder - 1;

        outlineGO.SetActive(false);
    }

    public void Setup(Card card)
    {
        _card = card;
        _renderer.sortingOrder = _baseSortingOrder;
        _outlineSR.sortingOrder = _baseSortingOrder - 1;
        _outlineSR.color = _outlineColor;
        SetOutline(false);
        ShowFront();
    }

    public void ShowFront()
    {
        if (_card == null || _card.cardDataSO == null) return;
        _renderer.sprite = _card.cardDataSO.artwork;
        _outlineSR.sprite = _card.cardDataSO.artwork;

        if (_card.cardDataSO.wasBought)
            _cardMaterial.SetFloat(HoloIntensityID, 0.7f);
    }

    public void ShowBack()
    {
        _renderer.sprite = flippedCardImage;
        _outlineSR.sprite = flippedCardImage;
        
        if (_card.cardDataSO.wasBought)
            _cardMaterial.SetFloat(HoloIntensityID, 0f);
    }

    public void SetSelected()
    {
        _canBeSelected = false;
        transform.DOKill();
        transform.DOScale(_tableSize, 0.15f).SetLink(gameObject);
        SetOutline(false);
        _particles.Play();
    }

    public void OnPointerEnter(PointerEventData eventData)
    {
        if (gameObject.layer != (int)Layers.Player) return;

        SetOutline(true);
        OnCardPointed_ChangeSize(true);
    }

    public void OnPointerExit(PointerEventData eventData)
    {
        if (gameObject.layer != (int)Layers.Player) return;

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
        if (_outlineSR != null)
            _outlineSR.gameObject.SetActive(visible);
    }

    private void OnCardPointed_ChangeSize(bool isPointerEnter)
    {
        if (!_canBeSelected) return;
        transform.DOKill();
        Vector3 goal = isPointerEnter ? _maxSize : _initSize;
        transform.DOScale(goal, _time).SetLink(gameObject);
    }

    public void SetForPlayer() => _canBeSelected = true;

    public void SetCardToWinner()
    {
        transform.DOKill();
        transform.localScale = _tableSize;
        _renderer.sortingOrder = _baseSortingOrder + 1;
        _outlineSR.sortingOrder = _baseSortingOrder;
        _outlineSR.color = _winnerOutlineColor;
        SetOutline(true);
        transform.DOPunchScale(_tableSize * 1.05f, 1f, 3, .35f).SetLink(gameObject);
    }

    public void CardDenied()
    {
        transform.DOKill();
        transform.localPosition = _initPos;

        Vector3 moveHor = UnityEngine.Random.value < 0.5f ? new(0.2f, 0f, 0f) : new(-0.2f, 0f, 0f);
        transform.DOPunchPosition(moveHor, 0.25f).SetLink(gameObject);
    }
}
