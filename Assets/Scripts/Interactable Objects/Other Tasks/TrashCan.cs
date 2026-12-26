using System.Collections.Generic;
using UnityEngine;

[RequireComponent(typeof(Task))]
[RequireComponent(typeof(BoxCollider2D))]
public class TrashCan : MonoBehaviour {
    Task taskComponent;

    [SerializeField] List<Trash> trashObjects;
    int oldTrashActivity = 0;

    void Awake() {
        taskComponent = GetComponent<Task>();

        if (trashObjects.Count == 0) {
            trashObjects.AddRange(FindObjectsByType<Trash>());
        }
        for (int i = 0; i < trashObjects.Count; i++) {
            trashObjects[i].OnActivityChanged += CheckTrashActivity;
        }
    }


    void CheckTrashActivity(bool ignore) {
        int trashActive = 0;

        foreach (Trash trash in trashObjects) {
            if (trash.GetActive()) { trashActive++; }
        }
        if (trashActive > 0 && oldTrashActivity > trashActive) taskComponent.FinishTaskWithReward(); // reward for each trash thrown out
        else if (trashActive > 0) taskComponent.StartTask();

        oldTrashActivity = trashActive;
    }

}
