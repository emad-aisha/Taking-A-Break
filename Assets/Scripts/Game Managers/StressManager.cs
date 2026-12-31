using UnityEngine;

public enum StressLevel {
    Low,
    Medium,
    MediumHigh,
    High,
    Max
}

public class StressManager : MonoBehaviour {
    public static StressManager instance;

    [SerializeField] float maxStress = 100;
    [SerializeField] float defaultStressGain = 0.5f;
    [SerializeField] float stressMultiplier = 0.5f;
    [SerializeField, Range(0, 0.1f)] float stressMultiplierGain = 0.5f;
    float totalStressMultiplier;
    float stressMeter = 0;

    [Header("Stress Levels")]
    [SerializeField, Range(0, 1)] float lowStress;
    [SerializeField, Range(0, 1)] float mediumStress;
    [SerializeField, Range(0, 1)] float mediumhighStress;
    [SerializeField, Range(0, 1)] float highStress;
    StressLevel currentStressLevel = StressLevel.Low;

    bool stopTracking = false;


    public delegate void StressChangedHandler(float stressPercentage);
    public event StressChangedHandler OnStressChanged;

    public delegate void LoseHandler();
    public event LoseHandler OnLose;

    public delegate void StressLevelHandler(StressLevel stressLevel);
    public event StressLevelHandler OnStressLevelChanged;

    void Awake() {
        if (instance == null) { instance = this; }
        else {
            Debug.LogWarning("Duplicate Stress Manager found on " + gameObject + ". Deleting Self");
            Destroy(this);
        }

        OnLose += HandleLose;
    }

    void OnDisable() {
        OnStressChanged = null;
        OnLose = null;
        OnStressLevelChanged = null;
    }

    void Update() {
        if (stopTracking) return;
        totalStressMultiplier = TaskManager.instance.GetUndoneTasks() + defaultStressGain;
        totalStressMultiplier *= stressMultiplier;

        stressMeter += Time.deltaTime * totalStressMultiplier;
        stressMeter = Mathf.Clamp(stressMeter, 0, maxStress);

        OnStressChanged?.Invoke(stressMeter / maxStress);

        stressMultiplier += Time.deltaTime * stressMultiplierGain;

        CheckStressLevel();
        if (stressMeter >= maxStress) OnLose?.Invoke();
    }


    public void AddStress(float value) {
        Mathf.Clamp(stressMeter += value, 0, maxStress);
        OnStressChanged?.Invoke(stressMeter / maxStress);
    }
    public void SubtractStress(float value) {
        AddStress(-value);
    }

    public void StopTracking() { stopTracking = true; }
    public void StartTracking() { stopTracking = false; }

    void CheckStressLevel() {
        float stressPercent = stressMeter / maxStress;

        if (stressPercent >= maxStress) { TrySetStressLevel(StressLevel.Max); }
        else if (stressPercent >= highStress) { TrySetStressLevel(StressLevel.High); }
        else if (stressPercent >= mediumhighStress) { TrySetStressLevel(StressLevel.MediumHigh); }
        else if (stressPercent >= mediumStress) { TrySetStressLevel(StressLevel.Medium); }
        else if (stressPercent >= lowStress) { TrySetStressLevel(StressLevel.Low); }
    }

    void TrySetStressLevel(StressLevel stressLevel) {
        if (currentStressLevel != stressLevel) OnStressLevelChanged?.Invoke(stressLevel);
        currentStressLevel = stressLevel;
    }


    void HandleLose() {
        InputActionManager.instance.DisableActionMap();
        gameObject.SetActive(false);
    }

}
