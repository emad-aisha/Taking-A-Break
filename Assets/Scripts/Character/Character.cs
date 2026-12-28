using System.Collections;
using System.Collections.Generic;
using System.Runtime.Serialization.Formatters;
using UnityEngine;

public class Character : MonoBehaviour {
    private static readonly int LoseSequenceHash = Animator.StringToHash("Lose Sequence");
    private static readonly int CompleteTaskHash = Animator.StringToHash("Complete Task");
    private static readonly int HappyHash = Animator.StringToHash("Happy");
    private static readonly int WantedSubjectHash = Animator.StringToHash("Wanted Subject");
    private static readonly int WantingHash = Animator.StringToHash("Wanting");
    [SerializeField] Animator animator;

    [SerializeField] Animator thoughtAnimator;
    [SerializeField] Animator subjectAnimator;

    [Tooltip("Don't forget to keep things in order\n\tTea\n\tDesk\n\tHeadphones")]
    [SerializeField] List<GameObject> serializedTasksToWant;
    Dictionary<TaskType, Task> tasksToWant;
    [SerializeField] float minWantTimer;
    [SerializeField] float maxWantTimer;
    [SerializeField] float patienceTimer = 10; // TODO: think about decreasing this over time?

    public delegate void FinishLoseHandler();
    public static event FinishLoseHandler OnFinishLose;

    float clipTime = 0;

    void Start() {
        // set tasks to want
        tasksToWant = new();
        for (int i = 0; i < serializedTasksToWant.Count; i++) {
            Task currentTask = serializedTasksToWant[i].GetComponent<Task>();
            tasksToWant.Add(currentTask.GetTaskType(), currentTask);
        }


        clipTime = subjectAnimator.runtimeAnimatorController.animationClips[1].length - 0.05f;
        StartCoroutine(WantTask());

        CameraController.OnMeetCharacter += HandleMeetCharacter;
    }

    void OnDisable() {
        OnFinishLose = null;
    }

    IEnumerator WantTask() {
        yield return StartCoroutine(GameManager.instance.WaitForPausedSeconds(Random.Range(minWantTimer, maxWantTimer)));
        Task wantedTask = PickATask();
        animator.SetBool(WantingHash, true);
        thoughtAnimator.SetBool(WantingHash, true);

        yield return StartCoroutine(GameManager.instance.WaitForPausedSeconds(patienceTimer));

        if (wantedTask.GetStatus()) {
            wantedTask.FinishTaskWithReward();
            wantedTask.StartTask();
            subjectAnimator.SetBool(HappyHash, true);
        }
        else {
            wantedTask.FailTask();
            subjectAnimator.SetBool(HappyHash, false);
        }

        subjectAnimator.SetTrigger(CompleteTaskHash);
        StartCoroutine(WaitToHideThoughtBubble());

        animator.SetBool(WantingHash, false);
        subjectAnimator.SetInteger(WantedSubjectHash, -1);


        if (wantedTask.GetStatus()) { yield return StartCoroutine(GameManager.instance.WaitForPausedSeconds(wantedTask.GetBusyTime())); }
        StartCoroutine(WantTask());
    }

    Task PickATask() {
        int randomIndex = Random.Range(0, (int)TaskType.Count);
        subjectAnimator.SetInteger(WantedSubjectHash, randomIndex);
        return tasksToWant[(TaskType)randomIndex].GetComponent<Task>();
    }

    IEnumerator WaitToHideThoughtBubble() {
        yield return StartCoroutine(GameManager.instance.WaitForPausedSeconds(clipTime));
        thoughtAnimator.SetBool(WantingHash, false);
    }

    void HandleMeetCharacter() {
        StopAllCoroutines();
        animator.SetBool(WantingHash, false);
        thoughtAnimator.SetBool(WantingHash, false);
        subjectAnimator.SetInteger(WantedSubjectHash, -1);
        StartCoroutine(LoseSequence());
    }

    [SerializeField] float waitToLoseToTime = 1;
    IEnumerator LoseSequence() {
        yield return new WaitForSecondsRealtime(0.5f);
        Debug.Log("lose");
        animator.SetTrigger(LoseSequenceHash);
        yield return new WaitForSecondsRealtime(waitToLoseToTime);
        OnFinishLose?.Invoke();
    }

}
