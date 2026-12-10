using TMPro;
using UnityEngine;
using UnityEngine.UI;

[RequireComponent(typeof(Button))]
public class UiShopItem : MonoBehaviour
{
    [SerializeField] private TMP_Text _textCost;
    [SerializeField] private TMP_Text _textName;

    private Button _btnBuy;
    private ShopItem _shopItem;

    private void Awake()
    {
        _btnBuy = GetComponent<Button>();
        _btnBuy.onClick.AddListener(ButtonClicked);
    }

    private void OnDestroy()
    {
        _btnBuy.onClick.RemoveListener(ButtonClicked);
    }

    public void Setup(GauchoDataSO data, ShopItem shopItem)
    {
        _shopItem = shopItem;
        _btnBuy.image.sprite = data.sprite;
        _textCost.text = "$" + data.cost;
        _textName.text = data.name;
    }

    private void ButtonClicked() => _shopItem.Buy();
}
