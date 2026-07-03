using UnityEngine;
using UnityEngine.UI;

public class UIHUD : MonoBehaviour
{
    [Header("Botones")]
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

    private GameManager _gm;
    private TrucoManager _tm;
    private EnvidoManager _em;

    private void Start()
    {
        _gm = RunManager.Instance.GameManager;
        _tm = RunManager.Instance.TrucoManager;
        _em = RunManager.Instance.EnvidoManager;

        _tm.OnEnemySingTruco += TrucoSangByEnemy_ShowUi;
        _tm.OnTrucoAccepted += OnTrucoAccepted_UpdateUI;
        _em.OnEnemySingEnvido += EnvidoSangByEnemy_ShowUi;
        _em.OnEnvidoResolved += ResetSections;
        _gm.OnRoundEnd += ResetSections;
        _gm.OnNewHand += ResetSections;

        _trucoButton.onClick.AddListener(() => { _gm.PlayerSingsTruco(); ResetSections(); });
        _retrucoButton.onClick.AddListener(RetrucoClicked);
        _valeCuatroButton.onClick.AddListener(ValeCuatroClicked);
        _envidoButton.onClick.AddListener(EnvidoClicked);
        _envidoEnvidoButton.onClick.AddListener(EnvidoEnvidoClicked);
        _realEnvidoButton.onClick.AddListener(RealEnvidoClicked);
        _faltaEnvidoButton.onClick.AddListener(FaltaEnvidoClicked);
        _backButton.onClick.AddListener(BackClicked);
        _mazoButton.onClick.AddListener(() => _gm.PlayerFolds());
        _acceptButton.onClick.AddListener(AcceptClicked);
        _denyButton.onClick.AddListener(DenyClicked);

        ResetSections();
    }

    private void OnDisable()
    {
        if (_tm != null)
        {
            _tm.OnEnemySingTruco -= TrucoSangByEnemy_ShowUi;
            _tm.OnTrucoAccepted -= OnTrucoAccepted_UpdateUI;
        }
        if (_em != null)
        {
            _em.OnEnemySingEnvido -= EnvidoSangByEnemy_ShowUi;
            _em.OnEnvidoResolved -= ResetSections;
        }
        if (_gm != null)
        {
            _gm.OnRoundEnd -= ResetSections;
            _gm.OnNewHand -= ResetSections;
        }
    }

    private void OnDestroy()
    {
        _trucoButton.onClick.RemoveAllListeners();
        _retrucoButton.onClick.RemoveAllListeners();
        _valeCuatroButton.onClick.RemoveAllListeners();
        _envidoButton.onClick.RemoveAllListeners();
        _envidoEnvidoButton.onClick.RemoveAllListeners();
        _realEnvidoButton.onClick.RemoveAllListeners();
        _faltaEnvidoButton.onClick.RemoveAllListeners();
        _backButton.onClick.RemoveAllListeners();
        _mazoButton.onClick.RemoveAllListeners();
        _acceptButton.onClick.RemoveAllListeners();
        _denyButton.onClick.RemoveAllListeners();
    }

    // ── Core ───────────────────────────────────────────────────────

    private void ResetSections()
    {
        _trucoButton.gameObject.SetActive(!_gm.TrucoPlayedThisRound);
        _retrucoButton.gameObject.SetActive(false);
        _valeCuatroButton.gameObject.SetActive(false);
        _envidoButton.gameObject.SetActive(!_gm.EnvidoResolved);
        _envidoEnvidoButton.gameObject.SetActive(false);
        _realEnvidoButton.gameObject.SetActive(false);
        _faltaEnvidoButton.gameObject.SetActive(false);
        _backButton.gameObject.SetActive(false);
        _mazoButton.gameObject.SetActive(true);
        _panelAcceptDeny.gameObject.SetActive(false);
    }

