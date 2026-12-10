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

    public CardDataSO Data { get; private set; }

    private void Awake()
    {
        _btnBuy.onClick.AddListener(OnBuyClicked);
    }

    private void OnDestroy()
    {
        _btnBuy.onClick.RemoveListener(OnBuyClicked);
    }

    public void Setup(ShopManager shopManager, CardDataSO data, int cost)
    {
        _shopManager = shopManager;
        Data = data;
        _cardImage.sprite = data.artwork;
        _textName.text = data.name.Replace("CardDataSO", "");
        _textCost.text = "$" + cost;
    }

    private void OnBuyClicked() => _shopManager.BuyCard(this);
}
