using UnityEngine;


public class TimeManager : MonoBehaviour {
    public static TimeManager instance;

    public delegate void TimeChangedHandler(float trackedTime);
    public event TimeChangedHandler OnTimeChanged;

    float trackedTime = 0;
    bool isTrackingTime = true;

    void Awake() {
        if (instance == null) { instance = this; }
        else {
            Debug.LogWarning("Duplicate Time Manager found on " + gameObject + ". Deleting Self");
            Destroy(this);
        }
    }

    void Start() {
        StopTrackingTime();

        StressManager.instance.OnLose += HandleLose;
        OnTimeChanged?.Invoke(trackedTime);
    }

    void OnDisable() { OnTimeChanged = null; }

    void Update() {
        if (isTrackingTime) {
            trackedTime += Time.deltaTime;
            OnTimeChanged?.Invoke(trackedTime);
        }
    }

    void HandleLose() {
        isTrackingTime = false;
    }

    // for pausing / losing
    public void StartTrackingTime() {
        StressManager.instance.StartTracking();
        Time.timeScale = 1;
        isTrackingTime = true;
    }
    public void StopTrackingTime() {
        StressManager.instance.StopTracking();
        Time.timeScale = 0;
        isTrackingTime = false;
    }

}
