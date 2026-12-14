using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class UiPause : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private PauseManager _pauseManager;
    [SerializeField] private Button _btnPause;
    [SerializeField] private GameObject _panelPause;
    [SerializeField] private GameObject _panelSettings;
    [SerializeField] private Button _btnContinue;
    [SerializeField] private Button _btnSettings;
    [SerializeField] private Button _btnSettingsBack;
    [SerializeField] private Button _btnMainMenu;
    [SerializeField] private Button _btnExit;
    [SerializeField] private string _mainMenuScene = "MainMenu";

    [Header("Sounds")]
    [SerializeField] private AudioClip _pauseOnSound;
    [SerializeField] private AudioClip _pauseOffSound;

    private void Awake()
    {
        _panelPause.SetActive(false);

        _btnPause.onClick.AddListener(PausePressed);
        _btnContinue.onClick.AddListener(ContinuePressed);
        _btnSettings.onClick.AddListener(SettingsPressed);
        _btnSettingsBack.onClick.AddListener(SettingsBackPressed);
        _btnMainMenu.onClick.AddListener(MainMenuPressed);
        _btnExit.onClick.AddListener(ExitPressed);
    }

    private void OnDestroy()
    {
        _btnPause.onClick.RemoveListener(PausePressed);
        _btnContinue.onClick.RemoveListener(ContinuePressed);
        _btnSettings.onClick.RemoveListener(SettingsPressed);
        _btnSettingsBack.onClick.RemoveListener(SettingsBackPressed);
        _btnMainMenu.onClick.RemoveListener(MainMenuPressed);
        _btnExit.onClick.RemoveListener(ExitPressed);
    }

    private void PausePressed()
    {
        if (_pauseManager.IsPaused)
            return;

        _pauseManager.SetPaused(true);
        _panelPause.SetActive(true);
        AudioEvents.RaisePlaySFX(_pauseOnSound);
    }

    private void ContinuePressed()
    {
        _panelPause.SetActive(false);
        _panelSettings.SetActive(false);
        _pauseManager.SetPaused(false);
        AudioEvents.RaisePlaySFX(_pauseOffSound);
    }

    private void SettingsPressed()
    {
        _panelSettings.SetActive(true);
        _panelPause.SetActive(false);
    }

    private void SettingsBackPressed()
    {
        _panelSettings.SetActive(false);
        _panelPause.SetActive(true);
    }

    private void MainMenuPressed()
    {
        _pauseManager.SetPaused(false);
        SceneManager.LoadScene(_mainMenuScene);
    }

    private void ExitPressed() => Application.Quit();
}
