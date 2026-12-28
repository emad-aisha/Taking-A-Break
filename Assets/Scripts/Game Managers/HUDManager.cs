using UnityEngine;
using TMPro;
using UnityEngine.UI;


public class HUDManager : MonoBehaviour {
    [SerializeField] TMP_Text timeText;
    [SerializeField] Image stressMeter;

    void Start() {
        TimeManager.instance.OnTimeChanged += HandleTimeChanged;
        StressManager.instance.OnStressChanged += HandleStressChanged;
    }

    void HandleTimeChanged(float trackedTime) {
        int minutes = Mathf.FloorToInt(trackedTime / 60);
        int hours = Mathf.FloorToInt(minutes / 60);
        int seconds = (int)(trackedTime % 60);
        float milliSeconds = ((trackedTime % 60) - seconds) * 100; // to make the .ToString work properly
        if (Mathf.RoundToInt(milliSeconds) == 100) milliSeconds = 0; // gets rid of this edge case (make the millisecond display hard to look at...)

        if (hours != 0) { timeText.text = hours.ToString() + ":"; } // this doesnt work but whatever
        else { timeText.text = ""; }

        timeText.text += minutes.ToString() + ":" + seconds.ToString("0#");
        if (GameManager.instance.GetMillisecondsToggle()) timeText.text += ":" + milliSeconds.ToString("0#");
    }

    void HandleStressChanged(float stressPercentage) {
        stressMeter.fillAmount = stressPercentage;
    }

}
