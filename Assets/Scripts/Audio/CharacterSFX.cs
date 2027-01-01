using UnityEngine;

public enum CharacterFeeling {
    Want = 0,
    Happy,
    Fail
}


[RequireComponent(typeof(AudioSystem))]
[RequireComponent(typeof(Character))]
public class CharacterSFX : MonoBehaviour {
    Character character;
    AudioSystem audioSystem;

    void Start() {
        character = GetComponent<Character>();
        audioSystem = GetComponent<AudioSystem>();
        Character.OnFeelingChanged += HandleFeelingChange;
    }


    void HandleFeelingChange(CharacterFeeling feeling) {
        audioSystem.PlayAtIndex((int)feeling);
    }
}
