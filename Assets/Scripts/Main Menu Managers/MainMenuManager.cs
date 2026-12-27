using UnityEngine;


public class MainMenuManager : MonoBehaviour {
    // shows the settings and stuff
    [SerializeField] GameObject mainMenu;
    [SerializeField] GameObject settingsMenu;

    public void ReturnToMainMenu() {
        mainMenu.SetActive(true);
        settingsMenu.SetActive(false);
    }

    public void OpenSettings() {
        mainMenu.SetActive(false);
        settingsMenu.SetActive(true);
    }

}
