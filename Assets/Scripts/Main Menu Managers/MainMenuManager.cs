using UnityEngine;


public class MainMenuManager : MonoBehaviour {
    // shows the settings and stuff
    [SerializeField] GameObject mainMenu;
    [SerializeField] GameObject settingsMenu;
    [SerializeField] GameObject quitButton;
    [SerializeField] GameObject creditsMenu;

    enum Menu {
        Main, Settings, Credits
    }

    void Start() {
        if (Application.platform == RuntimePlatform.WebGLPlayer) {
            quitButton.SetActive(false);
        }
    }

    public void ReturnToMainMenu() {
        SetMenu(Menu.Main);
    }

    public void OpenSettings() {
        SetMenu(Menu.Settings);
    }

    public void OpenCredits() {
        SetMenu(Menu.Credits);
    }

    void SetMenu(Menu menuToSetActive) {
        mainMenu.SetActive(false);
        settingsMenu.SetActive(false);
        creditsMenu.SetActive(false);

        switch (menuToSetActive) {
            case Menu.Main: mainMenu.SetActive(true); break;
            case Menu.Settings: settingsMenu.SetActive(true); break;
            case Menu.Credits: creditsMenu.SetActive(true); break;
        }
    }

}
