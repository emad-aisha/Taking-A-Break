using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Character : MonoBehaviour {
    private static readonly int WantedSubjectHash = Animator.StringToHash("Wanted Subject");
    private static readonly int WantingHash = Animator.StringToHash("Wanting");
    [SerializeField] Animator animator;

    [SerializeField] Animator thoughtAnimator;
    [SerializeField] Animator subjectAnimator;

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
        yield return new WaitForSeconds(Random.Range(minWantTimer, maxWantTimer));
        Task wantedTask = PickATask();
        animator.SetBool(WantingHash, true);
        thoughtAnimator.SetBool(WantingHash, true);


        yield return new WaitForSeconds(patienceTimer);

        if (wantedTask.GetStatus()) {
            Debug.Log("did task :)");
            wantedTask.FinishTaskWithReward();
            wantedTask.StartTask();
        }
        else {
            Debug.Log("cant do task :(");
            wantedTask.FailTask();
        }

        animator.SetBool(WantingHash, false);
        thoughtAnimator.SetBool(WantingHash, false);
        subjectAnimator.SetInteger(WantedSubjectHash, -1);

        if (wantedTask.GetStatus()) { yield return new WaitForSeconds(wantedTask.GetBusyTime()); }
        StartCoroutine(WantTask());
    }

    Task PickATask() {
        int randomIndex = Random.Range(0, (int)TaskType.Count);
        subjectAnimator.SetInteger(WantedSubjectHash, randomIndex);
        return tasksToWant[(TaskType)randomIndex].GetComponent<Task>();
    }

}
