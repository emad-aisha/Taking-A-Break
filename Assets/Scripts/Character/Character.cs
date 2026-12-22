using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Character : MonoBehaviour {
    [SerializeField] List<Task> tasksToWant;
    [SerializeField] float minWantTimer; // to add some variety
    [SerializeField] float maxWantTimer; // to add some variety
    [SerializeField] float patienceTimer = 10; // todo: think about decreasing this over time?


    void Start() {
        StartCoroutine(WantTask());
    }

    IEnumerator WantTask() {
        yield return new WaitForSeconds(Random.Range(minWantTimer, maxWantTimer));
        Task wantedTask = PickATask();
        Debug.Log("I want a " + wantedTask.gameObject);
        wantedTask.StartTask();

        // todo: make doing the task skip this
        yield return new WaitForSeconds(patienceTimer);
        Debug.Log("checking " + wantedTask.gameObject);

        if (wantedTask.GetStatus()) {
            Debug.Log("drinking");
            wantedTask.FinishTask(); // lower stress
        }
        else {
            Debug.Log("cant drinking :(");
            wantedTask.FailTask(); // add to stress
        }

        StartCoroutine(WantTask());
    }

    Task PickATask() {
        foreach (Task task in tasksToWant) { if (Random.Range(0, 2) == 1) return task; }
        return tasksToWant[0];
    }

}
