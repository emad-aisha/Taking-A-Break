using System.Collections;
using UnityEngine;

[RequireComponent(typeof(Task))]
[RequireComponent(typeof(BoxCollider2D))]
public class PlantTask : MonoBehaviour {

    [SerializeField] GameObject visual;
    [SerializeField] float waterTimer = 5;
    bool needsWater = false;


    // TODO: refactor tasks things to be astract and stuff to not repeat these lines
    Task taskComponent;
    void Start() {
        taskComponent = GetComponent<Task>();
        taskComponent.OnStatusChanged += HandleStatusChange;
        StartCoroutine(WaitUntilNeedsWater());
    }

    void HandleStatusChange(bool value) {
        visual.SetActive(!value); // if task not done, show
    }

    void OnMouseDown() {
        if (!needsWater) return;

        SetNeedsWater(false);
        StartCoroutine(WaitUntilNeedsWater());
    }

    IEnumerator WaitUntilNeedsWater() {
        yield return new WaitForSeconds(waterTimer);
        SetNeedsWater(true);
    }

    void SetNeedsWater(bool value) {
        needsWater = value;
        if (value) taskComponent.StartTask();
        else taskComponent.FinishTaskWithReward();
    }

}
