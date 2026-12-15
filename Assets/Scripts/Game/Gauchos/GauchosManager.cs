using System.Collections.Generic;
using UnityEngine;

public class GauchosManager : MonoBehaviour
{
    [SerializeField] private ScoreManager _scoreManager;
    [SerializeField] private int _maxGauchos = 4;

    private readonly List<GauchoInstance> _gauchos = new();
    private readonly GauchoContext _context = new();

    public IReadOnlyList<GauchoInstance> Gauchos => _gauchos;
    public bool CanAddGaucho => _gauchos.Count < _maxGauchos;

    private void Awake()
    {
        _context.scoreMng = _scoreManager;
    }

    public void AddGaucho(GauchoDataSO data, int stack = 0)
    {
        if (!CanAddGaucho)
            return;

        _gauchos.Add(new GauchoInstance(data) { stack = stack });
        GameplayEvents.RaiseGauchoAdded(data);
    }

    public bool RemoveGaucho(GauchoInstance gaucho)
    {
        if (!_gauchos.Remove(gaucho))
            return false;

        GameplayEvents.RaiseGauchoSold(gaucho.data);
        return true;
    }

    public void SetContext(Card playedCard = null, IReadOnlyList<Card> hand = null, bool? wonLastRound = null)
    {
        if (playedCard != null)
            _context.playedCard = playedCard;

        if (hand != null)
            _context.hand = hand;

        if (wonLastRound.HasValue)
            _context.wonLastRound = wonLastRound.Value;
    }

    public void Trigger(GauchoTrigger trigger)
    {
        if (trigger != GauchoTrigger.CardPlayed)
            _context.playedCard = null;

        for (int i = 0; i < _gauchos.Count; i++)
        {
            GauchoInstance gaucho = _gauchos[i];
            foreach (GauchoEffectSO effect in gaucho.data.effects)
            {
                if (effect.triggerEvent != trigger) continue;
                if (effect.oncePerHand && gaucho.activatedThisTurn) continue;

                if (!effect.Execute(_context, gaucho))
                    continue;

                GameplayEvents.RaiseGauchoActivated(i);
                if (effect.oncePerHand)
                    gaucho.activatedThisTurn = true;
            }
        }
    }

    public void ResetHandActivations()
    {
        foreach (GauchoInstance gaucho in _gauchos)
            gaucho.activatedThisTurn = false;
    }
}
