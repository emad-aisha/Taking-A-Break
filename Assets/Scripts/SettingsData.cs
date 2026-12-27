using UnityEngine;

public class SettingsData : MonoBehaviour {

    [SerializeField] float musicVolume;
    [SerializeField] float sfxVolume;
    [SerializeField] bool toggleMilliseconds;

    void Start() {
        DontDestroyOnLoad(gameObject);
    }

    // setters
    public void SetMusicVolume(float newVolume) {
        musicVolume = newVolume;
        AudioSystemManager.instance.SetMusicVolume(musicVolume);
    }
    public void SetSFXVolume(float newVolume) {
        sfxVolume = newVolume;
        AudioSystemManager.instance.SetSFXVolume(sfxVolume);
    }

    public void SetMusicVolume() { AudioSystemManager.instance.SetMusicVolume(musicVolume); }
    public void SetSFXVolume() { AudioSystemManager.instance.SetSFXVolume(sfxVolume); }
    public void ToggleMilliseconds(bool newToggle) { toggleMilliseconds = newToggle; }

    // getter
    public bool GetMillisecondsToggle() => toggleMilliseconds;

}
