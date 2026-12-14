using UnityEngine;
using UnityEngine.Audio;
using UnityEngine.UI;

public class VolumeSettings : MonoBehaviour
{
    [SerializeField] private AudioMixer audioMixer;
    [SerializeField] private Slider musicSlider;
    [SerializeField] private Slider sfxSlider;
    [SerializeField] private Slider uiSlider;
    [SerializeField] private float defaultVolume = 0.75f;

    private void Awake()
    {
        musicSlider.onValueChanged.AddListener(SetMusicVolume);
        sfxSlider.onValueChanged.AddListener(SetSFXVolume);
        uiSlider.onValueChanged.AddListener(SetUIVolume);
    }

    private void Start()
    {
        LoadVolumes();
    }

    private void OnDestroy()
    {
        musicSlider.onValueChanged.RemoveListener(SetMusicVolume);
        sfxSlider.onValueChanged.RemoveListener(SetSFXVolume);
        uiSlider.onValueChanged.RemoveListener(SetUIVolume);
    }

    public void SetMusicVolume(float volume) => ApplyVolume("Music", "musicVolume", volume);
    public void SetSFXVolume(float volume) => ApplyVolume("SFX", "sfxVolume", volume);
    public void SetUIVolume(float volume) => ApplyVolume("UI", "uiVolume", volume);

    private void ApplyVolume(string mixerParam, string prefsKey, float volume)
    {
        volume = Mathf.Clamp(volume, 0.0001f, 1f);
        audioMixer.SetFloat(mixerParam, Mathf.Log10(volume) * 20);
        PlayerPrefs.SetFloat(prefsKey, volume);
    }

    private void LoadVolumes()
    {
        float music = PlayerPrefs.GetFloat("musicVolume", defaultVolume);
        float sfx = PlayerPrefs.GetFloat("sfxVolume", defaultVolume);
        float ui = PlayerPrefs.GetFloat("uiVolume", defaultVolume);

        musicSlider.SetValueWithoutNotify(music);
        sfxSlider.SetValueWithoutNotify(sfx);
        uiSlider.SetValueWithoutNotify(ui);

        ApplyVolume("Music", "musicVolume", music);
        ApplyVolume("SFX", "sfxVolume", sfx);
        ApplyVolume("UI", "uiVolume", ui);
    }
}
