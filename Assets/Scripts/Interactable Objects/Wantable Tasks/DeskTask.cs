using UnityEngine;

[RequireComponent(typeof(Task))]
[RequireComponent(typeof(BoxCollider2D))]
public class DeskTask : MonoBehaviour {
    Task taskComponent;

    [SerializeField] GameObject visual;
    SpriteRenderer visualRenderer;

    [SerializeField] float wipeTime = 1;
    float internalWipeTimer;
    bool isDirty = false;


    void Start() {
        taskComponent = GetComponent<Task>();
        visualRenderer = visual.GetComponent<SpriteRenderer>();

        taskComponent.OnStatusChanged += HandleStatusChange;
    }

    void HandleStatusChange(bool done) {
        SetIsDirty(!done);
    }

    // cleaning
    void OnMouseDrag() {
        if (!isDirty) { return; }
        if (!taskComponent.enabled) return;

        internalWipeTimer += Time.deltaTime;
        visualRenderer.color = GettingCleanColor();

        if (internalWipeTimer >= wipeTime) {
            SetIsDirty(false);
            internalWipeTimer = 0;
        }

        UpdateStatus();
    }

    void UpdateStatus() {
        if (!taskComponent.enabled) return;
        visualRenderer.color = GettingCleanColor();

        if (!isDirty) taskComponent.FinishTaskWithReward();
        else taskComponent.StartTask();
    }


    Color GettingCleanColor() {
        float cleanPercentage = internalWipeTimer / wipeTime;

        // 1 -> 0.5 (based off timer)
        // 0 if full
        if (cleanPercentage <= 0.99) {
            Color finalColor = visualRenderer.color;
            finalColor.a = ((1 - cleanPercentage) * 0.8f) + 0.2f; //?
            return finalColor;
        }
        else {
            Color finalColor = visualRenderer.color;
            finalColor.a = 0;
            return finalColor;
        }
    }


    void SetIsDirty(bool value) {
        isDirty = value;
        visual.SetActive(value);
    }
}
