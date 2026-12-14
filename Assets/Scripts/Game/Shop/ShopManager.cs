using System;
using System.Collections.Generic;
using UnityEngine;

public class ShopManager : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private UIShop _uiShop;
    [SerializeField] private MoneySystem _moneySystem;
    [SerializeField] private GauchosManager _gauchosManager;
    [SerializeField] private Deck _deck;
    [SerializeField] private UiGauchoTooltip _tooltip;

    [Header("Gaucho Settings")]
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

    private readonly List<UiShopItem> _showingGauchos = new();
    private readonly List<UIShopCardItem> _showingCards = new();

    public CardDataSO FindCard(string id) => _cardsPool.Find(card => card.name == id);
    public GauchoDataSO FindGaucho(string id) => _gauchosPool.Find(gaucho => gaucho.name == id);

    public bool CanAfford(int cost) => _moneySystem.CurrentMoney >= cost;
    public bool CanBuyGaucho(GauchoDataSO data) => CanAfford(data.cost) && _gauchosManager.CanAddGaucho;

    public void OpenShop(Action onContinue)
    {
        _uiShop.Open(onContinue);
        FillShop();
    }

    public void CloseShop()
    {
        foreach (UiShopItem item in _showingGauchos)
            Destroy(item.gameObject);
        _showingGauchos.Clear();

        foreach (UIShopCardItem item in _showingCards)
            Destroy(item.gameObject);
        _showingCards.Clear();
    }

    public void Reroll()
    {
        if (!_moneySystem.TrySpend(_rerollCost))
            return;

        CloseShop();
        FillShop();
    }

    public void BuyGaucho(UiShopItem item)
    {
        if (!_showingGauchos.Contains(item) || !_gauchosManager.CanAddGaucho)
            return;

        if (!_moneySystem.TrySpend(item.Data.cost))
            return;

        _gauchosManager.AddGaucho(item.Data);
        _showingGauchos.Remove(item);
        Destroy(item.gameObject);
    }

    public void BuyCard(UIShopCardItem item)
    {
        if (!_showingCards.Contains(item) || !_moneySystem.TrySpend(_baseCardCost))
            return;

        _deck.AddCard(item.Data);
        _showingCards.Remove(item);
        Destroy(item.gameObject);
    }

    private void FillShop()
    {
        foreach (GauchoDataSO gaucho in PickRandom(_gauchosPool, _gauchoSlots))
        {
            UiShopItem item = Instantiate(gaucho.prefabShop, _gauchosSectionParent).GetComponent<UiShopItem>();
            item.Setup(this, gaucho, _tooltip);
            _showingGauchos.Add(item);
        }

        foreach (CardDataSO card in PickRandom(_cardsPool, _cardSlots))
        {
            UIShopCardItem item = Instantiate(_cardShopItemPrefab, _cardsSectionParent).GetComponent<UIShopCardItem>();
            item.Setup(this, card, _baseCardCost);
            _showingCards.Add(item);
        }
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
}
