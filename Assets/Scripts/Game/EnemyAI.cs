using UnityEngine;

public class EnemyAI : MonoBehaviour
{
    [SerializeField] private Hand _hand;

    [Header("Turn decisions (0-100)")]
    [SerializeField] private int _playCardChance = 40;
    [SerializeField] private int _singTrucoThreshold = 60;
    [SerializeField] private int _singEnvidoThreshold = 80;

    [Header("Call responses (0-100)")]
    [SerializeField] private int _rejectChance = 30;
    [SerializeField] private int _acceptThreshold = 70;
    [SerializeField] private int _envidoFirstChance = 30;

    public void TakeAction(GameManager gm)
    {
        if (gm.HasPendingCall(CallType.Truco, CallOwner.Player))
            RespondToTruco(gm);
        else if (gm.HasPendingCall(CallType.Envido, CallOwner.Player))
            RespondToEnvido(gm);
        else
            TakeTurn(gm);
    }

    private void TakeTurn(GameManager gm)
    {
        int decision = Random.Range(0, 100);

        if (decision < _playCardChance)
            PlayCard(gm);
        else if (decision < _singTrucoThreshold && gm.CanSingTruco(CallOwner.Enemy))
            gm.EnemySingsTruco();
        else if (decision < _singEnvidoThreshold && gm.CanSingEnvido(CallOwner.Enemy, EnvidoState.Envido))
            SingEnvido(gm);
        else
            PlayCard(gm);
    }

    private void RespondToTruco(GameManager gm)
    {
        if (Random.Range(0, 100) < _envidoFirstChance && gm.CanSingEnvido(CallOwner.Enemy, EnvidoState.Envido))
        {
            SingEnvido(gm);
            return;
        }

        int decision = Random.Range(0, 100);

        if (decision < _rejectChance)
            gm.EnemyFolds();
        else if (decision >= _acceptThreshold && gm.CanRaiseTruco(CallOwner.Enemy))
            gm.EnemyRaisesTruco();
        else
            gm.EnemyAccepts();
    }

    private void RespondToEnvido(GameManager gm)
    {
        int decision = Random.Range(0, 100);

        if (decision < _rejectChance)
        {
            gm.EnemyDenies();
            return;
        }

        EnvidoState raise = GetEnvidoRaise(gm.EnvidoState);
        if (decision >= _acceptThreshold && gm.CanSingEnvido(CallOwner.Enemy, raise))
            gm.EnemySingsEnvido(raise);
        else
            gm.EnemyAccepts();
    }

    private EnvidoState GetEnvidoRaise(EnvidoState current) => current switch
    {
        EnvidoState.Envido => Random.value < 0.5f ? EnvidoState.EnvidoEnvido : EnvidoState.RealEnvido,
        EnvidoState.EnvidoEnvido => EnvidoState.RealEnvido,
        EnvidoState.RealEnvido => EnvidoState.FaltaEnvido,
        _ => EnvidoState.None
    };

    private void SingEnvido(GameManager gm)
    {
        EnvidoState[] options = { EnvidoState.Envido, EnvidoState.RealEnvido, EnvidoState.FaltaEnvido };
        gm.EnemySingsEnvido(options[Random.Range(0, options.Length)]);
    }

    private void PlayCard(GameManager gm)
    {
        if (_hand.EnemyHand.Count == 0)
            return;

        Card card = _hand.EnemyHand[Random.Range(0, _hand.EnemyHand.Count)];
        gm.EnemyPlaysCard(card);
    }
}
