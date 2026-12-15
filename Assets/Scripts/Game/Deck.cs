using System.Collections.Generic;
using UnityEngine;

public class Deck : MonoBehaviour
{
    [SerializeField] private List<CardDataSO> startingDeck;

    private readonly List<CardDataSO> _cards = new();
    private readonly List<CardDataSO> _drawPile = new();
    private readonly List<CardDataSO> _discardPile = new();

    public IReadOnlyList<CardDataSO> Cards => _cards;
    public IReadOnlyList<CardDataSO> DrawPile => _drawPile;

    private void Awake()
    {
        SetCards(startingDeck);
    }

    public void SetCards(IEnumerable<CardDataSO> cards)
    {
        _cards.Clear();
        _cards.AddRange(cards);

        _discardPile.Clear();
        _drawPile.Clear();
        _drawPile.AddRange(_cards);
        Shuffle(_drawPile);
    }

    public void RestoreDrawPile(List<int> drawOrder)
    {
        _drawPile.Clear();
        _discardPile.Clear();
        _discardPile.AddRange(_cards);

        foreach (int index in drawOrder)
        {
            _drawPile.Add(_cards[index]);
            _discardPile.Remove(_cards[index]);
        }
    }

    public CardDataSO FindStartingCard(string id) => startingDeck.Find(card => card.name == id);

    public CardDataSO DrawCardData()
    {
        if (_drawPile.Count == 0)
            Reshuffle();

        CardDataSO data = _drawPile[0];
        _drawPile.RemoveAt(0);
        return data;
    }

    public void Discard(CardDataSO cardData) => _discardPile.Add(cardData);

    public void AddCard(CardDataSO cardData)
    {
        _cards.Add(cardData);
        _drawPile.Add(cardData);
    }

    private void Reshuffle()
    {
        _drawPile.AddRange(_discardPile);
        _discardPile.Clear();
        Shuffle(_drawPile);
    }

    private void Shuffle(List<CardDataSO> list)
    {
        for (int i = 0; i < list.Count; i++)
        {
            int rand = Random.Range(i, list.Count);
            (list[i], list[rand]) = (list[rand], list[i]);
        }
    }
}
