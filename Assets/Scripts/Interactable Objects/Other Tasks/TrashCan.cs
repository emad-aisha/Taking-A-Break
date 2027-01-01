using System.Collections.Generic;
using UnityEngine;

[RequireComponent(typeof(Task))]
[RequireComponent(typeof(BoxCollider2D))]
public class TrashCan : MonoBehaviour {
    Task taskComponent;

    [SerializeField] List<Trash> trashObjects;

    void Awake() {
        taskComponent = GetComponent<Task>();
    }

    void Start() {
        if (trashObjects.Count == 0) {
            trashObjects.AddRange(FindObjectsByType<Trash>());
        }
        for (int i = 0; i < trashObjects.Count; i++) {
            trashObjects[i].OnActivityChanged += CheckTrashActivity;
        }

        StressManager.instance.OnLose += HandleLose;
    }


    void CheckTrashActivity(bool value) {
        if (!value) taskComponent.FinishTaskWithReward(); // reward for each trash thrown out
        else taskComponent.StartTask();
    }

    void HandleLose() {
        foreach (Trash trash in trashObjects) {
            trash.enabled = false;
        }
    }

}
