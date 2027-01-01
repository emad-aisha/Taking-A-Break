using UnityEngine;

[RequireComponent(typeof(Task))]
[RequireComponent(typeof(BoxCollider2D))]
public class Headphones : MonoBehaviour {

    [SerializeField] GameObject visual;
    [SerializeField] GameObject finishedVisual;
    Task taskComponent;

    void Start() {
        taskComponent = GetComponent<Task>();
        taskComponent.OnStatusChanged += HandleStatusChanged;
    }


    void OnMouseDown() { if (taskComponent.enabled) taskComponent.FinishTaskWithoutReward(); }
    void HandleStatusChanged(bool value) {
        visual.SetActive(!value);
        finishedVisual.SetActive(value);
    }

}
