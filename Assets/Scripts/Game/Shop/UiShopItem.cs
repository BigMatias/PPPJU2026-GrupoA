using TMPro;
using UnityEngine;
using UnityEngine.UI;

[RequireComponent(typeof(Button))]
public class UiShopItem : MonoBehaviour
{
    [SerializeField] private TMP_Text _textCost;
    [SerializeField] private TMP_Text _textName;

    private Button _btnBuy;
    private ShopManager _shopManager;

    public GauchoDataSO Data { get; private set; }

    private void Awake()
    {
        _btnBuy = GetComponent<Button>();
        _btnBuy.onClick.AddListener(ButtonClicked);
    }

    private void OnDestroy()
    {
        _btnBuy.onClick.RemoveListener(ButtonClicked);
    }

    public void Setup(ShopManager shopManager, GauchoDataSO data)
    {
        _shopManager = shopManager;
        Data = data;
        _btnBuy.image.sprite = data.sprite;
        _textCost.text = "$" + data.cost;
        _textName.text = data.name;
    }

    private void ButtonClicked() => _shopManager.BuyGaucho(this);
}
