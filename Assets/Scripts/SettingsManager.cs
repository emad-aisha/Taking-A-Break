using UnityEngine;
using UnityEngine.UI;

public class SettingsManager : MonoBehaviour {

    [SerializeField] SettingsData settingsData;

    [Header("UI")]
    [SerializeField] Slider musicSlider;
    [SerializeField] Slider sfxSlider;
    [SerializeField] Toggle millisecondsTogle;

    void Start() {
        if (!settingsData) settingsData = FindAnyObjectByType<SettingsData>();

        musicSlider.value = settingsData.GetMusicVolume();
        sfxSlider.value = settingsData.GetSFXVolume();
        millisecondsTogle.isOn = settingsData.GetMillisecondsToggle();
    }

    public void SetMusicValue(float value) {
        settingsData.SetMusicVolume(value);
    }

    public void SeSFXValue(float value) {
        settingsData.SetSFXVolume(value);
    }

    public void SetMillisecondsToggle(bool value) {
        settingsData.ToggleMilliseconds(value);
    }

}
