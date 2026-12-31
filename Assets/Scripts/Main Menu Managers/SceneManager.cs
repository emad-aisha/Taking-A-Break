using System.Collections;
using UnityEditor;
using UnityEngine;

[RequireComponent(typeof(IntroFade))]
public class SceneManager : MonoBehaviour {

    void Awake() {
        DontDestroyOnLoad(gameObject);
    }

    public void StartNewScene(string sceneToLoad) {
        StartCoroutine(StartGame(sceneToLoad));
    }

    public void QuitGame() {
        StartCoroutine(QuitGameCoroutine());
    }

    IEnumerator StartGame(string sceneToLoad) {
        GetComponent<IntroFade>().SetRaycatTarget(true);
        yield return StartCoroutine(GetComponent<IntroFade>().FadeOut());
        UnityEngine.SceneManagement.SceneManager.LoadScene(sceneToLoad);
    }

    IEnumerator QuitGameCoroutine() {
        GetComponent<IntroFade>().SetRaycatTarget(true);
        yield return StartCoroutine(GetComponent<IntroFade>().FadeOut());

#if UNITY_EDITOR
        EditorApplication.ExitPlaymode();
#else
        Application.Quit();
#endif
    }

}
