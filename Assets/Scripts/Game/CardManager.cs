using System.Collections.Generic;
using UnityEngine;

public class CardManager : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private GameManager _gm;
    [SerializeField] private ScoreManager _scoreManager;
    [SerializeField] private GauchosManager _gauchosManager;
    [SerializeField] private Hand _hand;

    [Header("Sounds")]
    [SerializeField] private AudioClip _cardPlaceSound;

    private readonly List<RoundWon> _roundResults = new();
    private Card _playerCardPlayed;
    private Card _enemyCardPlayed;
    private bool _playerIsMano;

    public bool PlayerIsMano => _playerIsMano;

    public bool IsFirstRound() => _roundResults.Count == 0;

    public void ResetHand(bool playerIsMano)
    {
        _roundResults.Clear();
        _playerCardPlayed = null;
        _enemyCardPlayed = null;
        _playerIsMano = playerIsMano;
    }

    public void PlayerPlaysCard(Card card)
    {
        if (_playerCardPlayed != null)
            return;

        List<Card> handBeforePlaying = new(_hand.PlayerHand);
        if (!_hand.PlayPlayerCard(card))
            return;

        _playerCardPlayed = card;
        _scoreManager.AddCardPoints(card);

        _gauchosManager.SetContext(playedCard: card, hand: handBeforePlaying);
        _gauchosManager.Trigger(GauchoTrigger.CardPlayed);

        AfterCardPlayed();
    }

    public void EnemyPlaysCard(Card card)
    {
        if (_enemyCardPlayed != null || !_hand.PlayEnemyCard(card))
            return;

        _enemyCardPlayed = card;
        AfterCardPlayed();
    }

    private void AfterCardPlayed()
    {
        AudioEvents.RaisePlaySFX(_cardPlaceSound);

        if (_enemyCardPlayed == null)
            _gm.StartEnemyTurn();
        else if (_playerCardPlayed == null)
            _gm.StartPlayerTurn();
        else
            ResolveRound();
    }

    private void ResolveRound()
    {
        int playerStrength = _playerCardPlayed.cardDataSO.strength;
        int enemyStrength = _enemyCardPlayed.cardDataSO.strength;

        RoundWon result = RoundWon.Tie;
        Card winningCard = null;

        if (playerStrength > enemyStrength)
        {
            result = RoundWon.Player;
            winningCard = _playerCardPlayed;
        }
        else if (enemyStrength > playerStrength)
        {
            result = RoundWon.Enemy;
            winningCard = _enemyCardPlayed;
        }

        if (winningCard != null)
            winningCard.cardGO.GetComponent<CardView>().SetCardToWinner();

        if (result == RoundWon.Player)
            _scoreManager.AddRoundWonCardPoints(_playerCardPlayed);

        _roundResults.Add(result);
        _playerCardPlayed = null;
        _enemyCardPlayed = null;

        GameplayEvents.RaiseCardRoundResolved(result);

        if (TryGetHandWinner(out bool playerWon))
        {
            _gm.EndRound(playerWon);
            return;
        }

        bool playerLeads = result == RoundWon.Player || (result == RoundWon.Tie && _playerIsMano);
        if (playerLeads)
            _gm.StartPlayerTurn();
        else
            _gm.StartEnemyTurn();
    }

    private bool TryGetHandWinner(out bool playerWon)
    {
        int playerRounds = _roundResults.FindAll(round => round == RoundWon.Player).Count;
        int enemyRounds = _roundResults.FindAll(round => round == RoundWon.Enemy).Count;
        RoundWon first = _roundResults[0];
        RoundWon last = _roundResults[_roundResults.Count - 1];

        playerWon = false;

        if (playerRounds >= 2 || enemyRounds >= 2)
        {
            playerWon = playerRounds >= 2;
            return true;
        }

        if (_roundResults.Count >= 2 && first == RoundWon.Tie && last != RoundWon.Tie)
        {
            playerWon = last == RoundWon.Player;
            return true;
        }

        if (_roundResults.Count >= 2 && first != RoundWon.Tie && last == RoundWon.Tie)
        {
            playerWon = first == RoundWon.Player;
            return true;
        }

        if (_roundResults.Count >= 3)
        {
            playerWon = _playerIsMano;
            return true;
        }

        return false;
    }
}
