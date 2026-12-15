using System.Collections.Generic;
using UnityEngine;

public class EnvidoManager : MonoBehaviour
{
    [SerializeField] private GameManager _gm;
    [SerializeField] private TrucoManager _trucoManager;
    [SerializeField] private CardManager _cardManager;
    [SerializeField] private UIConsole _uiConsole;
    [SerializeField] private ScoreManager _scoreManager;
    [SerializeField] private GauchosManager _gauchosManager;
    [SerializeField] private Hand _hand;

    [Header("Envido Sounds")]
    [SerializeField] private AudioClip _envidoSound;
    [SerializeField] private AudioClip _realEnvidoSound;
    [SerializeField] private AudioClip _faltaEnvidoSound;
    [SerializeField] private AudioClip _acceptSound;
    [SerializeField] private AudioClip _denySound;
    [SerializeField] private AudioClip _envidoWinSound;
    [SerializeField] private AudioClip _envidoLoseSound;

    public EnvidoState EnvidoState { get; private set; } = EnvidoState.None;
    public bool EnvidoResolved { get; private set; } = false;

    public void ResetHand()
    {
        EnvidoState = EnvidoState.None;
        EnvidoResolved = false;
    }

    public bool CanSing(CallOwner owner, EnvidoState type)
    {
        if (!_gm.CanAct(owner) || EnvidoResolved || !_cardManager.IsFirstRound())
            return false;

        bool freeToSing = _gm.CurrentCall == CallType.None && _trucoManager.TrucoState == TrucoState.None;
        bool raisingRival = _gm.CurrentCall == CallType.Envido && _gm.CallOwner != owner;
        return (freeToSing || raisingRival || IsEnvidoFirst(owner)) && IsValidRaise(EnvidoState, type);
    }

    public void Sing(CallOwner owner, EnvidoState type)
    {
        if (!CanSing(owner, type))
            return;

        if (IsEnvidoFirst(owner))
            _uiConsole.Write("¡El envido va primero!", owner);

        _uiConsole.Write(GetMessage(type), owner);
        AudioEvents.RaisePlaySFX(GetSound(type));
        EnvidoState = type;
        _gm.StartCall(CallType.Envido, owner);
    }

    public void Accept(CallOwner owner)
    {
        if (!_gm.CanRespondToCall(owner) || _gm.CurrentCall != CallType.Envido)
            return;

        _uiConsole.Write("Quiero", owner);

        int playerPoints = CalculateEnvido(_hand.InitialPlayerHand);
        int enemyPoints = CalculateEnvido(_hand.InitialEnemyHand);

        _uiConsole.Write($"Your points: {playerPoints}", ConsoleOwner.Player);
        _uiConsole.Write($"Enemy points: {enemyPoints}", ConsoleOwner.Enemy);

        if (playerPoints == enemyPoints)
            _uiConsole.Write("Empate: gana el mano", ConsoleOwner.System);

        if (playerPoints > enemyPoints || (playerPoints == enemyPoints && _cardManager.PlayerIsMano))
        {
            _uiConsole.Write("You win!", ConsoleOwner.Player);
            _scoreManager.AddEnvidoPoints(EnvidoState);
            AudioEvents.RaisePlaySFX(_envidoWinSound);
            _gauchosManager.Trigger(GauchoTrigger.WinEnvido);
        }
        else
        {
            _uiConsole.Write("Enemy wins!", ConsoleOwner.Enemy);
            _scoreManager.RemoveEnvidoPoints(EnvidoState);
            AudioEvents.RaisePlaySFX(_envidoLoseSound);
            _gauchosManager.Trigger(GauchoTrigger.LoseEnvido);
        }

        AudioEvents.RaisePlaySFX(_acceptSound);
        Resolve();
    }

    public void Deny(CallOwner owner)
    {
        if (!_gm.CanRespondToCall(owner) || _gm.CurrentCall != CallType.Envido)
            return;

        _uiConsole.Write("No quiero", owner);

        if (_gm.CallOwner == CallOwner.Player)
        {
            _scoreManager.AddEnvidoDeniedPoints(EnvidoState);
            _gauchosManager.Trigger(GauchoTrigger.WinEnvido);
        }
        else
        {
            _gauchosManager.Trigger(GauchoTrigger.LoseEnvido);
        }

        AudioEvents.RaisePlaySFX(_denySound);
        Resolve();
    }

    private void Resolve()
    {
        EnvidoState = EnvidoState.None;
        EnvidoResolved = true;
        _gm.ResolveCall();
    }

    private bool IsEnvidoFirst(CallOwner owner) =>
        _gm.CurrentCall == CallType.Truco && _gm.CallOwner != owner && _trucoManager.TrucoState == TrucoState.Truco;

    private bool IsValidRaise(EnvidoState current, EnvidoState next)
    {
        return next switch
        {
            EnvidoState.Envido => current == EnvidoState.None,
            EnvidoState.EnvidoEnvido => current == EnvidoState.Envido,
            EnvidoState.RealEnvido => current == EnvidoState.None || current == EnvidoState.Envido || current == EnvidoState.EnvidoEnvido,
            EnvidoState.FaltaEnvido => current != EnvidoState.FaltaEnvido,
            _ => false
        };
    }

    private string GetMessage(EnvidoState type) => type switch
    {
        EnvidoState.Envido => "¡Envido!",
        EnvidoState.EnvidoEnvido => "¡Envido Envido!",
        EnvidoState.RealEnvido => "¡Real Envido!",
        EnvidoState.FaltaEnvido => "¡Falta Envido!",
        _ => ""
    };

    private AudioClip GetSound(EnvidoState type) => type switch
    {
        EnvidoState.RealEnvido => _realEnvidoSound,
        EnvidoState.FaltaEnvido => _faltaEnvidoSound,
        _ => _envidoSound
    };

    private int CalculateEnvido(IReadOnlyList<Card> hand)
    {
        int maxEnvido = 0;

        for (int i = 0; i < hand.Count; i++)
            for (int j = i + 1; j < hand.Count; j++)
                if (hand[i].cardDataSO.suit == hand[j].cardDataSO.suit)
                {
                    int total = GetEnvidoValue(hand[i].cardDataSO.value) + GetEnvidoValue(hand[j].cardDataSO.value) + 20;
                    maxEnvido = Mathf.Max(maxEnvido, total);
                }

        if (maxEnvido == 0)
            foreach (Card card in hand)
                maxEnvido = Mathf.Max(maxEnvido, GetEnvidoValue(card.cardDataSO.value));

        return maxEnvido;
    }

    private int GetEnvidoValue(int value) => value >= 10 ? 0 : value;
}
