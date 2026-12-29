using UnityEngine;

[RequireComponent(typeof(Task))]
[RequireComponent(typeof(BoxCollider2D))]
public class TeaTask : MonoBehaviour {

    [SerializeField] GameObject visual;
    Task taskComponent;

    void Start() {
        taskComponent = GetComponent<Task>();
        taskComponent.OnStatusChanged += HandleStatusChange;
    }

    void OnMouseDown() { taskComponent.FinishTaskWithoutReward(); }

    void OnMouseEnter() {
        Debug.Log("hoering tea");
    }

    void OnMouseExit() {
        Debug.Log("stopped hoering tea");
    }


    void HandleStatusChange(bool value) { visual.SetActive(value); }

}
