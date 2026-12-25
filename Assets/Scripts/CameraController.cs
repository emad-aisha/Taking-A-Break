using UnityEngine;
using UnityEngine.InputSystem;

public class CameraController : MonoBehaviour {
    // TODO: make the speed increase if continueing to move the same direction
    [SerializeField] float movementCap;
    [SerializeField] float sideRangePercent;
    [SerializeField] float speed = 5;

    InputAction mouseAction;
    float mouseXPosition;

    void Start() {
        mouseAction = InputActionManager.instance.GetAction("Mouse Position");
    }

    void Update() {
        CalculateMousePosition();

        if (mouseXPosition < -CalculateSideRange() && transform.position.x > -Destination().x) {
            Debug.Log("move <-");
            transform.position -= Destination() * (Time.deltaTime * speed);
            transform.position = Clamp();
        }
        else if (mouseXPosition > CalculateSideRange() && transform.position.x < Destination().x) {
            Debug.Log("move ->");
            transform.position += Destination() * (Time.deltaTime * speed);
            transform.position = Clamp();
        }

    }

    void CalculateMousePosition() {
        mouseXPosition = mouseAction.ReadValue<Vector2>().x;

        // 0 -> 1
        mouseXPosition /= Screen.width;
        // -0.5 -> 0.5
        mouseXPosition -= 0.5f;
    }

    Vector3 Destination() => new(movementCap, 0, -10);

    float CalculateSideRange() => 0.5f - sideRangePercent;
    Vector3 Clamp() => new(Mathf.Clamp(transform.position.x, -movementCap, movementCap), 0, -10);

}
