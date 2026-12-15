using DG.Tweening;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

[RequireComponent(typeof(CanvasGroup))]
public class UiWinAndLose : MonoBehaviour
{
    [SerializeField] private float _durationTransition = 2.5f;
    [SerializeField] private RectTransform _board;
    [SerializeField] private TextMeshProUGUI _text;
    [SerializeField] private TextMeshProUGUI _subtitle;
    [SerializeField] private Button _btnMainMenu;
    [SerializeField] private Button _btnExit;
    [SerializeField] private string _winText = "YOU WIN!!!";
    [SerializeField] private string _loseText = "YOU LOSE...";
    [SerializeField] private string _winSubtitle = "The whole cantina raises a glass to you";
    [SerializeField] private string _loseSubtitle = "The house always wins";
    [SerializeField] private Color _winColor = new(0.55f, 0.35f, 0f);
    [SerializeField] private Color _loseColor = new(0.6f, 0.12f, 0.08f);
    [SerializeField] private string _mainMenuScene = "MainMenu";

    private CanvasGroup _group;

    private void Awake()
    {
        _group = GetComponent<CanvasGroup>();
        _group.alpha = 0f;
        _group.interactable = false;
        _group.blocksRaycasts = false;

        _btnMainMenu.onClick.AddListener(MainMenuClicked);
        _btnExit.onClick.AddListener(ExitClicked);
    }

    private void OnEnable()
    {
        GameplayEvents.OnRunWon += ShowWin;
        GameplayEvents.OnRunLost += ShowLose;
    }

    private void OnDisable()
    {
        GameplayEvents.OnRunWon -= ShowWin;
        GameplayEvents.OnRunLost -= ShowLose;
    }

    private void OnDestroy()
    {
        _group.DOKill();
        _board.DOKill();
        _btnMainMenu.onClick.RemoveListener(MainMenuClicked);
        _btnExit.onClick.RemoveListener(ExitClicked);
    }

    private void ShowWin() => Show(_winText, _winSubtitle, _winColor);

    private void ShowLose() => Show(_loseText, _loseSubtitle, _loseColor);

    private void Show(string message, string subtitle, Color color)
    {
        _text.text = message;
        _text.color = color;
        _subtitle.text = subtitle;
        _board.DOKill();
        _board.localScale = Vector3.one * 0.8f;
        _board.DOScale(1f, _durationTransition).SetEase(Ease.OutBack).SetUpdate(true);
        _group.DOKill();
        _group.DOFade(1f, _durationTransition).SetUpdate(true);
        _group.interactable = true;
        _group.blocksRaycasts = true;
    }

    private void MainMenuClicked() => SceneManager.LoadScene(_mainMenuScene);

    private void ExitClicked() => Application.Quit();
}
