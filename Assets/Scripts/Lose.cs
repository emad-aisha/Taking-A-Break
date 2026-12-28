using TMPro;
using UnityEngine;

public class Lose : MonoBehaviour {

    [SerializeField] GameObject losePanel;
    [SerializeField] TMP_Text timeText;
    [SerializeField] TMP_Text taskText;


    void Start() {
        Character.OnFinishLose += HandleLose;
        TimeManager.instance.OnTimeChanged += HandleTimeChange;
    }

    void HandleLose() {
        taskText.text = TaskManager.instance.GetCompletedTasks().ToString() + " tasks";
        losePanel.SetActive(true);
    }

    // copied from HUDManager
    void HandleTimeChange(float trackedTime) {
        int minutes = Mathf.FloorToInt(trackedTime / 60);
        int hours = Mathf.FloorToInt(minutes / 60);
        int seconds = (int)(trackedTime % 60);
        float milliSeconds = ((trackedTime % 60) - seconds) * 100; // to make the .ToString work properly
        if (Mathf.RoundToInt(milliSeconds) == 100) milliSeconds = 0; // gets rid of this edge case (make the millisecond display hard to look at...)

        if (hours != 0) { timeText.text = hours.ToString() + ":"; }
        else { timeText.text = ""; }

        timeText.text += minutes.ToString() + ":" + seconds.ToString("0#");
        if (GameManager.instance.GetMillisecondsToggle()) timeText.text += ":" + milliSeconds.ToString("0#");
    }

}
