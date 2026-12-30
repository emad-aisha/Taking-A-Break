using UnityEngine;

public class StressManager : MonoBehaviour {
    public static StressManager instance;

    [SerializeField] float maxStress = 100;
    [SerializeField] float defaultStressGain = 0.5f;
    [SerializeField] float stressMultiplier = 0.5f;
    [SerializeField, Range(0, 0.1f)] float stressMultiplierGain = 0.5f;
    float totalStressMultiplier;
    float stressMeter = 0;

    bool stopTracking = false;


    public delegate void StressChangedHandler(float stressPercentage);
    public event StressChangedHandler OnStressChanged;

    public delegate void LoseHandler();
    public event LoseHandler OnLose;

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
    }

    void Update() {
        if (stopTracking) return;
        totalStressMultiplier = TaskManager.instance.GetUndoneTasks() + defaultStressGain;
        totalStressMultiplier *= stressMultiplier;

        stressMeter += Time.deltaTime * totalStressMultiplier;
        stressMeter = Mathf.Clamp(stressMeter, 0, maxStress);

        OnStressChanged?.Invoke(stressMeter / maxStress);

        stressMultiplier += Time.deltaTime * stressMultiplierGain;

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


    void HandleLose() {
        InputActionManager.instance.DisableActionMap();
        gameObject.SetActive(false);
    }

}
