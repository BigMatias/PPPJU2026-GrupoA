using UnityEngine;

public class EnemyAI : MonoBehaviour
{
    [SerializeField] private GameManager _gm;
    [SerializeField] private Hand _hand;
    [SerializeField] private TrucoManager _trucoManager;
    [SerializeField] private EnvidoManager _envidoManager;

    [Header("Turn decisions (0-100)")]
    [SerializeField] private int _playCardChance = 40;
    [SerializeField] private int _singTrucoThreshold = 60;
    [SerializeField] private int _singEnvidoThreshold = 80;

    [Header("Call responses (0-100)")]
    [SerializeField] private int _rejectChance = 30;
    [SerializeField] private int _acceptThreshold = 70;
    [SerializeField] private int _envidoFirstChance = 30;

    public void TakeAction()
    {
        if (_gm.HasPendingCall(CallType.Truco, CallOwner.Player))
            RespondToTruco();
        else if (_gm.HasPendingCall(CallType.Envido, CallOwner.Player))
            RespondToEnvido();
        else
            TakeTurn();
    }

    private void TakeTurn()
    {
        int decision = Random.Range(0, 100);

        if (decision < _playCardChance)
            PlayCard();
        else if (decision < _singTrucoThreshold && _trucoManager.CanSing(CallOwner.Enemy))
            _trucoManager.Sing(CallOwner.Enemy);
        else if (decision < _singEnvidoThreshold && _envidoManager.CanSing(CallOwner.Enemy, EnvidoState.Envido))
            SingEnvido();
        else
            PlayCard();
    }

    private void RespondToTruco()
    {
        if (Random.Range(0, 100) < _envidoFirstChance && _envidoManager.CanSing(CallOwner.Enemy, EnvidoState.Envido))
        {
            SingEnvido();
            return;
        }

        int decision = Random.Range(0, 100);

        if (decision < _rejectChance)
            _gm.DenyCall(CallOwner.Enemy);
        else if (decision >= _acceptThreshold && _trucoManager.CanRaise(CallOwner.Enemy))
            _trucoManager.Raise(CallOwner.Enemy);
        else
            _gm.AcceptCall(CallOwner.Enemy);
    }

    private void RespondToEnvido()
    {
        int decision = Random.Range(0, 100);

        if (decision < _rejectChance)
        {
            _gm.DenyCall(CallOwner.Enemy);
            return;
        }

        EnvidoState raise = GetEnvidoRaise(_envidoManager.EnvidoState);
        if (decision >= _acceptThreshold && _envidoManager.CanSing(CallOwner.Enemy, raise))
            _envidoManager.Sing(CallOwner.Enemy, raise);
        else
            _gm.AcceptCall(CallOwner.Enemy);
    }

    private EnvidoState GetEnvidoRaise(EnvidoState current) => current switch
    {
        EnvidoState.Envido => Random.value < 0.5f ? EnvidoState.EnvidoEnvido : EnvidoState.RealEnvido,
        EnvidoState.EnvidoEnvido => EnvidoState.RealEnvido,
        EnvidoState.RealEnvido => EnvidoState.FaltaEnvido,
        _ => EnvidoState.None
    };

    private void SingEnvido()
    {
        EnvidoState[] options = { EnvidoState.Envido, EnvidoState.RealEnvido, EnvidoState.FaltaEnvido };
        _envidoManager.Sing(CallOwner.Enemy, options[Random.Range(0, options.Length)]);
    }

    private void PlayCard()
    {
        if (_hand.EnemyHand.Count == 0)
            return;

        Card card = _hand.EnemyHand[Random.Range(0, _hand.EnemyHand.Count)];
        _gm.EnemyPlaysCard(card);
    }
}
