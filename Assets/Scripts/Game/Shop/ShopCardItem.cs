using UnityEngine;

public class ShopCardItem : MonoBehaviour
{
    private ShopManager _shopManager;
    private CardShopSlot _slot;

    public void Setup(ShopManager shopManager, CardShopSlot slot)
    {
        _shopManager = shopManager;
        _slot = slot;
    }

    public void Buy() => _shopManager.BuyCard(_slot);
}
