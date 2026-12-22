using System.Collections;
using UnityEngine;

[RequireComponent(typeof(Task))]
[RequireComponent(typeof(BoxCollider2D))]
public class DeskTask : MonoBehaviour {
    Task taskComponent;

    [SerializeField] float wipeTimePerDirt = 1;
    float internalTimer;
    [Tooltip("The time it take for dirt to accumulate")]
    [SerializeField] float dirtTime;
    [SerializeField, Range(0, 10)] float dirtTimeVarience = 2;
    int dirt = 0;

    void Start() {
        taskComponent = GetComponent<Task>();
        StartCoroutine(AccumulateDirt());
    }

    void OnMouseDrag() {
        if (dirt == 0) return;

        internalTimer += Time.deltaTime;

        if (internalTimer >= wipeTimePerDirt) {
            dirt--;
            internalTimer = 0;
        }

        UpdateDirt();
    }

    void UpdateDirt() {
        if (dirt == 0) {
            Debug.Log("cleaned desk");
            taskComponent.FinishTaskWithoutReward();
        }
        else taskComponent.StartTask();
    }

    IEnumerator AccumulateDirt() {
        yield return new WaitForSeconds(dirtTime + Random.Range(-dirtTimeVarience, dirtTimeVarience));
        Debug.Log("added dirt to desk");
        dirt++;
        StartCoroutine(AccumulateDirt());
    }
}