    private void OnTrucoAccepted_UpdateUI(bool playerCanRaise)
    {
        if (playerCanRaise)
        {
            _trucoButton.gameObject.SetActive(false);
            _retrucoButton.gameObject.SetActive(_gm.TrucoState == TrucoState.Truco);
            _valeCuatroButton.gameObject.SetActive(_gm.TrucoState == TrucoState.Retruco);
            _mazoButton.gameObject.SetActive(true);
            Debug.Log($"Retruco: {_retrucoButton.gameObject.activeSelf} | ValeCuatro: {_valeCuatroButton.gameObject.activeSelf}");
            return;
        }
        ResetSections();
    }

    private void TrucoSangByEnemy_ShowUi()
    {
        _trucoButton.gameObject.SetActive(false);
        _envidoButton.gameObject.SetActive(false);
        _mazoButton.gameObject.SetActive(false);
        _retrucoButton.gameObject.SetActive(true);
        _retrucoButton.interactable = _gm.TrucoState == TrucoState.Truco;
        _valeCuatroButton.gameObject.SetActive(true);
        _valeCuatroButton.interactable = _gm.TrucoState == TrucoState.Retruco;
        _panelAcceptDeny.gameObject.SetActive(true);
    }

    private void EnvidoSangByEnemy_ShowUi()
    {
        _trucoButton.gameObject.SetActive(false);
        _envidoButton.gameObject.SetActive(false);
        _envidoEnvidoButton.gameObject.SetActive(_gm.EnvidoState == EnvidoState.None || _gm.EnvidoState == EnvidoState.Envido);
        _realEnvidoButton.gameObject.SetActive(_gm.EnvidoState != EnvidoState.RealEnvido && _gm.EnvidoState != EnvidoState.FaltaEnvido);
        _faltaEnvidoButton.gameObject.SetActive(_gm.EnvidoState != EnvidoState.FaltaEnvido);
        _mazoButton.gameObject.SetActive(true);
        _backButton.gameObject.SetActive(false);
        _panelAcceptDeny.gameObject.SetActive(true);
    }

    // ── Envido ─────────────────────────────────────────────────────

    private void EnvidoClicked()
    {
        _envidoButton.gameObject.SetActive(false);
        _trucoButton.gameObject.SetActive(false);
        _mazoButton.gameObject.SetActive(false);
        _envidoEnvidoButton.gameObject.SetActive(_gm.EnvidoState != EnvidoState.EnvidoEnvido);
        _realEnvidoButton.gameObject.SetActive(true);
        _faltaEnvidoButton.gameObject.SetActive(true);
        _backButton.gameObject.SetActive(true);
    }

    private void BackClicked()
    {
        ResetSections();
    }

    private void EnvidoEnvidoClicked()
    {
        EnvidoState type = _gm.EnvidoState == EnvidoState.Envido ? EnvidoState.EnvidoEnvido : EnvidoState.Envido;
        _gm.PlayerSingsEnvido(type);
        ResetSections();
    }

    private void RealEnvidoClicked()
    {
        _gm.PlayerSingsEnvido(EnvidoState.RealEnvido);
        ResetSections();
    }

    private void FaltaEnvidoClicked()
    {
        _gm.PlayerSingsEnvido(EnvidoState.FaltaEnvido);
        ResetSections();
    }

    // ── Truco ──────────────────────────────────────────────────────

    private void RetrucoClicked()
    {
        _gm.PlayerSingsRetruco();
        ResetSections();
    }

    private void ValeCuatroClicked()
    {
        _gm.PlayerSingsValeCuatro();
        ResetSections();
    }

    // ── Respuestas ─────────────────────────────────────────────────

    private void AcceptClicked()
    {
        _panelAcceptDeny.gameObject.SetActive(false);
        _gm.PlayerAccepts();
    }

    private void DenyClicked()
    {
        _panelAcceptDeny.gameObject.SetActive(true);
        _gm.PlayerDenies();
    }
}