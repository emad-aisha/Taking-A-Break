using System.Collections;
using Unity.VectorGraphics;
using UnityEngine;
using UnityEngine.UI;

public class IntroFade : MonoBehaviour {

    [SerializeField] Image image;
    [SerializeField] float wait;
    [SerializeField] float fadeTime;
    [SerializeField] float afterWait;
    [SerializeField] bool fadeOut = true;
    [SerializeField] bool doesDestroy = true;
    [SerializeField] bool startCoroutineOnPlay = true;

    float originalTimeScale;
    void Start() {
        if (startCoroutineOnPlay) StartCoroutine(FadeOut());
        originalTimeScale = Time.timeScale;
        if (UnityEngine.SceneManagement.SceneManager.GetActiveScene().name == "Main Menu") originalTimeScale = 1; // this works but... :sob:
    }

    public void SetImage(Image newImage) {
        image = newImage;
    }

    public IEnumerator FadeOut() {
        if (fadeOut) image.color = GetColor(1);
        else image.color = GetColor(0);

        yield return new WaitForSecondsRealtime(wait);

        float timeWaited = 0;
        while (timeWaited <= fadeTime) {
            Time.timeScale = 1; // just in case in case
            yield return null;
            timeWaited += Time.deltaTime;
            if (fadeOut) image.color = GetColor(1 - (timeWaited / fadeTime)); // 1 -> 0
            else image.color = GetColor(timeWaited / fadeTime); // 0 -> 1
        }
        yield return new WaitForSecondsRealtime(afterWait);
        if (doesDestroy) Destroy(image);

        Time.timeScale = originalTimeScale;
    }

    Color GetColor(float alphaPercent) {
        alphaPercent = Mathf.Clamp(alphaPercent, 0, 1);

        Color finalColor = image.color;
        finalColor.a = alphaPercent;
        return finalColor;
    }

    public void SetRaycatTarget(bool value) { image.raycastTarget = value; }
}
