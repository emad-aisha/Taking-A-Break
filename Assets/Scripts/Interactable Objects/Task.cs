using UnityEngine;

public class Task : MonoBehaviour {
    bool done = true;

    public delegate void StatusHandler(bool done);
    public event StatusHandler OnStatusChanged;

    void Start() {
        if (Random.Range(0, 2) == 0) StartTask();
    }

    public void StartTask() { done = false; OnStatusChanged(done); }
    public void FinishTask() { done = true; OnStatusChanged(done); }

    public bool GetStatus() => done;

}
