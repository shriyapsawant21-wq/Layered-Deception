using UnityEngine;
using UnityEngine.InputSystem;

public class inspect : MonoBehaviour
{
    public Transform objectToInspect;
    public float rotationSpeed = 0.2f;

    private Vector2 previousMousePosition;

    void Update()
    {
        if (Mouse.current == null) return;

        // Mouse button just pressed
        if (Mouse.current.leftButton.wasPressedThisFrame)
        {
            previousMousePosition = Mouse.current.position.ReadValue();
        }

        // Mouse button held
        if (Mouse.current.leftButton.isPressed)
        {
            Vector2 currentMousePosition = Mouse.current.position.ReadValue();
            Vector2 delta = currentMousePosition - previousMousePosition;

            float rotationX = delta.y * rotationSpeed;
            float rotationY = -delta.x * rotationSpeed;

            objectToInspect.Rotate(Vector3.right, rotationX, Space.World);
            objectToInspect.Rotate(Vector3.up, rotationY, Space.World);

            previousMousePosition = currentMousePosition;
        }
    }
}
