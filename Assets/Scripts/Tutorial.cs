using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class Tutorial : MonoBehaviour {

    [SerializeField] GameObject panel;
    [SerializeField] List<GameObject> screens;
    [SerializeField] Button nextButton;
    [SerializeField] Button backButton;
    int index = 0;

    void Awake() {
        panel.SetActive(true);
    }
    void Start() {
        TimeManager.instance.StopTrackingTime();
        SetScreen();
        SetInactive();
    }

    public void NextScreen() {
        index = Mathf.Clamp(index + 1, 0, screens.Count - 1);
        SetScreen();

        SetInactive();
    }

    public void PastScreen() {
        index = Mathf.Clamp(index - 1, 0, screens.Count - 1);
        SetScreen();

        SetInactive();
    }

    public void SkipTutorial() {
        TimeManager.instance.StartTrackingTime();
        GameManager.instance.isInTutorial = false;
        panel.SetActive(false);
    }


    bool SetInactive() {
        if (index == screens.Count - 1) {
            nextButton.interactable = false;
            backButton.interactable = true;
            return true;
        }
        else if (index == 0) {
            nextButton.interactable = true;
            backButton.interactable = false;
            return true;
        }

        nextButton.interactable = true;
        backButton.interactable = true;
        return false;
    }

    void SetScreen() {
        for (int i = 0; i < screens.Count; i++) { screens[i].SetActive(false); }
        screens[index].SetActive(true);
    }

}
