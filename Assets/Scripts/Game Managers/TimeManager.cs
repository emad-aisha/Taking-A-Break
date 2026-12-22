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
        isTrackingTime = true;
        trackedTime = 0;
    }

    void OnDisable() { OnTimeChanged = null; }

    void Update() {
        if (isTrackingTime) {
            trackedTime += Time.deltaTime;
            OnTimeChanged?.Invoke(trackedTime);
        }
    }


    // for pausing / losing
    public void StartTrackingTime() => isTrackingTime = true;
    public void StopTrackingTime() => isTrackingTime = false;

}
