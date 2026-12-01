using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class UIScreenSettings : MonoBehaviour
{
    [SerializeField] private Toggle _toggleVSync;
    [SerializeField] private Toggle _toggleFullscreen;
    [SerializeField] private Slider _sliderFPS;
    [SerializeField] private TMP_Dropdown _dropdownResolution;

    [SerializeField] private TextMeshProUGUI _textFPS;

    [Header("Configuracion FPS")]
    [SerializeField] private int minFps = 30;
    [SerializeField] private int maxFps = 240;

    private List<Resolution> _filteredResolutions = new();

    private void Start()
    {
        _toggleVSync.onValueChanged.AddListener(ToggleVSync);
        _toggleFullscreen.onValueChanged.AddListener(SetFullscreen);
        _sliderFPS.onValueChanged.AddListener(SetFramerate);
        _dropdownResolution.onValueChanged.AddListener(SetResolution);

        SetupFpsSlider();
        SetupResolutions();
        SetupFullscreen();

        _toggleVSync.SetIsOnWithoutNotify(false);
        ToggleVSync(false);
        SetFramerate(60.0f);
    }

    private void OnDestroy()
    {
        _toggleVSync.onValueChanged.RemoveAllListeners();
        _sliderFPS.onValueChanged.RemoveAllListeners();
        _dropdownResolution.onValueChanged.RemoveAllListeners();
    }

    private void SetupFpsSlider()
    {
        QualitySettings.vSyncCount = 0;

        _sliderFPS.minValue = minFps;
        _sliderFPS.maxValue = maxFps;
        _sliderFPS.wholeNumbers = true;

        int savedFps = PlayerPrefs.GetInt("TargetFPS", 60);
        savedFps = Mathf.Clamp(savedFps, minFps, maxFps);

        _sliderFPS.SetValueWithoutNotify(savedFps);
        SetFramerate(savedFps);
    }

    private void SetupResolutions()
    {
        Resolution[] allResolutions = Screen.resolutions;
        _dropdownResolution.ClearOptions();
        _filteredResolutions.Clear();

        List<string> options = new();
        HashSet<string> addedSizes = new();
        int currentResolutionIndex = 0;

        for (int i = allResolutions.Length - 1; i >= 0; i--)
        {
            string label = $"{allResolutions[i].width} x {allResolutions[i].height}";

            if (addedSizes.Add(label))
            {
                _filteredResolutions.Add(allResolutions[i]);
                options.Add(label);

                if (allResolutions[i].width == Screen.currentResolution.width &&
                    allResolutions[i].height == Screen.currentResolution.height)
                {
                    currentResolutionIndex = _filteredResolutions.Count - 1;
                }
            }
        }

        _dropdownResolution.AddOptions(options);

        int savedIndex = PlayerPrefs.GetInt("ResolutionIndex", currentResolutionIndex);
        savedIndex = Mathf.Clamp(savedIndex, 0, _filteredResolutions.Count - 1);

        _dropdownResolution.value = savedIndex;
        _dropdownResolution.RefreshShownValue();
        _dropdownResolution.onValueChanged.AddListener(SetResolution);
    }

    private void ToggleVSync(bool isOn)
    {
        PlayerPrefs.SetInt("VSync", isOn ? 1 : 0);
        PlayerPrefs.Save();
        QualitySettings.vSyncCount = PlayerPrefs.GetInt("VSync");
    }

    private void SetFramerate(float value)
    {
        _toggleVSync.SetIsOnWithoutNotify(false);
        ToggleVSync(false);
        ApplyFps(Mathf.RoundToInt(value));
    }

    public void SetResolution(int index)
    {
        Resolution res = _filteredResolutions[index];
        FullScreenMode mode = _toggleFullscreen.isOn ? FullScreenMode.FullScreenWindow : FullScreenMode.Windowed;

        Screen.SetResolution(res.width, res.height, mode);
        PlayerPrefs.SetInt("ResolutionIndex", index);
        PlayerPrefs.Save();
    }

    private void SetupFullscreen()
    {
        bool isFullscreen = PlayerPrefs.GetInt("Fullscreen", 1) == 1;
        _toggleFullscreen.isOn = isFullscreen;
        Screen.fullScreenMode = isFullscreen ? FullScreenMode.FullScreenWindow : FullScreenMode.Windowed;

        _toggleFullscreen.onValueChanged.AddListener(SetFullscreen);
    }

    public void SetFullscreen(bool isFullscreen)
    {
        Screen.fullScreenMode = isFullscreen ? FullScreenMode.FullScreenWindow : FullScreenMode.Windowed;
        PlayerPrefs.SetInt("Fullscreen", isFullscreen ? 1 : 0);
        PlayerPrefs.Save();
    }

    private void ApplyFps(int fps)
    {
        Application.targetFrameRate = fps;
        if (_textFPS != null)
            _textFPS.text = $"{fps} FPS";

        PlayerPrefs.SetInt("TargetFPS", fps);
        PlayerPrefs.Save();
    }
}