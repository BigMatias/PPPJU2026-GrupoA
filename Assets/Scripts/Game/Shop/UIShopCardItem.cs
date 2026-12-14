using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class UIShopCardItem : MonoBehaviour
{
    [SerializeField] private Image _cardImage;
    [SerializeField] private TMP_Text _textName;
    [SerializeField] private TMP_Text _textCost;
    [SerializeField] private Button _btnBuy;

    private ShopManager _shopManager;
    private int _cost;

    public CardDataSO Data { get; private set; }

    private void Awake()
    {
        _btnBuy.onClick.AddListener(OnBuyClicked);
    }

    private void OnEnable()
    {
        GameplayEvents.OnMoneyChanged += OnMoneyChanged;
    }

    private void OnDisable()
    {
        GameplayEvents.OnMoneyChanged -= OnMoneyChanged;
    }

    private void OnDestroy()
    {
        _btnBuy.onClick.RemoveListener(OnBuyClicked);
    }

    public void Setup(ShopManager shopManager, CardDataSO data, int cost)
    {
        _shopManager = shopManager;
        _cost = cost;
        Data = data;
        _cardImage.sprite = data.artwork;
        _textName.text = $"{data.value} DE {data.suit.ToString().ToUpper()}";
        _textCost.text = "$" + cost;
        OnMoneyChanged(0);
    }

    private void OnMoneyChanged(int money)
    {
        if (_shopManager != null)
            _btnBuy.interactable = _shopManager.CanAfford(_cost);
    }

    private void OnBuyClicked() => _shopManager.BuyCard(this);
}
