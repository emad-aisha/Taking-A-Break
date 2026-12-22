using System.Collections;
using UnityEngine;

[RequireComponent(typeof(Task))]
public class TeaTask : MonoBehaviour {
    Task taskComponent;

    void Start() {
        StartCoroutine(StartTaskRoutine());
        taskComponent = GetComponent<Task>();
    }


    IEnumerator StartTaskRoutine() {
        // todo: this is temporary until we have a character
        yield return new WaitForSecondsRealtime(Random.Range(2, 5));

        if (!taskComponent.GetStatus()) taskComponent.FailTask();
        else taskComponent.StartTask();

        StartCoroutine(StartTaskRoutine());
    }

    void OnMouseDown() {
        taskComponent.FinishTask();
    }

}
