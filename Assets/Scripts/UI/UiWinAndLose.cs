using DG.Tweening;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

[RequireComponent(typeof(CanvasGroup))]
public class UiWinAndLose : MonoBehaviour
{
    [SerializeField] private float _durationTransition = 2.5f;
    [SerializeField] private TextMeshProUGUI _text;
    [SerializeField] private Button _btnMainMenu;
    [SerializeField] private Button _btnExit;
    [SerializeField] private string _winText = "YOU WIN!!!";
    [SerializeField] private string _loseText = "YOU LOSE...";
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
        _btnMainMenu.onClick.RemoveListener(MainMenuClicked);
        _btnExit.onClick.RemoveListener(ExitClicked);
    }

    private void ShowWin() => Show(_winText);

    private void ShowLose() => Show(_loseText);

    private void Show(string message)
    {
        _text.text = message;
        _group.DOKill();
        _group.DOFade(1f, _durationTransition).SetUpdate(true);
        _group.interactable = true;
        _group.blocksRaycasts = true;
    }

    private void MainMenuClicked() => SceneManager.LoadScene(_mainMenuScene);

    private void ExitClicked() => Application.Quit();
}
