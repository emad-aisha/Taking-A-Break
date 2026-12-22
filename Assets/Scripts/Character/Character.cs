using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Character : MonoBehaviour {
    [Tooltip("Don't forget to keep things in order\n\tTea\n\tDesk\n\tHeadphones")]
    [SerializeField] List<GameObject> serializedTasksToWant;
    Dictionary<TaskType, Task> tasksToWant;
    [SerializeField] float minWantTimer; // to add some variety
    [SerializeField] float maxWantTimer; // to add some variety
    [SerializeField] float patienceTimer = 10; // TODO: think about decreasing this over time?


    void Start() {
        // set tasks to want
        tasksToWant = new();
        for (int i = 0; i < serializedTasksToWant.Count; i++) {
            Task currentTask = serializedTasksToWant[i].GetComponent<Task>();
            tasksToWant.Add(currentTask.GetTaskType(), currentTask);
        }

        StartCoroutine(WantTask());
    }

    IEnumerator WantTask() {
        Debug.Log("thinking..");
        yield return new WaitForSeconds(Random.Range(minWantTimer, maxWantTimer));
        Task wantedTask = PickATask();
        Debug.Log("I want a " + wantedTask.gameObject);
        wantedTask.StartTask(); // TODO: this has to change with the task type too (if u fill the teacup early, dont get punished)


        yield return new WaitForSeconds(patienceTimer);
        Debug.Log("checking " + wantedTask.gameObject);

        // TODO: make these do different things to the wanted task based on task type
        if (wantedTask.GetStatus()) {
            Debug.Log("drinking");
            wantedTask.FinishTaskWithReward(); // lower stress

            yield return new WaitForSeconds(wantedTask.GetBusyTime());
        }
        else {
            Debug.Log("cant drinking :(");
            wantedTask.FailTask(); // add to stress
        }

        StartCoroutine(WantTask());
    }

    Task PickATask() {
        // TODO: siwtch back to this once all the types are implemented
        //int randomIndex = Random.Range(0, (int)TaskType.Count);
        int randomIndex = (int)TaskType.Tea;
        return tasksToWant[(TaskType)randomIndex].GetComponent<Task>();
    }

}
