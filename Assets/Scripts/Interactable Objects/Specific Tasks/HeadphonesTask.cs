using System.Collections;
using UnityEngine;

[RequireComponent(typeof(Task))]
[RequireComponent(typeof(BoxCollider2D))]
public class Headphones : MonoBehaviour {
    Task taskComponent;

    void Start() {
        taskComponent = GetComponent<Task>();
    }


    void OnMouseDown() {
        taskComponent.FinishTaskWithoutReward();
    }

}
