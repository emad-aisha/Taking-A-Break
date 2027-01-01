using System.Collections;
using UnityEngine;

[RequireComponent(typeof(Task))]
[RequireComponent(typeof(BoxCollider2D))]
public class ClickableTask : MonoBehaviour {

    GameObject visual;
    [SerializeField] string incompleteTaskVisualName = "Visual";
    [SerializeField] float waitTimer = 5;
    bool needsInteraction = false;


    // TODO: refactor tasks things to be astract and stuff to not repeat these lines
    Task taskComponent;
    void Start() {
        visual = transform.Find(incompleteTaskVisualName).gameObject;
        taskComponent = GetComponent<Task>();
        taskComponent.OnStatusChanged += HandleStatusChange;
        StartCoroutine(Wait());
    }

    void HandleStatusChange(bool value) {
        visual.SetActive(!value); // if task not done, show
    }

    void OnMouseDown() {
        if (!needsInteraction) return;

        SetNeedsInteraction(false);
        StartCoroutine(Wait());
    }

    IEnumerator Wait() {
        yield return StartCoroutine(GameManager.instance.WaitForPausedSeconds(waitTimer));
        SetNeedsInteraction(true);
    }

    void SetNeedsInteraction(bool value) {
        if (!taskComponent.enabled) return;
        needsInteraction = value;
        if (value) taskComponent.StartTask();
        else taskComponent.FinishTaskWithReward();
    }

}
