using UnityEngine;
using UnityEngine.InputSystem;

public class CameraController2 : MonoBehaviour {
    InputAction moveAction;

    [SerializeField] float smoothTime = 1;
    [Header("Positions")]
    [SerializeField] float leftMostX;
    [SerializeField] float middleX;
    [SerializeField] float rightMostX;
    Vector3 originalPosition; // for x and z
    Vector3 newPosition;
    int position; // -1, 0, 1

    Vector3 velocity;

    void Start() {
        originalPosition = transform.position;
        position = 0;
        SetNewPosition();

        moveAction = InputActionManager.instance.GetAction("Move");
        moveAction.performed += HandleMovement;
    }

    void Update() {
        if (transform.position != newPosition) {
            transform.position = Vector3.SmoothDamp(transform.position, newPosition, ref velocity, smoothTime);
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

}
