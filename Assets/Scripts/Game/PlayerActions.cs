using UnityEngine;

public class PlayerActions : MonoBehaviour
{
    [SerializeField] private GameManager _gameManager;
    [SerializeField] private Hand _hand;

    private void OnEnable()
    {
        _hand.OnPlayerCardClicked += HandleCardClicked;
    }

    private void OnDisable()
    {
        _hand.OnPlayerCardClicked -= HandleCardClicked;
    }

    private void HandleCardClicked(CardView cardView)
    {
        if (_gameManager.IsPaused)
            return;

        if (!_gameManager.CanPlayCard())
        {
            cardView.CardDenied();
            return;
        }

        _gameManager.PlayerPlaysCard(cardView.card);
    }
}
