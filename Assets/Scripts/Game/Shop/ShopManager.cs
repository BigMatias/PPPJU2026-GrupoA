using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Serialization;

public class ShopManager : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private UIShop _uiShop;
    [SerializeField] private MoneySystem _moneySystem;
    [SerializeField] private GauchosManager _gauchosManager;
    [SerializeField] private Deck _deck;

    [Header("Gaucho Settings")]
    [FormerlySerializedAs("_gauchossSectionParent")]
    [SerializeField] private Transform _gauchosSectionParent;
    [SerializeField] private int _gauchoSlots = 3;
    [SerializeField] private int _rerollCost = 5;
    [SerializeField] private List<GauchoDataSO> _gauchosPool = new();

    [Header("Card Settings")]
    [SerializeField] private Transform _cardsSectionParent;
    [SerializeField] private int _cardSlots = 2;
    [SerializeField] private int _baseCardCost = 5;
    [SerializeField] private List<CardDataSO> _cardsPool = new();
    [SerializeField] private GameObject _cardShopItemPrefab;

    private readonly List<ShopGauchoSlot> _showingGauchos = new();
    private readonly List<CardShopSlot> _showingCards = new();

    public CardDataSO FindCard(string id) => _cardsPool.Find(card => card.name == id);
    public GauchoDataSO FindGaucho(string id) => _gauchosPool.Find(gaucho => gaucho.name == id);

    public void OpenShop(Action onContinue)
    {
        _uiShop.Open(onContinue);
        FillShop();
    }

    public void CloseShop()
    {
        foreach (ShopGauchoSlot slot in _showingGauchos)
            if (slot.go != null) Destroy(slot.go);
        _showingGauchos.Clear();

        foreach (CardShopSlot slot in _showingCards)
            if (slot.go != null) Destroy(slot.go);
        _showingCards.Clear();
    }

    public void Reroll()
    {
        if (!_moneySystem.TrySpend(_rerollCost))
            return;

        CloseShop();
        FillShop();
    }

    public void BuyGaucho(ShopGauchoSlot slot)
    {
        if (!_showingGauchos.Contains(slot) || !_gauchosManager.CanAddGaucho)
            return;

        if (!_moneySystem.TrySpend(slot.data.cost))
            return;

        _gauchosManager.AddGaucho(slot.data);
        RemoveSlot(_showingGauchos, slot, slot.go);
    }

    public void BuyCard(CardShopSlot slot)
    {
        if (!_showingCards.Contains(slot) || !_moneySystem.TrySpend(slot.cost))
            return;

        _deck.AddCard(slot.data);
        RemoveSlot(_showingCards, slot, slot.go);
    }

    private void FillShop()
    {
        foreach (GauchoDataSO gaucho in PickRandom(_gauchosPool, _gauchoSlots))
            ShowGaucho(gaucho);

        foreach (CardDataSO card in PickRandom(_cardsPool, _cardSlots))
            ShowCard(card);
    }

    private List<T> PickRandom<T>(List<T> pool, int amount)
    {
        List<T> available = new(pool);
        List<T> picked = new();
        while (picked.Count < amount && available.Count > 0)
        {
            int rand = UnityEngine.Random.Range(0, available.Count);
            picked.Add(available[rand]);
            available.RemoveAt(rand);
        }
        return picked;
    }

    private void ShowGaucho(GauchoDataSO gaucho)
    {
        GameObject go = Instantiate(gaucho.prefabShop, _gauchosSectionParent);
        ShopGauchoSlot slot = new() { data = gaucho, go = go };
        _showingGauchos.Add(slot);

        ShopItem shopItem = go.GetComponent<ShopItem>();
        shopItem.Setup(this, slot);
        go.GetComponent<UiShopItem>().Setup(gaucho, shopItem);
    }

    private void ShowCard(CardDataSO cardData)
    {
        GameObject go = Instantiate(_cardShopItemPrefab, _cardsSectionParent);
        CardShopSlot slot = new() { data = cardData, go = go, cost = _baseCardCost };
        _showingCards.Add(slot);

        ShopCardItem shopCardItem = go.GetComponent<ShopCardItem>();
        shopCardItem.Setup(this, slot);
        go.GetComponent<UIShopCardItem>().Setup(cardData, _baseCardCost, shopCardItem);
    }

    private void RemoveSlot<T>(List<T> slots, T slot, GameObject go)
    {
        slots.Remove(slot);
        if (go != null)
            Destroy(go);
    }
}
