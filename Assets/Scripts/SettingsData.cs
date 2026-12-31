using UnityEngine;

public class SettingsData : MonoBehaviour {
    public static SettingsData instace;

    [SerializeField] float musicVolume;
    [SerializeField] float sfxVolume;
    [SerializeField] bool toggleMilliseconds;

    void Awake() {
        if (instace == null) instace = this;
        else Destroy(this);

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

    // getters
    public float GetMusicVolume() => musicVolume;
    public float GetSFXVolume() => sfxVolume;
    public bool GetMillisecondsToggle() => toggleMilliseconds;

}
