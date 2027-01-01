using UnityEngine;

[RequireComponent(typeof(AudioSystem))]
public class MainMenuMusic : MonoBehaviour {

    void Start() {
        GetComponent<AudioSystem>().FadeVolume(0.8f, 1);
    }

}
