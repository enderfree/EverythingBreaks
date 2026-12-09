using UnityEngine;
using UnityEngine.InputSystem;

public class MainChar : MonoBehaviour
{
    // Fields
    [Header("Refs")]
    [SerializeField] private Rigidbody2D rb;

    // Pachinko
    [SerializeField] private GameObject arrow;
    [SerializeField] private Animator maskAnimator;

    // regular 2d
    [SerializeField] private GameObject i;

    [Header("Stats")]
    public int damage;

    [Header("Debug")]
    [SerializeField] private Vector2 cursorPosition;
    [SerializeField] private bool pachinkoMode;

    // non-serialized
    InputSystem_Actions inputActions;

    private bool attackHeld = false;
    private float timeAttackHeld;

    // Monobehavior
    private void Awake()
    {
        inputActions = new InputSystem_Actions();

        if (pachinkoMode)
        {
            i.SetActive(false);
        }
        else
        {
            arrow.SetActive(false);
        }
    }

    private void OnEnable()
    {
        inputActions.Player.Look.Enable();
        inputActions.Player.Attack.Enable();

        if (pachinkoMode)
        {
            inputActions.Player.Look.performed += UpdateCursorPosition;
            inputActions.Player.Attack.performed += StartCharging;
            inputActions.Player.Attack.canceled += ReleaseCharge;
        }
    }

    private void OnDisable()
    {
        if (pachinkoMode)
        {
            inputActions.Player.Look.performed -= UpdateCursorPosition;
            inputActions.Player.Attack.performed -= StartCharging;
            inputActions.Player.Attack.canceled -= ReleaseCharge;
        }

        inputActions.Player.Look.Disable();
        inputActions.Player.Attack.Disable();
    }

    private void Update()
    {
        if (attackHeld)
        {
            timeAttackHeld += Time.deltaTime;
        }
    }

    private void FixedUpdate()
    {
        if (pachinkoMode)
        {
            transform.up = cursorPosition - (Vector2)transform.position;
        }
    }

    private void LateUpdate()
    {
        i.transform.rotation = Quaternion.identity;
    }

    // my methods
    private void UpdateCursorPosition(InputAction.CallbackContext context)
    {
        cursorPosition = Camera.main.ScreenToWorldPoint(context.ReadValue<Vector2>());
    }

    private void StartCharging(InputAction.CallbackContext context)
    {
        timeAttackHeld = 0f;

        attackHeld = true;
        maskAnimator.SetBool("Sliding", true);
    }

    private void ReleaseCharge(InputAction.CallbackContext context)
    {
        attackHeld = false;
        maskAnimator.SetBool("Sliding", false);

        float chargePower = timeAttackHeld;
        // caps so holding past the arrow being filled is useless
        if (chargePower > 1f)
        {
            chargePower = 1f;
        }

        rb.AddForce(transform.up * chargePower * 60f, ForceMode2D.Impulse);
    }
}
