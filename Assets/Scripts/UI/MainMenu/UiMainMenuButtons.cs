using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class UiMainMenuButtons : MonoBehaviour
{
    [Header("Canvas references")]
    [SerializeField] private GameObject mainCanvas;
    [SerializeField] private GameObject settingsCanvas;
    [SerializeField] private GameObject creditsCanvas;

    [Header("Buttons reference")]
    [SerializeField] private Button playBtn;
    [SerializeField] private Button continueBtn;
    [SerializeField] private TMP_Text continueText;
    [SerializeField] private float disabledTextAlpha = 0.35f;
    [SerializeField] private Button settingsBtn;
    [SerializeField] private Button tutorialBtn;
    [SerializeField] private Button creditsBtn;
    [SerializeField] private Button quitBtn;
    [SerializeField] private Button settingsBtnBack;
    [SerializeField] private Button creditsBtnBack;

    [Header("Scenes")]
    [SerializeField] private string gameScene = "MainScene";
    [SerializeField] private string tutorialScene = "Tutorial";

    private void Awake()
    {
        playBtn.onClick.AddListener(NewGame);
        continueBtn.onClick.AddListener(ContinueGame);
        settingsBtn.onClick.AddListener(OpenSettings);
        tutorialBtn.onClick.AddListener(GoToTutorialScreen);
        creditsBtn.onClick.AddListener(OpenCredits);
        quitBtn.onClick.AddListener(QuitGame);
        settingsBtnBack.onClick.AddListener(CloseSettings);
        creditsBtnBack.onClick.AddListener(CloseCredits);
    }

    private void Start()
    {
        bool hasSave = SaveManager.HasValidSave();
        continueBtn.interactable = hasSave;
        continueText.alpha = hasSave ? 1f : disabledTextAlpha;
    }

    private void OnDestroy()
    {
        playBtn.onClick.RemoveListener(NewGame);
        continueBtn.onClick.RemoveListener(ContinueGame);
        settingsBtn.onClick.RemoveListener(OpenSettings);
        tutorialBtn.onClick.RemoveListener(GoToTutorialScreen);
        creditsBtn.onClick.RemoveListener(OpenCredits);
        quitBtn.onClick.RemoveListener(QuitGame);
        settingsBtnBack.onClick.RemoveListener(CloseSettings);
        creditsBtnBack.onClick.RemoveListener(CloseCredits);
    }

    private void NewGame()
    {
        SaveManager.ContinueRequested = false;
        SceneManager.LoadScene(gameScene);
    }

    private void ContinueGame()
    {
        SaveManager.ContinueRequested = true;
        SceneManager.LoadScene(gameScene);
    }

    private void OpenSettings()
    {
        settingsCanvas.SetActive(true);
        mainCanvas.SetActive(false);
    }

    private void GoToTutorialScreen() => SceneManager.LoadScene(tutorialScene);

    private void OpenCredits()
    {
        creditsCanvas.SetActive(true);
        mainCanvas.SetActive(false);
    }

    private void QuitGame() => Application.Quit();

    private void CloseSettings()
    {
        settingsCanvas.SetActive(false);
        mainCanvas.SetActive(true);
    }

    private void CloseCredits()
    {
        creditsCanvas.SetActive(false);
        mainCanvas.SetActive(true);
    }
}
