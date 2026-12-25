using UnityEngine;

[RequireComponent(typeof(Task))]
[RequireComponent(typeof(BoxCollider2D))]
public class Headphones : MonoBehaviour {

    [SerializeField] GameObject visual;
    Task taskComponent;

    void Start() {
        taskComponent = GetComponent<Task>();
        taskComponent.OnStatusChanged += HandleStatusChanged;
    }


    void OnMouseDown() { taskComponent.FinishTaskWithoutReward(); }
    void HandleStatusChanged(bool value) {
        visual.SetActive(!value); //?
        // TODO: maybe rework this visual to have the headphones near the bed?
    }

}
