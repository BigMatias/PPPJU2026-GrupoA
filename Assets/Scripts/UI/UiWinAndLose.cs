using DG.Tweening;
using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class WinAndLoseScreen : MonoBehaviour
{
    [SerializeField] private float _durationTransition = 2.5f;
    [SerializeField] private TextMeshProUGUI _text;
    [SerializeField] private Button _btnMainMenu;
    [SerializeField] private Button _btnExit;

    private CanvasGroup _group;

    private void Awake()
    {
        _group = GetComponent<CanvasGroup>();
    }

    private void Start()
    {
        _group.alpha = 0f;
        _group.interactable = false;
        _group.blocksRaycasts = false;

        DOTween.Init();

        _btnMainMenu.onClick.AddListener(MainMenuClicked);
        _btnExit.onClick.AddListener(ExitClicked);
        RunManager.Instance.RoundManager.OnWinGame += OnWinGame_ShowUI;
        RunManager.Instance.RoundManager.OnLoseGame += OnLoseGame_ShowUI;
    }

    private void OnDisable()
    {
        DOTween.KillAll();
        RunManager.Instance.RoundManager.OnWinGame -= OnWinGame_ShowUI;
        RunManager.Instance.RoundManager.OnLoseGame -= OnLoseGame_ShowUI;
    }

    private void OnDestroy()
    {
        _btnMainMenu.onClick.RemoveAllListeners();
        _btnExit.onClick.RemoveAllListeners();
    }

    private void OnWinGame_ShowUI()
    {
        _text.text = "YOU WIN!!!";
        _group.DOFade(1f, _durationTransition).SetUpdate(true);
        _group.interactable = true;
        _group.blocksRaycasts = true;
    }

    private void OnLoseGame_ShowUI()
    {
        _text.text ="YOU LOSE...";
        _group.DOFade(1f, _durationTransition).SetUpdate(true);
        _group.interactable = true;
        _group.blocksRaycasts = true;
    }

    private void MainMenuClicked()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene("MainMenu");
    }

    private void ExitClicked() => Application.Quit();
}