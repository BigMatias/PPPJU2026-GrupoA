using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;

public class PlayerActions : MonoBehaviour
{
    public List<Card> playerHand = new List<Card>();
    public event Action<Card> OnCardPlayed;

    private GameManager _gm;
    private Camera _mainCamera;
    private bool _isPaused;
    private bool _isSwapMode;
    private CardDataSO _pendingSwapCard;

    private void Awake()
    {
        _mainCamera = Camera.main;
    }

    private void Start()
    {
        _gm = RunManager.Instance.GameManager;
        if (RunManager.Instance != null && RunManager.Instance.PauseManager != null)
            RunManager.Instance.PauseManager.OnChangePause += OnPauseChanged;
    }

    private void OnDisable()
    {
        if (RunManager.Instance != null && RunManager.Instance.PauseManager != null)
            RunManager.Instance.PauseManager.OnChangePause -= OnPauseChanged;
    }

    //private void Update()
    //{
    //    if (_gm == null || _isPaused) return;
    //    if (EventSystem.current != null && EventSystem.current.IsPointerOverGameObject()) return;
    //    if (!Input.GetMouseButtonDown(0)) return;

    //    Vector2 mousePos = _mainCamera.ScreenToWorldPoint(Input.mousePosition);
    //    RaycastHit2D hit = Physics2D.Raycast(mousePos, Vector2.zero);

    //    if (hit.collider == null) return;
    //    if (hit.collider.gameObject.layer != (int)Layers.Player) return;
    //    if (!hit.collider.TryGetComponent<CardView>(out var cardView)) return;

    //    if (_isSwapMode)
    //    {
    //        ExecuteSwap(cardView.card);
    //    }
    //    else
    //    {
    //        if (_gm.CurrentState != GameState.PlayerTurn || _gm.CurrentCall != CallType.None)
    //        {
    //            cardView.CardDenided();
    //            return;
    //        }

    //        cardView.SetSelected();
    //        playerHand.Remove(cardView.card);
    //        OnCardPlayed?.Invoke(cardView.card);
    //    }
    //}

    private void HandleCardClicked(CardView cardView)
    {
        if (!_gm || _isPaused) return;
        if (!cardView || cardView.card == null) return;

        if (_isSwapMode)
            ExecuteSwap(cardView.card);
        else
        {
            if (_gm.CurrentState != GameState.PlayerTurn || _gm.CurrentCall != CallType.None)
            {
                cardView.CardDenided();
                return;
            }

            UnsubscribeCard(cardView.card);
            cardView.SetSelected();
            playerHand.Remove(cardView.card);
            OnCardPlayed?.Invoke(cardView.card);
        }
    }

    public void AddCard(Card card)
    {
        playerHand.Add(card);
        SubscribeCard(card);
    }

    public void ClearHand()
    {
        foreach (Card card in playerHand)
            UnsubscribeCard(card);

        playerHand.Clear();
    }

    public void ReplaceCard(Card oldCard, Card newCard)
    {
        int idx = playerHand.IndexOf(oldCard);
        if (idx >= 0)
        {
            UnsubscribeCard(oldCard);
            playerHand[idx] = newCard;
            SubscribeCard(newCard);
        }
    }

    private void SubscribeCard(Card card)
    {
        if (card?.cardGO != null && card.cardGO.TryGetComponent<CardView>(out var view))
        {
            view.OnCardClicked -= HandleCardClicked;
            view.OnCardClicked += HandleCardClicked;
        }
    }

    private void UnsubscribeCard(Card card)
    {
        if (card?.cardGO != null && card.cardGO.TryGetComponent(out CardView view))
        {
            view.OnCardClicked -= HandleCardClicked;
        }
    }

    public void SetSwapMode(bool active, CardDataSO pendingCard)
    {
        _isSwapMode = active;
        _pendingSwapCard = pendingCard;
    }

    private void ExecuteSwap(Card cardToReplace)
    {
        if (_pendingSwapCard == null) return;

        Hand hand = RunManager.Instance.GameManager.GetComponent<Hand>();
        if (hand == null)
            hand = FindFirstObjectByType<Hand>(); 

        bool success = hand.SwapPlayerCard(cardToReplace, _pendingSwapCard);
        if (success)
        {
            RunManager.Instance.CardSwapManager.ClearPendingCard();
            _isSwapMode = false;
            _pendingSwapCard = null;
        }
    }

    private void OnPauseChanged(bool isPaused) => _isPaused = isPaused;
}