using System.Collections.Generic;
using UnityEngine;

public class TaskManager : MonoBehaviour {
    public static TaskManager instance;

    List<Task> tasks;
    int doneTasks = 0;
    float weightedTasks = 0;

    int completedTasks = 0; // this is a garbage way of doing this :sob:

    void Awake() {
        if (instance == null) { instance = this; }
        else {
            Debug.LogWarning("Duplicate Task Manager found on " + gameObject + ". Deleting Self");
            Destroy(this);
        }

        tasks = new();
        tasks.AddRange(FindObjectsByType<Task>());

        doneTasks = 0;
        for (int i = 0; i < tasks.Count; i++) {
            if (tasks[i].GetStatus()) doneTasks++;
            tasks[i].OnStatusChanged += HandleTaskStatusChange;
            tasks[i].OnComplete += HandleComplete;
        }
    }

    void Start() {
        StressManager.instance.OnLose += HandleLose;
    }

    void HandleTaskStatusChange(bool done) {
        int recountedDoneTasks = 0;
        weightedTasks = 0;
        for (int i = 0; i < tasks.Count; i++) {
            if (tasks[i].GetStatus()) {
                recountedDoneTasks++;
            }
            else {
                weightedTasks += tasks[i].GetWeight();
            }
        }
        doneTasks = recountedDoneTasks;
    }

    void HandleComplete() { completedTasks++; }

    public int GetDoneTasks() => doneTasks;
    public float GetUndoneTasks() => weightedTasks;

    public int GetCompletedTasks() => completedTasks;

    void HandleLose() {
        for (int i = 0; i < tasks.Count; i++) {
            tasks[i].enabled = false;
        }
    }
}
