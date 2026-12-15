using System.Collections.Generic;
using UnityEngine;

public class RunManager : MonoBehaviour
{
    [SerializeField] private Deck _deck;
    [SerializeField] private GameManager _gameManager;
    [SerializeField] private RoundManager _roundManager;
    [SerializeField] private ScoreManager _scoreManager;
    [SerializeField] private MoneySystem _moneySystem;
    [SerializeField] private GauchosManager _gauchosManager;
    [SerializeField] private ShopManager _shopManager;

    private void OnEnable()
    {
        GameplayEvents.OnRunWon += DeleteSave;
        GameplayEvents.OnRunLost += DeleteSave;
    }

    private void OnDisable()
    {
        GameplayEvents.OnRunWon -= DeleteSave;
        GameplayEvents.OnRunLost -= DeleteSave;
    }

    private void Start()
    {
        bool continueRequested = SaveManager.ContinueRequested;
        SaveManager.ContinueRequested = false;

        if (continueRequested && SaveManager.TryLoad(out SaveData data) && TryContinueRun(data))
            return;

        _moneySystem.SetMoney(0);
        _roundManager.StartRun();
    }

    public void SaveRun(bool inShop)
    {
        SaveData data = new()
        {
            chico = _roundManager.CurrentChico,
            mesa = _roundManager.CurrentMesa,
            handsPlayedThisMesa = _roundManager.HandsPlayedThisMesa,
            handsPlayedThisRun = _gameManager.HandsPlayed,
            mesaScore = _scoreManager.CurrentScore,
            money = _moneySystem.CurrentMoney,
            inShop = inShop
        };

        List<CardDataSO> savedCards = new();
        foreach (CardDataSO card in _deck.Cards)
        {
            if (card.wasBought)
                continue;
            data.deck.Add(card.name);
            savedCards.Add(card);
        }

        foreach (CardDataSO card in _deck.Cards)
        {
            if (!card.wasBought)
                continue;
            data.boughtCards.Add(card.name);
            savedCards.Add(card);
        }

        foreach (CardDataSO card in _deck.DrawPile)
            data.drawPile.Add(savedCards.IndexOf(card));

        foreach (GauchoInstance gaucho in _gauchosManager.Gauchos)
            data.gauchos.Add(new SaveData.GauchoSave { id = gaucho.data.name, stack = gaucho.stack });

        if (inShop)
        {
            data.shopGauchos = _shopManager.GetGauchoOfferIds();
            data.shopCards = _shopManager.GetCardOfferIds();
        }

        SaveManager.Save(data);
    }

    private bool TryContinueRun(SaveData data)
    {
        List<CardDataSO> cards = new();
        foreach (string id in data.deck)
        {
            CardDataSO card = _deck.FindStartingCard(id) ?? _shopManager.FindCard(id);
            if (card == null)
                return RejectSave($"carta desconocida '{id}'");
            cards.Add(card);
        }

        foreach (string id in data.boughtCards)
        {
            CardDataSO card = _shopManager.FindCard(id);
            if (card == null)
                return RejectSave($"carta comprada desconocida '{id}'");
            cards.Add(_shopManager.CreateBoughtCard(card));
        }

        List<GauchoDataSO> gauchos = new();
        foreach (SaveData.GauchoSave gaucho in data.gauchos)
        {
            GauchoDataSO gauchoData = _shopManager.FindGaucho(gaucho.id);
            if (gauchoData == null)
                return RejectSave($"gaucho desconocido '{gaucho.id}'");
            gauchos.Add(gauchoData);
        }

        List<GauchoDataSO> gauchoOffers = new();
        foreach (string id in data.shopGauchos)
        {
            GauchoDataSO gauchoData = _shopManager.FindGaucho(id);
            if (gauchoData == null)
                return RejectSave($"gaucho desconocido en la tienda '{id}'");
            gauchoOffers.Add(gauchoData);
        }

        List<CardDataSO> cardOffers = new();
        foreach (string id in data.shopCards)
        {
            CardDataSO card = _shopManager.FindCard(id);
            if (card == null)
                return RejectSave($"carta desconocida en la tienda '{id}'");
            cardOffers.Add(card);
        }

        foreach (int index in data.drawPile)
        {
            if (index < 0 || index >= cards.Count)
                return RejectSave($"carta del mazo fuera de rango '{index}'");
        }

        _deck.SetCards(cards);
        if (data.drawPile.Count > 0)
            _deck.RestoreDrawPile(data.drawPile);
        for (int i = 0; i < gauchos.Count; i++)
            _gauchosManager.AddGaucho(gauchos[i], data.gauchos[i].stack);

        _moneySystem.SetMoney(data.money);
        _gameManager.SetHandsPlayed(data.handsPlayedThisRun);
        _roundManager.ContinueRun(data, gauchoOffers, cardOffers);
        return true;
    }

    private bool RejectSave(string reason)
    {
        Debug.LogWarning($"No se pudo cargar el guardado: {reason}. Se inicia una partida nueva.");
        SaveManager.Delete();
        return false;
    }

    private void DeleteSave() => SaveManager.Delete();
}
