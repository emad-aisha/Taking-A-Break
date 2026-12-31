using UnityEngine;
using UnityEngine.InputSystem;

public class CameraController : MonoBehaviour {
    InputAction moveAction;
    InputAction mouseAction;

    [SerializeField] float smoothTime = 1;
    [Header("Positions")]
    [SerializeField] float leftMostX;
    [SerializeField] float middleX;
    [SerializeField] float rightMostX;

    [Header("Mouse Bounds")]
    [SerializeField] float sideRange = 0.1f; // ?
    bool hasTouchedSide;

    Vector3 originalPosition; // for x and z
    Vector3 newPosition;
    int position; // -1, 0, 1

    Vector3 velocity;

    public delegate void MeetCharacterHandler();
    public static event MeetCharacterHandler OnMeetCharacter;

    void Start() {
        originalPosition = transform.position;
        position = 0;
        SetNewPosition();

        moveAction = InputActionManager.instance.GetAction("Move");
        moveAction.performed += HandleMovement;

        mouseAction = InputActionManager.instance.GetAction("Mouse Position");

        StressManager.instance.OnLose += HandleLose;
    }

    bool isLosing = false;
    void OnDisable() {
        OnMeetCharacter = null;
    }

    void Update() {
        HandleMouseMovement();
        if (transform.position != newPosition) {
            transform.position = Vector3.SmoothDamp(transform.position, newPosition, ref velocity, smoothTime);
        }

        if (isLosing && (newPosition.x - transform.position.x) < 0.01f) {
            OnMeetCharacter?.Invoke();
            isLosing = false;
        }
    }


    void HandleMovement(InputAction.CallbackContext context) {
        if (context.ReadValue<Vector2>().x > 0) { // positive means ->
            position = Mathf.Clamp(position + 1, -1, 1);
        }
        else {
            position = Mathf.Clamp(position - 1, -1, 1);
        }
        SetNewPosition();
    }

    void SetNewPosition() {
        switch (position) {
            case -1: newPosition = new(leftMostX, originalPosition.y, originalPosition.z); break;
            case 0: newPosition = new(middleX, originalPosition.y, originalPosition.z); break;
            case 1: newPosition = new(rightMostX, originalPosition.y, originalPosition.z); break;
        }
    }

    void HandleLose() {
        isLosing = true;
        smoothTime += 0.1f;
        position = -1;
        SetNewPosition();
    }


    void HandleMouseMovement() {
        float xPosition = GetMouseXAsFloat();

        if (hasTouchedSide) {
            // if out of bounds, then set to false
            if (xPosition > LeftRange() && xPosition < RightRange()) {
                hasTouchedSide = false;
            }
        }
        else {
            // check if in bounds, set to true
            if (xPosition <= LeftRange()) {
                // <-
                hasTouchedSide = true;

                position = Mathf.Clamp(position - 1, -1, 1);
                SetNewPosition();
            }
            else if (xPosition >= RightRange()) {
                // ->
                hasTouchedSide = true;

                position = Mathf.Clamp(position + 1, -1, 1);
                SetNewPosition();
            }
        }
    }

    float GetMouseXAsFloat() {
        float x = mouseAction.ReadValue<Vector2>().x;

        x /= Screen.width; // 0 -> 1
        x -= 0.5f; // -0.5 -> 0.5 

        return x;
    }

    float LeftRange() => -0.5f + sideRange;
    float RightRange() => 0.5f - sideRange;
}
