using DG.Tweening;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

[RequireComponent(typeof(Button))]
public class UiShopItem : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler
{
    [SerializeField] private TMP_Text _textCost;
    [SerializeField] private TMP_Text _textName;
    [SerializeField] private float _hoverScale = 1.08f;

    private Button _btnBuy;
    private ShopManager _shopManager;
    private UiGauchoTooltip _tooltip;

    public GauchoDataSO Data { get; private set; }
    public GauchoInstance Gaucho { get; private set; }

    private void Awake()
    {
        _btnBuy = GetComponent<Button>();
        _btnBuy.onClick.AddListener(ButtonClicked);
    }

    private void OnEnable()
    {
        GameplayEvents.OnMoneyChanged += OnMoneyChanged;
        GameplayEvents.OnGauchoAdded += OnGauchoAdded;
        GameplayEvents.OnGauchoSold += OnGauchoAdded;
    }

    private void OnDisable()
    {
        GameplayEvents.OnMoneyChanged -= OnMoneyChanged;
        GameplayEvents.OnGauchoAdded -= OnGauchoAdded;
        GameplayEvents.OnGauchoSold -= OnGauchoAdded;
    }

    private void OnDestroy()
    {
        transform.DOKill();
        _btnBuy.onClick.RemoveListener(ButtonClicked);
        if (_tooltip != null)
            _tooltip.Hide();
    }

    public void Setup(ShopManager shopManager, GauchoDataSO data, UiGauchoTooltip tooltip)
    {
        _shopManager = shopManager;
        _tooltip = tooltip;
        Data = data;
        _btnBuy.image.sprite = data.sprite;
        _textCost.text = "$" + data.cost;
        _textName.text = data.jokerName;
        RefreshState();
    }

    public void SetupForSale(ShopManager shopManager, GauchoInstance gaucho, UiGauchoTooltip tooltip)
    {
        _shopManager = shopManager;
        _tooltip = tooltip;
        Gaucho = gaucho;
        Data = gaucho.data;
        _btnBuy.image.sprite = Data.sprite;
        _textCost.text = "VENDER $" + shopManager.GetSellPrice(Data);
        _textName.text = Data.jokerName;
    }

    public void OnPointerEnter(PointerEventData eventData)
    {
        transform.DOScale(_hoverScale, 0.15f).SetUpdate(true);
        _tooltip.Show(Data, (RectTransform)transform, Gaucho == null);
    }

    public void OnPointerExit(PointerEventData eventData)
    {
        transform.DOScale(1f, 0.15f).SetUpdate(true);
        _tooltip.Hide();
    }

    private void OnMoneyChanged(int money) => RefreshState();

    private void OnGauchoAdded(GauchoDataSO data) => RefreshState();

    private void RefreshState()
    {
        if (_shopManager != null && Gaucho == null)
            _btnBuy.interactable = _shopManager.CanBuyGaucho(Data);
    }

    private void ButtonClicked()
    {
        if (Gaucho != null)
            _shopManager.SellGaucho(this);
        else
            _shopManager.BuyGaucho(this);
    }
}
