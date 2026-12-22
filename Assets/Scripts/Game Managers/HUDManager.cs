using UnityEngine;
using TMPro;


public class HUDManager : MonoBehaviour {
    [SerializeField] TMP_Text timeText;

    void Start() {
        TimeManager.instance.OnTimeChanged += HandleTimeChanged;
    }

    void HandleTimeChanged(float trackedTime) {
        int minutes = Mathf.FloorToInt(trackedTime / 60);
        int seconds = (int)(trackedTime % 60);
        float milliSeconds = ((trackedTime % 60) - seconds) * 100; // to make the .ToString work properly
        if (Mathf.RoundToInt(milliSeconds) == 100) milliSeconds = 0; // gets rid of this edge case (make the millisecond display hard to look at...)


        timeText.text = minutes.ToString() + ":" + seconds.ToString("0#") + ":" + milliSeconds.ToString("0#");
    }


}
