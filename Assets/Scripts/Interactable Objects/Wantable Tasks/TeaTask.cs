using UnityEngine;

[RequireComponent(typeof(Task))]
[RequireComponent(typeof(BoxCollider2D))]
public class TeaTask : MonoBehaviour {

    [SerializeField] GameObject visual;

    [SerializeField] GameObject whiteOutline;
    [SerializeField] GameObject blackOutline;
    Task taskComponent;

    void Start() {
        taskComponent = GetComponent<Task>();
        taskComponent.OnStatusChanged += HandleStatusChange;
        taskComponent.OnStatusChanged += UpdateOutline;
    }

    void OnMouseDown() { if (taskComponent.enabled) taskComponent.FinishTaskWithoutReward(); }

    void HandleStatusChange(bool value) { visual.SetActive(value); }

    void UpdateOutline(bool done) {
        if (done) {
            blackOutline.SetActive(true);
        }
        else {
            blackOutline.SetActive(false);
        }
    }

}
