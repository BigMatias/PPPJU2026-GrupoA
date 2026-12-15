using UnityEngine;

public class TrucoManager : MonoBehaviour
{
    [Header("Gameplay")]
    [SerializeField] private GameManager _gm;
    [SerializeField] private UIConsole _uiConsole;

    [Header("Audio Clips")]
    [SerializeField] private AudioClip _trucoSound;
    [SerializeField] private AudioClip _retrucoSound;
    [SerializeField] private AudioClip _acceptSound;
    [SerializeField] private AudioClip _denySound;

    public TrucoState TrucoState { get; private set; } = TrucoState.None;
    public TrucoState AcceptedState { get; private set; } = TrucoState.None;
    public bool DeniedByEnemy { get; private set; }

    private CallOwner _ownerAllowedToRaise = CallOwner.None;

    public void ResetHand()
    {
        TrucoState = TrucoState.None;
        AcceptedState = TrucoState.None;
        DeniedByEnemy = false;
        _ownerAllowedToRaise = CallOwner.None;
    }

    public bool CanSing(CallOwner owner) =>
        _gm.CanAct(owner) && _gm.CurrentCall == CallType.None && TrucoState == TrucoState.None;

    public bool CanRaise(CallOwner owner)
    {
        if (!_gm.CanAct(owner) || TrucoState == TrucoState.None || TrucoState == TrucoState.ValeCuatro)
            return false;

        bool respondingToRival = _gm.CurrentCall == CallType.Truco && _gm.CallOwner != owner;
        bool raisingAfterAccepting = _gm.CurrentCall == CallType.None && _ownerAllowedToRaise == owner;
        return respondingToRival || raisingAfterAccepting;
    }

    public void Sing(CallOwner owner)
    {
        if (!CanSing(owner))
            return;

        TrucoState = TrucoState.Truco;
        _uiConsole.Write("¡Truco!", owner);
        AudioEvents.RaisePlaySFX(_trucoSound);
        _gm.StartCall(CallType.Truco, owner);
    }

    public void Raise(CallOwner owner)
    {
        if (!CanRaise(owner))
            return;

        TrucoState = TrucoState == TrucoState.Truco ? TrucoState.Retruco : TrucoState.ValeCuatro;
        _uiConsole.Write(TrucoState == TrucoState.Retruco ? "¡Retruco!" : "¡Vale Cuatro!", owner);
        AudioEvents.RaisePlaySFX(_retrucoSound);
        _gm.StartCall(CallType.Truco, owner);
    }

    public void Accept(CallOwner owner)
    {
        if (!_gm.CanRespondToCall(owner) || _gm.CurrentCall != CallType.Truco)
            return;

        _uiConsole.Write("Quiero", owner);
        AudioEvents.RaisePlaySFX(_acceptSound);
        AcceptedState = TrucoState;
        _ownerAllowedToRaise = TrucoState == TrucoState.ValeCuatro ? CallOwner.None : owner;
        _gm.ResolveCall();
    }

    public void Deny(CallOwner owner)
    {
        if (!_gm.CanRespondToCall(owner) || _gm.CurrentCall != CallType.Truco)
            return;

        _uiConsole.Write("No quiero", owner);
        AudioEvents.RaisePlaySFX(_denySound);
        DeniedByEnemy = owner == CallOwner.Enemy;
        _gm.EndRound(owner == CallOwner.Enemy);
    }
}
