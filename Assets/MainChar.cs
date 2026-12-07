using UnityEngine;
using UnityEngine.InputSystem;

public class MainChar : MonoBehaviour
{
    // Fields
    [Header("Refs")]
    [SerializeField] private Rigidbody2D rb;

    [Header("Debug")]
    [SerializeField] private Vector2 cursorPosition;

    // non-serialized
    InputSystem_Actions inputActions;

    // Monobehavior
    private void Awake()
    {
        inputActions = new InputSystem_Actions();
    }

    private void OnEnable()
    {
        inputActions.Player.Look.Enable();
        inputActions.Player.Look.performed += UpdateCursorPosition;
    }

    private void OnDisable()
    {
        inputActions.Player.Look.performed -= UpdateCursorPosition;
        inputActions.Player.Look.Disable();
    }

    private void FixedUpdate()
    {
        transform.up = cursorPosition - (Vector2)transform.position;
    }

    // my methods
    private void UpdateCursorPosition(InputAction.CallbackContext context)
    {
        cursorPosition = Camera.main.ScreenToWorldPoint(context.ReadValue<Vector2>());
    }
}
