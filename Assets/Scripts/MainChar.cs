using System;
using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;
using Unity.Cinemachine;

public class MainChar : MonoBehaviour
{
    // Fields
    [Header("Refs")]
    [SerializeField] private Rigidbody2D rb;
    [SerializeField] private BreakoutManager breakoutManager;
    [SerializeField] private CinemachineCamera cinemachine;
    [SerializeField] private Transform breakoutTrackingTarget;
    public AudioSource speaker;
    public AudioClip hitAudio;
    public AudioClip breakAudio;

    // Pachinko
    [SerializeField] private GameObject arrow;
    [SerializeField] private Animator maskAnimator;

    // regular 2d
    [SerializeField] private GameObject i;
    [SerializeField] private Animator rightArmAnimator;
    [SerializeField] private Animator leftArmAnimator;

    [Header("Stats")]
    public int damage;

    [Header("Debug View")]
    [SerializeField] private Vector2 cursorPosition;
    [SerializeField] private Vector2 linearVelocity;

    [Header("Debug Options")]
    [SerializeField] private bool debugMode;
    [SerializeField] private Gamemodes gamemodeDebug;

    public static Vector3 spawnPosition;

    // non-serialized
    public static Gamemodes gamemode;

    InputSystem_Actions inputActions;

    private bool attackHeld = false;
    private float timeAttackHeld;

    private bool grounded = true;
    private float linearVelocityTimer = 0f;

    // Monobehavior
    private void Awake()
    {
        inputActions = new InputSystem_Actions();
        GameoverManager.score = 0;

        if (gamemode == Gamemodes.breakout)
        {
            cinemachine.Target.TrackingTarget = breakoutTrackingTarget;
            cinemachine.Target.LookAtTarget = breakoutTrackingTarget;
        }

        transform.position = spawnPosition;

        if (debugMode)
        {
            gamemode = gamemodeDebug;
        }

        if (gamemode != Gamemodes.tankControl)
        {
            i.SetActive(false);
        }
        else
        {
            arrow.SetActive(false);
        }
    }

    private void Start()
    {
        if (gamemode == Gamemodes.breakout)
        {
            breakoutManager.AddNewRow();
        }

        StartCoroutine(StartGameTimer());
    }

    private void OnEnable()
    {
        inputActions.Player.Look.Enable();
        inputActions.Player.Attack.Enable();

        if (gamemode != Gamemodes.tankControl)
        {
            inputActions.Player.Look.performed += UpdateCursorPosition;
            inputActions.Player.Attack.performed += StartCharging;
            inputActions.Player.Attack.canceled += ReleaseCharge;
        }
        else
        {
            inputActions.Player.Move.Enable();
            inputActions.Player.Move.performed += Move2D;

            inputActions.Player.Attack.Enable();
            inputActions.Player.Attack.performed += Attack;

            inputActions.Player.Attack2.Enable();
            inputActions.Player.Attack2.performed += Attack2;
        }
    }

    private void OnDisable()
    {
        if (gamemode != Gamemodes.tankControl)
        {
            inputActions.Player.Look.performed -= UpdateCursorPosition;
            inputActions.Player.Attack.performed -= StartCharging;
            inputActions.Player.Attack.canceled -= ReleaseCharge;
        }
        else
        {
            inputActions.Player.Attack2.performed -= Attack2;
            inputActions.Player.Attack2.Disable();

            inputActions.Player.Attack.performed -= Attack;
            inputActions.Player.Attack.Disable();

            inputActions.Player.Move.performed -= Move2D;
            inputActions.Player.Move.Disable();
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
        if (gamemode != Gamemodes.tankControl)
        {
            transform.up = cursorPosition - (Vector2)transform.position;
        }

        linearVelocity = rb.linearVelocity;
        if (linearVelocity.x < 1f && linearVelocity.y < 1f)
        {
            linearVelocityTimer += Time.fixedDeltaTime;

            if (linearVelocityTimer > 5f)
            {
                Grounded = true;
            }
        }
        else
        {
            linearVelocityTimer = 0f;
        }
    }

    private void LateUpdate()
    {
        i.transform.rotation = Quaternion.identity;
    }

    // pachinko
    private void UpdateCursorPosition(InputAction.CallbackContext context)
    {
        cursorPosition = Camera.main.ScreenToWorldPoint(context.ReadValue<Vector2>());
    }

    private void StartCharging(InputAction.CallbackContext context)
    {
        if (gamemode == Gamemodes.breakout && !Grounded)
        {
            return;
        }

        timeAttackHeld = 0f;

        attackHeld = true;
        maskAnimator.SetBool("Sliding", true);
    }

    private void ReleaseCharge(InputAction.CallbackContext context)
    {
        if (gamemode == Gamemodes.breakout && !Grounded && !attackHeld)
        {
            return;
        }

        leftArmAnimator.SetTrigger("ArmLSpin");
        rightArmAnimator.SetTrigger("ArmRSpin");

        attackHeld = false;
        maskAnimator.SetBool("Sliding", false);
        Grounded = false;

        float chargePower = timeAttackHeld;
        // caps so holding past the arrow being filled is useless
        if (chargePower > 1f)
        {
            chargePower = 1f;
        }

        rb.AddForce(transform.up * chargePower * 60f, ForceMode2D.Impulse);
    } 

    // normal 2d
    private void Move2D(InputAction.CallbackContext context)
    {
        Vector2 move = context.ReadValue<Vector2>();

        //rb.AddTorque(move.x / 10, ForceMode2D.Impulse);
        rb.AddForce(transform.up * move.y, ForceMode2D.Impulse);
    }

    private void Attack(InputAction.CallbackContext context)
    {
        leftArmAnimator.SetTrigger("ArmLSpin");
        rb.AddTorque(0.2f, ForceMode2D.Impulse);
    }

    private void Attack2(InputAction.CallbackContext context)
    {
        rightArmAnimator.SetTrigger("ArmRSpin");
        rb.AddTorque(-0.2f, ForceMode2D.Impulse);
    }

    // misc
    private IEnumerator StartGameTimer()
    {
        yield return new WaitForSeconds(150f);

        UnityEngine.SceneManagement.SceneManager.LoadScene("Gameover");
    }

    // Getters and Setters
    public bool Grounded
    {
        get
        {
            return grounded;
        }
        set
        {
            if (!grounded && value)
            {
                if (gamemode == Gamemodes.breakout)
                {
                    rb.linearVelocity = Vector2.zero;
                    breakoutManager.AddNewRow();
                }
            }

            grounded = value;
        }
    }
}
