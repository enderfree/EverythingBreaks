using UnityEngine;
using UnityEngine.InputSystem;

public class MainChar : MonoBehaviour
{
    // Fields
    [Header("Refs")]
    [SerializeField] private Rigidbody2D rb;
    [SerializeField] private Animator maskAnimator;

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

        inputActions.Player.Attack.Enable();
        inputActions.Player.Attack.performed += StartCharging;
        inputActions.Player.Attack.canceled += ReleaseCharge;
    }

    private void OnDisable()
    {
        inputActions.Player.Look.performed -= UpdateCursorPosition;
        inputActions.Player.Look.Disable();

        inputActions.Player.Attack.performed -= StartCharging;
        inputActions.Player.Attack.canceled -= ReleaseCharge;
        inputActions.Player.Attack.Disable();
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

    private void StartCharging(InputAction.CallbackContext context)
    {
        maskAnimator.SetBool("Sliding", true);
    }

    private void ReleaseCharge(InputAction.CallbackContext context)
    {
        maskAnimator.SetBool("Sliding", false);
    }
}
