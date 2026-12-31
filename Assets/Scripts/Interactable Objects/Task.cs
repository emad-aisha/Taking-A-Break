using UnityEngine;

public enum TaskType {
    Null = -1, // aka N/A in terms of the character
    Tea = 0,
    Desk = 1,
    Headphones = 2,
    [InspectorName(null)] Count = 3
}

public class Task : MonoBehaviour {
    bool done = true;

    [Header("Stress Values")]
    [SerializeField] bool startDone = true;
    [Tooltip("This makes stress go DOWN"), SerializeField] float stressToSubtract;
    [SerializeField, Range(0, 20)] float weight = 1;

    [Header("Character Specific Values")]
    [SerializeField] TaskType taskType = TaskType.Null;
    [SerializeField] float busyTimer = 3; // time the character satisfied
    [Tooltip("This makes stress go UP"), SerializeField] float stressToAdd;

    public delegate void StatusHandler(bool done);
    public event StatusHandler OnStatusChanged;

    public delegate void CompleteHandler();
    public event CompleteHandler OnComplete;

    void Start() {
        done = startDone;
        OnStatusChanged(startDone); // update events
    }

    void OnDisable() {
        // TODO: see if this fucks anything up
        OnComplete = null;
        OnStatusChanged = null;
    }

    public void FailTask() {
        StressManager.instance.AddStress(stressToAdd);
    }

    public void StartTask() {
        if (done == false) return; // if already false, then ignore

        done = false;
        OnStatusChanged(done);
    }
    public void FinishTaskWithReward() {
        StressManager.instance.SubtractStress(stressToSubtract);
        SetDoneTrue();
        OnStatusChanged(done);
    }
    public void FinishTaskWithoutReward() {
        if (done == true) return; // if already true, then ignore

        SetDoneTrue();
        OnStatusChanged(done);
    }


    public bool GetStatus() => done;
    public TaskType GetTaskType() => taskType;
    public float GetBusyTime() => busyTimer;

    public float GetWeight() => weight;


    void SetDoneTrue() {
        //if (done == true) return;
        done = true;
        OnComplete?.Invoke();
    }

}
