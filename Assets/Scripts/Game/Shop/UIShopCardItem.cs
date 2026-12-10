using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class UIShopCardItem : MonoBehaviour
{
    [SerializeField] private Image _cardImage;
    [SerializeField] private TMP_Text _textName;
    [SerializeField] private TMP_Text _textCost;
    [SerializeField] private Button _btnBuy;

    private ShopCardItem _shopCardItem;

    private void Awake()
    {
        _btnBuy.onClick.AddListener(OnBuyClicked);
    }

    private void OnDestroy()
    {
        _btnBuy.onClick.RemoveListener(OnBuyClicked);
    }

    public void Setup(CardDataSO data, int cost, ShopCardItem shopCardItem)
    {
        _shopCardItem = shopCardItem;
        _cardImage.sprite = data.artwork;
        _textName.text = data.name.Replace("CardDataSO", "");
        _textCost.text = "$" + cost;
    }

    private void OnBuyClicked() => _shopCardItem.Buy();
}
