using System.Collections;
using UnityEngine;

[RequireComponent(typeof(BoxCollider2D))]
public class Trash : MonoBehaviour {

    [SerializeField] LayerMask wantedLayer;
    [SerializeField] GameObject visualObject;

    [SerializeField] float trashSpawnTimer = 5;
    [SerializeField] float trashSpawnVarience = 2;
    bool isActive = false;
    Vector3 originalPosition;

    public delegate void ActivityChangedHandler(bool newValue);
    public event ActivityChangedHandler OnActivityChanged;

    void Start() {
        StartCoroutine(SetActiveTimer());
        SetActive(isActive);
        originalPosition = transform.position;
    }

    void OnDisable() {
        OnActivityChanged = null;
        transform.position = originalPosition;
    }

    public bool GetActive() => isActive;



    void OnMouseDrag() {
        if (!isActive) return;
        if (!enabled) return;
        Vector2 screenPosition = Camera.main.ScreenToWorldPoint(InputActionManager.instance.GetAction("Mouse Position").ReadValue<Vector2>());
        transform.position = screenPosition;
    }

    void OnMouseUp() {
        Collider2D overlappingCircle = Physics2D.OverlapCircle(transform.position, 0.2f, wantedLayer);
        if (overlappingCircle != null) {
            overlappingCircle.gameObject.TryGetComponent(out TrashCan trashCan);
            if (trashCan != null) { SetActive(false); }
        }
        transform.position = originalPosition;
    }


    void SetActive(bool value) {
        visualObject.SetActive(value);
        isActive = value;
        OnActivityChanged?.Invoke(value);

        if (!value) {
            // if inactive, start the timer again
            StartCoroutine(SetActiveTimer());
        }
    }

    IEnumerator SetActiveTimer() {
        yield return StartCoroutine(GameManager.instance.WaitForPausedSeconds(trashSpawnTimer + Random.Range(-trashSpawnVarience, trashSpawnVarience)));
        SetActive(true);
    }

}
