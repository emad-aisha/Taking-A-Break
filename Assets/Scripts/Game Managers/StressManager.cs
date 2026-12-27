using UnityEngine;


public class StressManager : MonoBehaviour {
    public static StressManager instance;

    [SerializeField] float maxStress = 100;
    [SerializeField] float stressMultiplier = 1;
    float stressMeter = 0;


    public delegate void StressChangedHandler(float stressPercentage);
    public event StressChangedHandler OnStressChanged;

    void Awake() {
        if (instance == null) { instance = this; }
        else {
            Debug.LogWarning("Duplicate Stress Manager found on " + gameObject + ". Deleting Self");
            Destroy(this);
        }
    }

    void OnDisable() { OnStressChanged = null; }

    void Update() {
        stressMultiplier = TaskManager.instance.GetUndoneTasks() + 1;

        stressMeter += Time.deltaTime * stressMultiplier;
        OnStressChanged?.Invoke(stressMeter / maxStress);

        if (stressMeter >= maxStress) Debug.Log("Lose");
    }


    public void AddStress(float value) {
        Mathf.Clamp(stressMeter += value, 0, maxStress);
        OnStressChanged?.Invoke(stressMeter / maxStress);
    }
    public void SubtractStress(float value) {
        AddStress(-value);
    }


}
