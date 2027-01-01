using System.Collections;
using System.Collections.Generic;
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

    public delegate void FeelingHandler(CharacterFeeling feeling);
    public static event FeelingHandler OnFeelingChanged;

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

        StressManager.instance.OnLose += HandleLose;
        CameraController.OnMeetCharacter += HandleMeetCharacter;
    }

    void OnDisable() {
        OnFinishLose = null;
        OnFeelingChanged = null;
    }

    IEnumerator WantTask() {
        yield return StartCoroutine(GameManager.instance.WaitForPausedSeconds(Random.Range(minWantTimer, maxWantTimer)));
        Task wantedTask = PickATask();
        animator.SetBool(WantingHash, true);
        thoughtAnimator.SetBool(WantingHash, true);
        OnFeelingChanged?.Invoke(CharacterFeeling.Want);

        if (wantedTask.GetStatus()) yield return StartCoroutine(GameManager.instance.WaitForPausedSeconds(1.5f));
        else yield return StartCoroutine(WaitAndCheckTask(wantedTask));

        if (wantedTask.GetStatus()) {
            wantedTask.FinishTaskWithReward();
            wantedTask.StartTask();
            subjectAnimator.SetBool(HappyHash, true);
            OnFeelingChanged?.Invoke(CharacterFeeling.Happy);
        }
        else {
            wantedTask.FailTask();
            subjectAnimator.SetBool(HappyHash, false);
            OnFeelingChanged?.Invoke(CharacterFeeling.Fail);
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

    IEnumerator WaitAndCheckTask(Task wantedTask) {
        float waitedTime = 0;
        bool breakOutOfLoop = false;

        while (waitedTime <= patienceTimer && !breakOutOfLoop) {
            yield return null;
            if (!GameManager.instance.GetIsPaused()) waitedTime += Time.deltaTime;

            breakOutOfLoop = wantedTask.GetStatus();
        }

        if (breakOutOfLoop) {
            yield return StartCoroutine(GameManager.instance.WaitForPausedSeconds(0.5f));
        }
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
        subjectAnimator.SetTrigger(LoseSequenceHash);
        StartCoroutine(LoseSequence());
    }

    IEnumerator LoseSequence() {
        yield return new WaitForSecondsRealtime(0.5f);
        animator.SetTrigger(LoseSequenceHash);
        yield return new WaitForSecondsRealtime(2.5f);
        OnFinishLose?.Invoke();
    }

    void HandleLose() {
        OnFeelingChanged?.Invoke(CharacterFeeling.Fail);
    }

}
