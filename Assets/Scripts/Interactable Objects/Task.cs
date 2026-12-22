using UnityEngine;

public class Task : MonoBehaviour {
    bool done = true;
    [SerializeField] float stressToSubtract;
    [SerializeField] bool canFailTask;
    [SerializeField] float stressToAdd;

    public delegate void StatusHandler(bool done);
    public event StatusHandler OnStatusChanged;


    public void FailTask() {
        if (!canFailTask) return;
        StressManager.instance.AddStress(stressToAdd);
    }

    public void StartTask() {
        done = false;
        OnStatusChanged(done);
    }
    public void FinishTask() {
        StressManager.instance.SubtractStress(stressToSubtract);
        done = true;
        OnStatusChanged(done);
    }

    public bool GetStatus() => done;

}
