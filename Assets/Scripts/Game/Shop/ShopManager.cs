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
    [SerializeField] private RunManager _runManager;

    [Header("Gaucho Settings")]
    [SerializeField] private Transform _gauchosSectionParent;
    [SerializeField] private int _gauchoSlots = 3;
    [SerializeField] private int _rerollCost = 2;
    [SerializeField] private List<GauchoDataSO> _gauchosPool = new();

    [Header("Sell Settings")]
    [SerializeField] private Transform _ownedSectionParent;
    [SerializeField] [Range(0f, 1f)] private float _sellPercent = 0.5f;

    [Header("Card Settings")]
    [SerializeField] private Transform _cardsSectionParent;
    [SerializeField] private int _cardSlots = 2;
    [SerializeField] private int _minCardCost = 3;
    [SerializeField] private int _maxCardCost = 5;
    [SerializeField] private int _maxCardStrength = 14;
    [SerializeField] private List<CardDataSO> _cardsPool = new();
    [SerializeField] private GameObject _cardShopItemPrefab;

    private readonly List<UiShopItem> _showingGauchos = new();
    private readonly List<UiShopItem> _ownedGauchos = new();
    private readonly List<UIShopCardItem> _showingCards = new();

    public int RerollCost => _rerollCost;

    public CardDataSO FindCard(string id) => _cardsPool.Find(card => card.name == id);
    public GauchoDataSO FindGaucho(string id) => _gauchosPool.Find(gaucho => gaucho.name == id);

    public bool CanAfford(int cost) => _moneySystem.CurrentMoney >= cost;
    public bool CanBuyGaucho(GauchoDataSO data) => CanAfford(data.cost) && _gauchosManager.CanAddGaucho;

    public int GetSellPrice(GauchoDataSO data) => Mathf.FloorToInt(data.cost * _sellPercent);

    public List<string> GetGauchoOfferIds()
    {
        List<string> ids = new();
        foreach (UiShopItem item in _showingGauchos)
            ids.Add(item.Data.name);
        return ids;
    }

    public List<string> GetCardOfferIds()
    {
        List<string> ids = new();
        foreach (UIShopCardItem item in _showingCards)
            ids.Add(item.Data.name);
        return ids;
    }

    public void OpenShop(Action onContinue, string reward)
    {
        _uiShop.Open(onContinue, reward);
        FillShop(PickRandom(_gauchosPool, _gauchoSlots), PickRandom(_cardsPool, _cardSlots));
        FillOwnedGauchos();
    }

    public void OpenSavedShop(Action onContinue, List<GauchoDataSO> gauchoOffers, List<CardDataSO> cardOffers)
    {
        _uiShop.Open(onContinue, "");
        FillShop(gauchoOffers, cardOffers);
        FillOwnedGauchos();
    }

    public void CloseShop()
    {
        ClearOffers();
        ClearOwnedGauchos();
    }

    public void Reroll()
    {
        if (!_moneySystem.TrySpend(_rerollCost))
            return;

        ClearOffers();
        FillShop(PickRandom(_gauchosPool, _gauchoSlots), PickRandom(_cardsPool, _cardSlots));
        _runManager.SaveRun(true);
    }

    public void SellGaucho(UiShopItem item)
    {
        if (!_ownedGauchos.Contains(item) || !_gauchosManager.RemoveGaucho(item.Gaucho))
            return;

        int price = GetSellPrice(item.Data);
        _moneySystem.AddMoney(price);
        _uiShop.ShowMessage($"Gaucho vendido: +${price}");
        FillOwnedGauchos();
        _runManager.SaveRun(true);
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
        FillOwnedGauchos();
        _runManager.SaveRun(true);
    }

    public void BuyCard(UIShopCardItem item)
    {
        if (!_showingCards.Contains(item) || !_moneySystem.TrySpend(GetCardCost(item.Data)))
            return;

        _deck.AddCard(CreateBoughtCard(item.Data));
        _showingCards.Remove(item);
        Destroy(item.gameObject);
        _runManager.SaveRun(true);
    }

    public CardDataSO CreateBoughtCard(CardDataSO data)
    {
        CardDataSO boughtCard = Instantiate(data);
        boughtCard.name = data.name;
        boughtCard.wasBought = true;
        return boughtCard;
    }

    private void FillShop(List<GauchoDataSO> gauchoOffers, List<CardDataSO> cardOffers)
    {
        foreach (GauchoDataSO gaucho in gauchoOffers)
        {
            UiShopItem item = Instantiate(gaucho.prefabShop, _gauchosSectionParent).GetComponent<UiShopItem>();
            item.Setup(this, gaucho, _tooltip);
            _showingGauchos.Add(item);
        }

        foreach (CardDataSO card in cardOffers)
        {
            UIShopCardItem item = Instantiate(_cardShopItemPrefab, _cardsSectionParent).GetComponent<UIShopCardItem>();
            item.Setup(this, card, GetCardCost(card));
            _showingCards.Add(item);
        }
    }

    private void FillOwnedGauchos()
    {
        ClearOwnedGauchos();

        foreach (GauchoInstance gaucho in _gauchosManager.Gauchos)
        {
            UiShopItem item = Instantiate(gaucho.data.prefabShop, _ownedSectionParent).GetComponent<UiShopItem>();
            item.SetupForSale(this, gaucho, _tooltip);
            _ownedGauchos.Add(item);
        }
    }

    private void ClearOffers()
    {
        foreach (UiShopItem item in _showingGauchos)
            Destroy(item.gameObject);
        _showingGauchos.Clear();

        foreach (UIShopCardItem item in _showingCards)
            Destroy(item.gameObject);
        _showingCards.Clear();
    }

    private void ClearOwnedGauchos()
    {
        foreach (UiShopItem item in _ownedGauchos)
            Destroy(item.gameObject);
        _ownedGauchos.Clear();
    }

    private int GetCardCost(CardDataSO card)
    {
        float strength = (card.strength - 1f) / (_maxCardStrength - 1f);
        return Mathf.RoundToInt(Mathf.Lerp(_minCardCost, _maxCardCost, strength));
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
