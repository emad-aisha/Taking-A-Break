using System.Collections.Generic;
using UnityEngine;

[RequireComponent(typeof(Task))]
[RequireComponent(typeof(BoxCollider2D))]
public class TrashCan : MonoBehaviour {
    Task taskComponent;

    [SerializeField] List<Trash> trashObjects;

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
        bool isAnyTrashActive = false;

        foreach (Trash trash in trashObjects) {
            if (trash.GetActive()) {
                isAnyTrashActive = true;
                break;
            }
        }

        if (isAnyTrashActive) taskComponent.StartTask();
        else taskComponent.FinishTaskWithReward();
    }

}
