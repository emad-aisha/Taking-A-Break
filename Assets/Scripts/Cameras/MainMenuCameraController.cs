using UnityEngine;
using UnityEngine.InputSystem;

public class MainMenuCameraController : MonoBehaviour {

    [SerializeField] float smoothTime = 1;
    [SerializeField] float maxDistance = 0.6f;
    InputAction mouseAction;
    Vector3 originalPosition;
    Vector3 velocity;


    void Start() {
        mouseAction = InputActionManager.instance.GetAction("Mouse Position");
        originalPosition = transform.position;
    }

    void Update() {
        transform.position = Vector3.SmoothDamp(transform.position, originalPosition + CalculateMousePosition() * maxDistance, ref velocity, smoothTime);
    }

    Vector3 CalculateMousePosition() {
        Vector2 mousePosition = mouseAction.ReadValue<Vector2>();

        // 0 -> 1
        mousePosition.x /= Screen.width;
        mousePosition.y /= Screen.height;
        // -0.5 -> 0.5
        mousePosition.x -= 0.5f;
        mousePosition.y -= 0.5f;

        return mousePosition;
    }
}
