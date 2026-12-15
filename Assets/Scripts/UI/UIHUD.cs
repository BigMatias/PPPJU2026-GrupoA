using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class UIHUD : MonoBehaviour
{
    [SerializeField] private GameManager _gm;
    [SerializeField] private TrucoManager _trucoManager;
    [SerializeField] private EnvidoManager _envidoManager;
    [SerializeField] private ScoreManager _scoreManager;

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
    [SerializeField] private TextMeshProUGUI _callText;
    [SerializeField] private TextMeshProUGUI _callHintText;
    [SerializeField] private string _trucoDenyHint = "No quiero: pierde";
    [SerializeField] private string _envidoDenyHint = "No quiero: sin puntos";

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

        _trucoButton.gameObject.SetActive(!showEnvidoOptions && _trucoManager.CanSing(CallOwner.Player));
        _retrucoButton.gameObject.SetActive(_trucoManager.TrucoState == TrucoState.Truco && _trucoManager.CanRaise(CallOwner.Player));
        _valeCuatroButton.gameObject.SetActive(_trucoManager.TrucoState == TrucoState.Retruco && _trucoManager.CanRaise(CallOwner.Player));

        _envidoButton.gameObject.SetActive(!showEnvidoOptions && CanSingAnyEnvido());
        _envidoEnvidoButton.gameObject.SetActive(showEnvidoOptions && CanSingPlayerEnvido(GetEnvidoButtonType()));
        _realEnvidoButton.gameObject.SetActive(showEnvidoOptions && CanSingPlayerEnvido(EnvidoState.RealEnvido));
        _faltaEnvidoButton.gameObject.SetActive(showEnvidoOptions && CanSingPlayerEnvido(EnvidoState.FaltaEnvido));
        _backButton.gameObject.SetActive(_envidoMenuOpen);

        _mazoButton.gameObject.SetActive(_gm.CanAct(CallOwner.Player) && !_envidoMenuOpen && !enemyTrucoPending);
        bool mustRespond = _gm.CanRespondToCall(CallOwner.Player);
        _panelAcceptDeny.SetActive(mustRespond);
        if (mustRespond)
            ShowCall();
    }

    private void ShowCall()
    {
        if (_gm.CurrentCall == CallType.Truco)
        {
            TrucoState state = _trucoManager.TrucoState;
            _callText.text = GetTrucoName(state);
            string denyHint = _trucoDenyHint;
            if (_trucoManager.AcceptedState != TrucoState.None)
                denyHint += $" (x{_scoreManager.GetTrucoLoseMult(_trucoManager.AcceptedState):0.##})";

            _callHintText.text = $"Victoria: x{_scoreManager.GetTrucoWinMult(state):0.##}\nDerrota: x{_scoreManager.GetTrucoLoseMult(state):0.##}\n{denyHint}";
        }
        else
        {
            EnvidoState state = _envidoManager.EnvidoState;
            _callText.text = GetEnvidoName(state);
            _callHintText.text = $"Victoria: +{_scoreManager.GetEnvidoWinPoints(state):0.##}\nDerrota: -{_scoreManager.GetEnvidoLostPoints(state):0.##}\n{_envidoDenyHint}";
        }
    }

    private string GetTrucoName(TrucoState state) => state switch
    {
        TrucoState.Retruco => "¡QUIERO RETRUCO!",
        TrucoState.ValeCuatro => "¡QUIERO VALE CUATRO!",
        _ => "¡TRUCO!"
    };

    private string GetEnvidoName(EnvidoState state) => state switch
    {
        EnvidoState.EnvidoEnvido => "¡ENVIDO, ENVIDO!",
        EnvidoState.RealEnvido => "¡REAL ENVIDO!",
        EnvidoState.FaltaEnvido => "¡FALTA ENVIDO!",
        _ => "¡ENVIDO!"
    };

    private void OnPauseChanged(bool isPaused) => Refresh();

    private bool CanSingPlayerEnvido(EnvidoState type) => _envidoManager.CanSing(CallOwner.Player, type);

    private bool CanSingAnyEnvido() =>
        CanSingPlayerEnvido(GetEnvidoButtonType()) ||
        CanSingPlayerEnvido(EnvidoState.RealEnvido) ||
        CanSingPlayerEnvido(EnvidoState.FaltaEnvido);

    private EnvidoState GetEnvidoButtonType() =>
        _envidoManager.EnvidoState == EnvidoState.Envido ? EnvidoState.EnvidoEnvido : EnvidoState.Envido;

    private void TrucoClicked() => _trucoManager.Sing(CallOwner.Player);

    private void RaiseTrucoClicked() => _trucoManager.Raise(CallOwner.Player);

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
        _envidoManager.Sing(CallOwner.Player, type);
        Refresh();
    }

    private void MazoClicked() => _gm.Fold(CallOwner.Player);

    private void AcceptClicked() => _gm.AcceptCall(CallOwner.Player);

    private void DenyClicked() => _gm.DenyCall(CallOwner.Player);
}
