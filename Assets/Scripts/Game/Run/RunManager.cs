using System.Collections.Generic;
using UnityEngine;

[RequireComponent(typeof(GauchosManager), typeof(ShopManager), typeof(MoneySystem))]
[RequireComponent(typeof(RoundManager), typeof(ScoreManager), typeof(GameManager))]
[RequireComponent(typeof(TrucoManager), typeof(EnvidoManager), typeof(PauseManager))]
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

        foreach (CardDataSO card in _deck.Cards)
            data.deck.Add(card.name);

        foreach (GauchoInstance gaucho in _gauchosManager.Gauchos)
            data.gauchos.Add(new SaveData.GauchoSave { id = gaucho.data.name, stack = gaucho.stack });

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

        List<GauchoDataSO> gauchos = new();
        foreach (SaveData.GauchoSave gaucho in data.gauchos)
        {
            GauchoDataSO gauchoData = _shopManager.FindGaucho(gaucho.id);
            if (gauchoData == null)
                return RejectSave($"gaucho desconocido '{gaucho.id}'");
            gauchos.Add(gauchoData);
        }

        _deck.SetCards(cards);
        for (int i = 0; i < gauchos.Count; i++)
            _gauchosManager.AddGaucho(gauchos[i], data.gauchos[i].stack);

        _moneySystem.SetMoney(data.money);
        _gameManager.SetHandsPlayed(data.handsPlayedThisRun);
        _roundManager.ContinueRun(data);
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
