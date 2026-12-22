using System.Collections.Generic;
using UnityEngine;

public class TaskManager : MonoBehaviour {
    public static TaskManager instance;

    List<Task> tasks;
    int doneTasks = 0;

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
        }
    }

    void HandleTaskStatusChange(bool done) {
        int recountedDoneTasks = 0;
        for (int i = 0; i < tasks.Count; i++) {
            if (tasks[i].GetStatus()) recountedDoneTasks++;
        }
        doneTasks = recountedDoneTasks;
    }

    public int GetDoneTasks() => doneTasks;
    public int GetUndoneTasks() => tasks.Count - doneTasks;


}
