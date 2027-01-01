using UnityEngine;
using System.Collections.Generic;

public class Music : MonoBehaviour {

    [Tooltip("Keep this in the order:/n/tDrums/n/tLayers (1 -> 4)/n/tLose")]
    [SerializeField] List<AudioSystem> audioSystems;
    [SerializeField] float originalVolume = 0.8f;

    enum MusicIndex {
        Drums = 0,
        Layer1, Layer2, Layer3,
        Lose
    }

    void Start() {
        PlayAllLayers();
        PauseAllLayers();
        HandleStressLevelChanged(StressLevel.Low);
        StressManager.instance.OnStressLevelChanged += HandleStressLevelChanged;
        StressManager.instance.OnLose += HandleLose;
    }

    void HandleStressLevelChanged(StressLevel stressLevel) {

        // to play multiple layers
        Debug.Log("Playing " + stressLevel);
        PlayAudioSystem(MusicIndex.Drums);

        for (int i = audioSystems.Count - 1; i >= 0; i--) {
            if (i <= (int)stressLevel) PlayAudioSystem(i);
            else PauseAudioSystem(i);
        }

        for (int i = (int)stressLevel; i >= 0; i--) {
            PlayAudioSystem((MusicIndex)i);
        }
    }

    void HandleLose() {
        StressManager.instance.OnStressLevelChanged -= HandleStressLevelChanged; // just in case

        FadeAllLayers();
        PlayAudioSystem(MusicIndex.Lose);
    }

    void FadeAllLayers() {
        for (int i = 0; i < audioSystems.Count; i++) {
            PauseWithFadeAudioSystem(i);
        }
    }


    void PauseAllLayers() {
        for (int i = 0; i < audioSystems.Count; i++) {
            PauseAudioSystem(i);
        }
    }

    void PlayAllLayers() {
        for (int i = 0; i < audioSystems.Count; i++) {
            GetAudioSystem(i).Play();
        }
    }

    // TODO: this audio stuff need to fade
    AudioSystem GetAudioSystem(MusicIndex index) => audioSystems[(int)index];
    AudioSystem GetAudioSystem(int index) => audioSystems[index];

    void PlayAudioSystem(MusicIndex index) => GetAudioSystem(index).FadeVolume(originalVolume);
    void PlayAudioSystem(int index) => GetAudioSystem(index).FadeVolume(originalVolume);

    void PauseAudioSystem(int index) => GetAudioSystem(index).FadeVolume(0);
    void PauseWithFadeAudioSystem(int index) => GetAudioSystem(index).FadeVolume(0, 1);

}
