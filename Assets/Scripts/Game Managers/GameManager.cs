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
            Debug.LogWarning("Couldn't Find Settings Data. Using Prefab");
            GameObject createdSettingsObject = Instantiate(settingsFallback);
            settings = createdSettingsObject.GetComponent<SettingsData>();
        }

        pauseAction = InputActionManager.instance.GetAction("Pause");
        pauseAction.performed += TogglePauseMenu;

        StressManager.instance.OnLose += HandleLose;

        SetSettings();
    }


    void SetSettings() {
        settings.SetMusicVolume();
        settings.SetSFXVolume();
    }

    void TogglePauseMenu(InputAction.CallbackContext context) {
        if (IgnorePause()) return;

        isPaused = !isPaused;
        Pause();
    }

    void Pause() {
        pauseMenu.SetActive(isPaused); // oops :sob:

        if (isPaused) { TimeManager.instance.StopTrackingTime(); }
        else { TimeManager.instance.StartTrackingTime(); }
    }

    bool IgnorePause() {
        return tutorialMenu.activeSelf;
    }

    public bool GetMillisecondsToggle() => settings.GetMillisecondsToggle();

    public void HidePauseMenu() {
        isPaused = false;
        pauseMenu.SetActive(isPaused);
        TimeManager.instance.StartTrackingTime();
    }

    // for updating settings
    public void SetMusicVolume(float newVolume) { settings.SetMusicVolume(newVolume); }
    public void SetSFXVolume(float newVolume) { settings.SetSFXVolume(newVolume); }
    public void ToggleMilliseconds(bool newToggle) { settings.ToggleMilliseconds(newToggle); }

    // had to rewire waitforseconds cuz pasuing SOMEHOW doesnt work with them :cry:
    bool lost = false;
    public IEnumerator WaitForPausedSeconds(float secondsToWait) {
        float totalTimeWaited = 0;
        while (totalTimeWaited < secondsToWait) {
            if (!isPaused) totalTimeWaited += Time.deltaTime;
            //if (lost) break; // TODO: see if this broke anything later
            yield return null; // wait a frams ig idk
        }
    }

    void HandleLose() {
        lost = true;
    }

}
