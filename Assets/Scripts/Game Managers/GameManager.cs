using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;

public class GameManager : MonoBehaviour {
    public static GameManager instance;
    SettingsData settings;

    [SerializeField] GameObject tutorialMenu;
    [SerializeField] GameObject settingsFallback;
    [SerializeField] GameObject pauseMenu;

    InputAction pauseAction;
    bool isPaused = false;
    public bool isInTutorial = true;

    delegate void PauseHandler(bool isPaused);
    event PauseHandler OnPause;

    void Awake() {
        if (!instance) instance = this;
        else {
            Debug.LogWarning("Found Duplicate GameManager. Deleting Self");
            Destroy(this);
        }

        OnPause += Pause;
    }

    void OnDisable() {
        OnPause = null;
    }

    void Start() {
        settings = FindAnyObjectByType<SettingsData>();
        if (!settings) {
            // to make life easier so i dont have to join from the main menu
            Debug.LogWarning("Couldn't Find Settings Data. Using Prefab");
            GameObject createdSettingsObject = Instantiate(settingsFallback);
            settings = createdSettingsObject.GetComponent<SettingsData>();
        }

        pauseAction = InputActionManager.instance.GetAction("Pause");
        pauseAction.performed += TogglePauseMenu;

        SetSettings();
    }


    void SetSettings() {
        settings.SetMusicVolume();
        settings.SetSFXVolume();
    }

    void TogglePauseMenu(InputAction.CallbackContext context) {
        if (isInTutorial) return;

        isPaused = !isPaused;
        OnPause?.Invoke(isPaused);
    }

    void Pause(bool isPaused) {
        pauseMenu.SetActive(isPaused); // oops :sob:

        if (isPaused) { TimeManager.instance.StopTrackingTime(); }
        else { TimeManager.instance.StartTrackingTime(); }
    }

    public bool GetMillisecondsToggle() => settings.GetMillisecondsToggle();

    public void ResetTimeScale() {
        Time.timeScale = 1;
    }

    public void HidePauseMenu() {
        isPaused = false;
        pauseMenu.SetActive(isPaused);
        TimeManager.instance.StartTrackingTime();
    }

    // for updating settings
    public void SetMusicVolume(float newVolume) { settings.SetMusicVolume(newVolume); }
    public void SetSFXVolume(float newVolume) { settings.SetSFXVolume(newVolume); }
    public void ToggleMilliseconds(bool newToggle) { settings.ToggleMilliseconds(newToggle); }

    public bool GetIsPaused() => isPaused;

    // had to rewire waitforseconds cuz pasuing SOMEHOW doesnt work with them :cry:
    public IEnumerator WaitForPausedSeconds(float secondsToWait) {
        float totalTimeWaited = 0;
        while (totalTimeWaited < secondsToWait) {
            if (!isPaused) totalTimeWaited += Time.deltaTime;
            //if (lost) break; // TODO: see if this broke anything later
            yield return null; // wait a frams ig idk
        }
    }

}
