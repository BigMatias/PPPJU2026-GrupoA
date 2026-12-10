using UnityEngine;
using UnityEngine.UI;

public class UIHUD : MonoBehaviour
{
    [SerializeField] private GameManager _gm;

    [Header("Truco")]
    [SerializeField] private Button _trucoButton;
    [SerializeField] private Button _retrucoButton;
    [SerializeField] private Button _valeCuatroButton;

    [Header("Envido")]
    [SerializeField] private Button _envidoButton;
    [SerializeField] private Button _envidoEnvidoButton;
    [SerializeField] private Button _realEnvidoButton;
    [SerializeField] private Button _faltaEnvidoButton;

    [Header("Extra")]
    [SerializeField] private Button _backButton;
    [SerializeField] private Button _mazoButton;

    [Header("Aceptar/Rechazar")]
    [SerializeField] private GameObject _panelAcceptDeny;
    [SerializeField] private Button _acceptButton;
    [SerializeField] private Button _denyButton;

    private bool _envidoMenuOpen;

    private void Awake()
    {
        _trucoButton.onClick.AddListener(TrucoClicked);
        _retrucoButton.onClick.AddListener(RaiseTrucoClicked);
        _valeCuatroButton.onClick.AddListener(RaiseTrucoClicked);
        _envidoButton.onClick.AddListener(EnvidoClicked);
        _envidoEnvidoButton.onClick.AddListener(EnvidoEnvidoClicked);
        _realEnvidoButton.onClick.AddListener(RealEnvidoClicked);
        _faltaEnvidoButton.onClick.AddListener(FaltaEnvidoClicked);
        _backButton.onClick.AddListener(BackClicked);
        _mazoButton.onClick.AddListener(MazoClicked);
        _acceptButton.onClick.AddListener(AcceptClicked);
        _denyButton.onClick.AddListener(DenyClicked);
    }

    private void OnEnable()
    {
        GameplayEvents.OnGameStateChanged += Refresh;
        GameplayEvents.OnPauseChanged += OnPauseChanged;
        Refresh();
    }

    private void OnDisable()
    {
        GameplayEvents.OnGameStateChanged -= Refresh;
        GameplayEvents.OnPauseChanged -= OnPauseChanged;
    }

    private void OnDestroy()
    {
        _trucoButton.onClick.RemoveListener(TrucoClicked);
        _retrucoButton.onClick.RemoveListener(RaiseTrucoClicked);
        _valeCuatroButton.onClick.RemoveListener(RaiseTrucoClicked);
        _envidoButton.onClick.RemoveListener(EnvidoClicked);
        _envidoEnvidoButton.onClick.RemoveListener(EnvidoEnvidoClicked);
        _realEnvidoButton.onClick.RemoveListener(RealEnvidoClicked);
        _faltaEnvidoButton.onClick.RemoveListener(FaltaEnvidoClicked);
        _backButton.onClick.RemoveListener(BackClicked);
        _mazoButton.onClick.RemoveListener(MazoClicked);
        _acceptButton.onClick.RemoveListener(AcceptClicked);
        _denyButton.onClick.RemoveListener(DenyClicked);
    }

    private void Refresh()
    {
        bool enemyTrucoPending = _gm.HasPendingCall(CallType.Truco, CallOwner.Enemy);
        bool enemyEnvidoPending = _gm.HasPendingCall(CallType.Envido, CallOwner.Enemy);

        if (!CanSingAnyEnvido())
            _envidoMenuOpen = false;

        bool showEnvidoOptions = _envidoMenuOpen || enemyEnvidoPending;

        _trucoButton.gameObject.SetActive(!showEnvidoOptions && _gm.CanSingTruco(CallOwner.Player));
        _retrucoButton.gameObject.SetActive(_gm.TrucoState == TrucoState.Truco && _gm.CanRaiseTruco(CallOwner.Player));
        _valeCuatroButton.gameObject.SetActive(_gm.TrucoState == TrucoState.Retruco && _gm.CanRaiseTruco(CallOwner.Player));

        _envidoButton.gameObject.SetActive(!showEnvidoOptions && CanSingAnyEnvido());
        _envidoEnvidoButton.gameObject.SetActive(showEnvidoOptions && CanSingPlayerEnvido(GetEnvidoButtonType()));
        _realEnvidoButton.gameObject.SetActive(showEnvidoOptions && CanSingPlayerEnvido(EnvidoState.RealEnvido));
        _faltaEnvidoButton.gameObject.SetActive(showEnvidoOptions && CanSingPlayerEnvido(EnvidoState.FaltaEnvido));
        _backButton.gameObject.SetActive(_envidoMenuOpen);

        _mazoButton.gameObject.SetActive(_gm.CanFold() && !_envidoMenuOpen && !enemyTrucoPending);
        _panelAcceptDeny.SetActive(_gm.CanRespondToCall(CallOwner.Player));
    }

    private void OnPauseChanged(bool isPaused) => Refresh();

    private bool CanSingPlayerEnvido(EnvidoState type) => _gm.CanSingEnvido(CallOwner.Player, type);

    private bool CanSingAnyEnvido() =>
        CanSingPlayerEnvido(GetEnvidoButtonType()) ||
        CanSingPlayerEnvido(EnvidoState.RealEnvido) ||
        CanSingPlayerEnvido(EnvidoState.FaltaEnvido);

    private EnvidoState GetEnvidoButtonType() =>
        _gm.EnvidoState == EnvidoState.Envido ? EnvidoState.EnvidoEnvido : EnvidoState.Envido;

    private void TrucoClicked() => _gm.PlayerSingsTruco();

    private void RaiseTrucoClicked() => _gm.PlayerRaisesTruco();

    private void EnvidoClicked()
    {
        _envidoMenuOpen = true;
        Refresh();
    }

    private void BackClicked()
    {
        _envidoMenuOpen = false;
        Refresh();
    }

    private void EnvidoEnvidoClicked() => SingEnvido(GetEnvidoButtonType());
    private void RealEnvidoClicked() => SingEnvido(EnvidoState.RealEnvido);
    private void FaltaEnvidoClicked() => SingEnvido(EnvidoState.FaltaEnvido);

    private void SingEnvido(EnvidoState type)
    {
        _envidoMenuOpen = false;
        _gm.PlayerSingsEnvido(type);
        Refresh();
    }

    private void MazoClicked() => _gm.PlayerFolds();

    private void AcceptClicked() => _gm.PlayerAccepts();

    private void DenyClicked() => _gm.PlayerDenies();
}
