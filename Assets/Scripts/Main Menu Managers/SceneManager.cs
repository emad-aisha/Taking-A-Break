using UnityEngine;
using UnityEngine.SceneManagement;

public class SceneManager : MonoBehaviour {

    void Awake() {
        DontDestroyOnLoad(gameObject);
    }

    public void StartNewScene(string sceneToLoad) {
        UnityEngine.SceneManagement.SceneManager.LoadScene(sceneToLoad);
    }

    public void QuitGame() {
        Debug.Log("Quit");
        Application.Quit();
    }

}
