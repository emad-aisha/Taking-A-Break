using UnityEngine;

[RequireComponent(typeof(Task))]
[RequireComponent(typeof(BoxCollider2D))]
public class DeskTask : MonoBehaviour {
    Task taskComponent;

    [SerializeField] GameObject visual;
    SpriteRenderer visualRenderer;

    [SerializeField] float wipeTime = 1;
    float internalWipeTimer;

    [Tooltip("The time it take for dirt to accumulate")]
    [SerializeField] float dirtTime;
    [SerializeField] float cleanMultiplier = 3;
    float internalDirtTimer;

    bool isDirty = false;

    void Start() {
        taskComponent = GetComponent<Task>();
        visualRenderer = visual.GetComponent<SpriteRenderer>();
    }


    void Update() {
        if (isDirty) return;

        internalDirtTimer += Time.deltaTime;
        if (!visual.activeSelf) visual.SetActive(true);

        visualRenderer.color = GettingDirtyColor();

        // update dirt if timer reached
        if (internalDirtTimer < dirtTime) return;
        SetIsDirty(true);
    }


    // cleaning
    void OnMouseDrag() {
        if (!isDirty) {
            internalDirtTimer -= Time.deltaTime * cleanMultiplier;
            return;
        }

        internalWipeTimer += Time.deltaTime;
        visualRenderer.color = GettingCleanColor();

        if (internalWipeTimer >= wipeTime) {
            SetIsDirty(false);
            internalWipeTimer = 0;
            internalDirtTimer = 0;
        }

        UpdateStatus();
    }

    void UpdateStatus() {
        if (!isDirty) taskComponent.FinishTaskWithoutReward();
        else taskComponent.StartTask();
    }


    // getting properly alpha values
    Color GettingDirtyColor() {
        float dirtPercentage = internalDirtTimer / dirtTime;

        // 0 -> 0.5 (based off timer)
        // 1 if full
        if (dirtPercentage <= 0.99) {
            Color finalColor = visualRenderer.color;
            finalColor.a = dirtPercentage * 0.3f; // turned down from 0.5 -> 0.3 cuz it looked TOO dirty
            return finalColor;
        }
        else {
            Color finalColor = visualRenderer.color;
            finalColor.a = 1;
            return finalColor;
        }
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
