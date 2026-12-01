using UnityEngine;
using UnityEngine.InputSystem;
using static MasterInput;

public class Player : MonoBehaviour, IPlayerActions
{
    public MasterInput inputActions;
    public Config cfg;

    public float range = 1f;

    [SerializeField] Vector2 move;
    [SerializeField] public Vector2 aim;
    [SerializeField] bool gamepadAim;

    [SerializeField] GameObject crosshair, weapon, self;

    Rigidbody2D rb;
    bool facing = false; // false = right, true = left
    Crosshair crosshairAim;

    private void Awake()
    {
        inputActions = new MasterInput();

        inputActions.Player.Movement.performed += OnMovement;
        inputActions.Player.Movement.canceled += OnMovement;

        inputActions.Player.Aim.performed += OnAim;
        inputActions.Player.Aim.canceled += OnAim;

        inputActions.Player.Attack.performed += OnAttack;
    }

    private void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        cfg = GetComponent<Config>();
        crosshairAim = crosshair ? crosshair.GetComponent<Crosshair>() : null;

        if (GameManager.Instance) GameManager.Instance.RegisterPlayerControl(this);
    }

    private void OnEnable()
    {
        inputActions.Enable();
    }

    private void OnDisable()
    {
        inputActions.Disable();
    }

    private void Update()
    {
        if (!crosshairAim) return;
        crosshairAim.UpdateAim(aim, gamepadAim);
        CheckAndFlip();
    }

    private void FixedUpdate()
    {
        Move(move);
    }

    private void Move(Vector2 move)
    {
        rb.MovePosition(rb.position + move * Time.fixedDeltaTime);
    }

    // Compares world X so mouse and stick aim flip the sprite the same way.
    private void CheckAndFlip()
    {
        bool nextFacing = crosshair.transform.position.x < transform.position.x;
        if (nextFacing == facing) return;

        facing = nextFacing;
        self.GetComponent<Actor>().Flip(nextFacing);

        var wp = weapon.GetComponent<Actor>();
        if (wp)
        {
            wp.Flip(nextFacing);
            wp.ReverseRenderOrder();
        }
    }

    #region IPlayerActions
    public void OnMovement(InputAction.CallbackContext ctx)
    {
        move = ctx.ReadValue<Vector2>();
    }

    // Store plain values, not the CallbackContext, so Update can read them every frame.
    public void OnAim(InputAction.CallbackContext ctx)
    {
        aim = ctx.ReadValue<Vector2>();
        gamepadAim = ctx.control.shortDisplayName == "RS";
    }

    public void OnAttack(InputAction.CallbackContext context)
    {
        weapon.GetComponent<Weapon>().Attack();
    }
    #endregion
}
