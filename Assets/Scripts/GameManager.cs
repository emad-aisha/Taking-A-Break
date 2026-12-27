using UnityEngine;

public class GameManager : MonoBehaviour {
    public static GameManager instance;
    SettingsData settings;

    void Awake() {
        if (!instance) instance = this;
        else {
            Debug.LogWarning("Found Duplicate GameManager. Deleting Self");
            Destroy(this);
        }
    }

    void Start() {
        settings = FindAnyObjectByType<SettingsData>();
        if (!settings) {
            // to make life easier so i dont have to join from the main menu
            Debug.LogWarning("Couldn't Find Settings Data. Creating One.");
            settings = new();
        }

        SetSettings();
    }


    void SetSettings() {
        settings.SetMusicVolume();
        settings.SetSFXVolume();
    }

    public bool GetMillisecondsToggle() => settings.GetMillisecondsToggle();

}
