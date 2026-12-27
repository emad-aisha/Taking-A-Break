using UnityEngine;


public class MainMenuManager : MonoBehaviour {
    // shows the settings and stuff
    [SerializeField] GameObject mainMenu;
    [SerializeField] GameObject settingsMenu;
    [SerializeField] GameObject quitButton;

    void Start() {
        if (Application.platform == RuntimePlatform.WebGLPlayer) {
            quitButton.SetActive(false);
        }
    }

    public void ReturnToMainMenu() {
        mainMenu.SetActive(true);
        settingsMenu.SetActive(false);
    }

    public void OpenSettings() {
        mainMenu.SetActive(false);
        settingsMenu.SetActive(true);
    }

}
