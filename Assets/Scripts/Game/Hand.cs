using System;
using System.Collections.Generic;
using UnityEngine;

public class Hand : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private Deck deck;

    [Header("UI")]
    [SerializeField] private GameObject cardPrefab;
    [SerializeField] private Transform[] playerHandContainers;
    [SerializeField] private Transform[] playerPlayedCardContainers;
    [SerializeField] private Transform[] enemyHandContainers;
    [SerializeField] private Transform[] enemyPlayedCardContainers;

    public event Action<CardView> OnPlayerCardClicked;

    private readonly List<Card> _playerHand = new();
    private readonly List<Card> _enemyHand = new();
    private readonly List<Card> _initialPlayerHand = new();
    private readonly List<Card> _initialEnemyHand = new();
    private readonly List<Card> _playerPlayedCards = new();
    private readonly List<Card> _enemyPlayedCards = new();

    public IReadOnlyList<Card> PlayerHand => _playerHand;
    public IReadOnlyList<Card> EnemyHand => _enemyHand;
    public IReadOnlyList<Card> InitialPlayerHand => _initialPlayerHand;
    public IReadOnlyList<Card> InitialEnemyHand => _initialEnemyHand;

    public void DealCards()
    {
        ClearTable();

        for (int i = 0; i < playerHandContainers.Length; i++)
        {
            Card playerCard = CreateCard(playerHandContainers[i], true);
            _playerHand.Add(playerCard);
            _initialPlayerHand.Add(playerCard);

            Card enemyCard = CreateCard(enemyHandContainers[i], false);
            _enemyHand.Add(enemyCard);
            _initialEnemyHand.Add(enemyCard);
        }
    }

    public bool PlayPlayerCard(Card card) => MoveCardToTable(card, _playerHand, _playerPlayedCards, playerPlayedCardContainers);

    public bool PlayEnemyCard(Card card) => MoveCardToTable(card, _enemyHand, _enemyPlayedCards, enemyPlayedCardContainers);

    private void ClearTable()
    {
        DiscardCards(_initialPlayerHand);
        DiscardCards(_initialEnemyHand);

        _playerHand.Clear();
        _enemyHand.Clear();
        _playerPlayedCards.Clear();
        _enemyPlayedCards.Clear();
    }

    private void DiscardCards(List<Card> cards)
    {
        foreach (Card card in cards)
        {
            deck.Discard(card.cardDataSO);
            if (card.cardGO != null)
                Destroy(card.cardGO);
        }
        cards.Clear();
    }

    private Card CreateCard(Transform container, bool isPlayer)
    {
        Card card = new Card(deck.DrawCardData());

        GameObject cardGO = Instantiate(cardPrefab, container);
        CardView view = cardGO.GetComponent<CardView>();
        card.cardGO = cardGO;
        view.Setup(card);

        if (isPlayer)
        {
            cardGO.layer = (int)Layers.Player;
            view.SetForPlayer();
            view.OnCardClicked += HandlePlayerCardClicked;
        }
        else
        {
            cardGO.layer = (int)Layers.None;
            view.ShowBack();
        }

        return card;
    }

    private void HandlePlayerCardClicked(CardView view) => OnPlayerCardClicked?.Invoke(view);

    private bool MoveCardToTable(Card card, List<Card> hand, List<Card> playedCards, Transform[] slots)
    {
        if (playedCards.Count >= slots.Length || !hand.Remove(card))
            return false;

        Transform slot = slots[playedCards.Count];
        playedCards.Add(card);

        Transform cardTransform = card.cardGO.transform;
        cardTransform.SetParent(slot);
        cardTransform.localPosition = Vector3.zero;
        cardTransform.localRotation = Quaternion.identity;
        card.cardGO.layer = (int)Layers.None;

        CardView view = card.cardGO.GetComponent<CardView>();
        view.ShowFront();
        view.SetSelected();
        return true;
    }
}
