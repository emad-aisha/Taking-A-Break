using UnityEngine;


public class TimeManager : MonoBehaviour {
    public static TimeManager instance;

    public delegate void TimeChangedHandler(float trackedTime);
    public event TimeChangedHandler OnTimeChanged;

    float trackedTime = 0;
    bool isTrackingTime = true;
    float ogTimeScale;

    void Awake() {
        if (instance == null) { instance = this; }
        else {
            Debug.LogWarning("Duplicate Time Manager found on " + gameObject + ". Deleting Self");
            Destroy(this);
        }

        ogTimeScale = Time.timeScale;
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
        StressManager.instance.gameObject.SetActive(true);
        Time.timeScale = ogTimeScale;
        isTrackingTime = true;
    }
    public void StopTrackingTime() {
        StressManager.instance.gameObject.SetActive(false);
        Time.timeScale = 0;
        isTrackingTime = false;
    }

}
