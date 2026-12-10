using System.Collections;
using UnityEngine;

public class GameManager : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private EnemyAI enemyAI;
    [SerializeField] private UIConsole uiConsole;
    [SerializeField] private Hand hand;
    [SerializeField] private TrucoManager trucoManager;
    [SerializeField] private EnvidoManager envidoManager;
    [SerializeField] private CardManager cardManager;
    [SerializeField] private ScoreManager scoreManager;
    [SerializeField] private GauchosManager gauchosManager;
    [SerializeField] private PauseManager pauseManager;

    [Header("Timing")]
    [SerializeField] private float _enemyTurnDelay = 1f;
    [SerializeField] private float _enemyResponseDelay = 1.5f;

    [Header("Sounds")]
    [SerializeField] private AudioClip _roundWonSound;
    [SerializeField] private AudioClip _roundLostSound;

    public GameState CurrentState { get; private set; } = GameState.HandOver;
    public CallType CurrentCall { get; private set; } = CallType.None;
    public CallOwner CallOwner { get; private set; } = CallOwner.None;
    public int HandsPlayed { get; private set; }

    public TrucoState TrucoState => trucoManager.TrucoState;
    public EnvidoState EnvidoState => envidoManager.EnvidoState;
    public bool IsPaused => pauseManager.IsPaused;

    private CallOwner _turnOwnerBeforeCall = CallOwner.None;
    private CallOwner _suspendedTrucoOwner = CallOwner.None;
    private Coroutine _enemyTurnCoroutine;

    public void SetHandsPlayed(int handsPlayed) => HandsPlayed = handsPlayed;

    public bool CanAct(CallOwner owner)
    {
        if (IsPaused)
            return false;

        return owner switch
        {
            CallOwner.Player => CurrentState == GameState.PlayerTurn,
            CallOwner.Enemy => CurrentState == GameState.EnemyTurn,
            _ => false
        };
    }

    public bool IsFirstRound() => cardManager.IsFirstRound();
    public bool CanPlayCard() => CanAct(CallOwner.Player) && CurrentCall == CallType.None;
    public bool CanFold() => CanAct(CallOwner.Player);
    public bool CanRespondToCall(CallOwner owner) => CanAct(owner) && CurrentCall != CallType.None && CallOwner != owner;
    public bool HasPendingCall(CallType call, CallOwner owner) => CurrentCall == call && CallOwner == owner;
    public bool CanSingTruco(CallOwner owner) => trucoManager.CanSing(owner);
    public bool CanRaiseTruco(CallOwner owner) => trucoManager.CanRaise(owner);
    public bool CanSingEnvido(CallOwner owner, EnvidoState type) => envidoManager.CanSing(owner, type);

    public void StartNewHand()
    {
        CancelEnemyTurn();
        scoreManager.Reset();
        ClearCall();

        bool playerIsMano = HandsPlayed % 2 != 0;

        trucoManager.ResetHand();
        envidoManager.ResetHand();
        cardManager.ResetHand(playerIsMano);
        hand.DealCards();

        gauchosManager.SetContext(hand: hand.InitialPlayerHand);
        gauchosManager.Trigger(GauchoTrigger.RoundStart);

        if (playerIsMano)
            StartPlayerTurn();
        else
            StartEnemyTurn();
    }

    public void StartPlayerTurn()
    {
        CancelEnemyTurn();
        SetState(GameState.PlayerTurn);
    }

    public void StartEnemyTurn()
    {
        SetState(GameState.EnemyTurn);
        ScheduleEnemyTurn(_enemyTurnDelay);
    }

    public void PlayerPlaysCard(Card card)
    {
        if (CanPlayCard())
            cardManager.PlayerPlaysCard(card);
    }

    public void PlayerSingsTruco() => trucoManager.Sing(CallOwner.Player);
    public void PlayerRaisesTruco() => trucoManager.Raise(CallOwner.Player);
    public void PlayerSingsEnvido(EnvidoState type) => envidoManager.Sing(CallOwner.Player, type);
    public void PlayerAccepts() => AcceptCall(CallOwner.Player);
    public void PlayerDenies() => DenyCall(CallOwner.Player);

    public void PlayerFolds()
    {
        if (!CanFold())
            return;

        uiConsole.Write("Me voy al mazo..", ConsoleOwner.Player);
        EndRound(false);
    }

    public void EnemyPlaysCard(Card card)
    {
        if (CanAct(CallOwner.Enemy) && CurrentCall == CallType.None)
            cardManager.EnemyPlaysCard(card);
    }

    public void EnemySingsTruco() => trucoManager.Sing(CallOwner.Enemy);
    public void EnemyRaisesTruco() => trucoManager.Raise(CallOwner.Enemy);
    public void EnemySingsEnvido(EnvidoState type) => envidoManager.Sing(CallOwner.Enemy, type);
    public void EnemyAccepts() => AcceptCall(CallOwner.Enemy);
    public void EnemyDenies() => DenyCall(CallOwner.Enemy);

    public void EnemyFolds()
    {
        if (!CanAct(CallOwner.Enemy))
            return;

        uiConsole.Write("Me voy al mazo...", ConsoleOwner.Enemy);
        EndRound(true);
    }

    public void StartCall(CallType call, CallOwner owner)
    {
        if (CurrentCall == CallType.None)
            _turnOwnerBeforeCall = owner;
        else if (CurrentCall == CallType.Truco && call == CallType.Envido)
            _suspendedTrucoOwner = CallOwner;

        SetCall(call, owner);
    }

    public void ResolveCall()
    {
        CallOwner suspendedTrucoOwner = _suspendedTrucoOwner;
        ClearCall();

        if (suspendedTrucoOwner != CallOwner.None)
        {
            SetCall(CallType.Truco, suspendedTrucoOwner);
            return;
        }

        if (_turnOwnerBeforeCall == CallOwner.Enemy)
            StartEnemyTurn();
        else
            StartPlayerTurn();
    }

    public void EndRound(bool playerWon)
    {
        if (CurrentState == GameState.HandOver)
            return;

        CancelEnemyTurn();
        ClearCall();
        SetState(GameState.HandOver);

        if (playerWon)
        {
            uiConsole.Write("You won the hand", ConsoleOwner.Player);
            scoreManager.AddRoundWonPoints();
            AudioEvents.RaisePlaySFX(_roundWonSound);
            if (TrucoState != TrucoState.None)
                gauchosManager.Trigger(GauchoTrigger.WinTruco);
        }
        else
        {
            uiConsole.Write("The enemy won the hand", ConsoleOwner.Enemy);
            AudioEvents.RaisePlaySFX(_roundLostSound);
            if (TrucoState != TrucoState.None)
                gauchosManager.Trigger(GauchoTrigger.LoseTruco);
        }

        gauchosManager.SetContext(hand: hand.InitialPlayerHand, wonLastRound: playerWon);
        gauchosManager.Trigger(GauchoTrigger.ScoreCalculation);
        gauchosManager.Trigger(GauchoTrigger.RoundEnd);

        scoreManager.NotifyFinalScore();
        gauchosManager.ResetHandActivations();

        HandsPlayed++;
        GameplayEvents.RaiseHandEnded(playerWon);
    }

    private void AcceptCall(CallOwner owner)
    {
        if (CurrentCall == CallType.Truco)
            trucoManager.Accept(owner);
        else if (CurrentCall == CallType.Envido)
            envidoManager.Accept(owner);
    }

    private void DenyCall(CallOwner owner)
    {
        if (CurrentCall == CallType.Truco)
            trucoManager.Deny(owner);
        else if (CurrentCall == CallType.Envido)
            envidoManager.Deny(owner);
    }

    private void SetCall(CallType call, CallOwner owner)
    {
        CurrentCall = call;
        CallOwner = owner;

        if (owner == CallOwner.Player)
        {
            SetState(GameState.EnemyTurn);
            ScheduleEnemyTurn(_enemyResponseDelay);
        }
        else
        {
            StartPlayerTurn();
        }
    }

    private void ClearCall()
    {
        CurrentCall = CallType.None;
        CallOwner = CallOwner.None;
        _suspendedTrucoOwner = CallOwner.None;
    }

    private void SetState(GameState state)
    {
        CurrentState = state;
        GameplayEvents.RaiseGameStateChanged();
    }

    private void ScheduleEnemyTurn(float delay)
    {
        CancelEnemyTurn();
        _enemyTurnCoroutine = StartCoroutine(EnemyTurnCoroutine(delay));
    }

    private void CancelEnemyTurn()
    {
        if (_enemyTurnCoroutine == null)
            return;

        StopCoroutine(_enemyTurnCoroutine);
        _enemyTurnCoroutine = null;
    }

    private IEnumerator EnemyTurnCoroutine(float delay)
    {
        yield return new WaitForSeconds(delay);
        _enemyTurnCoroutine = null;

        if (CurrentState != GameState.EnemyTurn)
            yield break;

        enemyAI.TakeAction(this);
    }
}
