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
        // todo: make a way for this to go up faster with the amount of UNDONE tasks (maybe a task manager?)
        stressMeter += Time.deltaTime * stressMultiplier;
        OnStressChanged?.Invoke(stressMeter / maxStress);

        if (stressMeter >= maxStress) Debug.Log("Lose");
    }



}
