using GrooveCrusaders.Architecture;
using GrooveCrusaders.Combat;
using GrooveCrusaders.Rhythm;
using GrooveCrusaders.Targeting;
using UnityEngine;
using UnityEngine.InputSystem;
using static MasterInput;

namespace GrooveCrusaders.Characters
{
    public class Player : MonoBehaviour, IPlayerActions
    {
        MasterInput inputActions;
        public Config cfg;

        public float range = 1f;
        [SerializeField] float moveSpeed = 1f; // world units per second

        [SerializeField] Vector2 move;
        public Vector2 aim;
        [SerializeField] bool gamepadAim;

        [SerializeField] GameObject crosshair, weapon, self;
        [SerializeField] Ability movementAbility; // swappable slot; the guitarist uses Dash

        Rigidbody2D rb;
        bool facing = false; // false = right, true = left
        Crosshair crosshairAim;
        Actor selfActor, weaponActor;
        Weapon weaponComp;
        HitWindow hitWindow;

        private void Awake()
        {
            inputActions = new MasterInput();

            inputActions.Player.Movement.performed += OnMovement;
            inputActions.Player.Movement.canceled += OnMovement;

            inputActions.Player.Aim.performed += OnAim;
            inputActions.Player.Aim.canceled += OnAim;

            inputActions.Player.Attack.performed += OnAttack;

            inputActions.Player.MovementAbility.performed += OnMovementAbility;
        }

        private void Start()
        {
            rb = GetComponent<Rigidbody2D>();
            cfg = GetComponent<Config>();
            crosshairAim = crosshair ? crosshair.GetComponent<Crosshair>() : null;
            selfActor = self.GetComponent<Actor>();
            weaponActor = weapon.GetComponent<Actor>();
            weaponComp = weapon.GetComponent<Weapon>();
            if (weaponActor) weaponActor.SetBehind(facing);
            hitWindow = FindFirstObjectByType<HitWindow>();

            if (GameManager.Instance) GameManager.Instance.RegisterPlayerControl(this);
        }

        // The GameManager outlives the scene, so a restart must not leave this player in its list.
        private void OnDestroy()
        {
            if (GameManager.Instance) GameManager.Instance.DeregisterPlayerControl(this);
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
            if (movementAbility && movementAbility.FixedTick(rb)) return;
            Move(move);
        }

        private void Move(Vector2 move)
        {
            rb.MovePosition(rb.position + Vector2.ClampMagnitude(move, 1f) * (moveSpeed * Time.fixedDeltaTime));
        }

        // Compares world X so mouse and stick aim flip the sprite the same way.
        private void CheckAndFlip()
        {
            bool nextFacing = crosshair.transform.position.x < transform.position.x;
            if (nextFacing == facing) return;

            facing = nextFacing;
            selfActor.Flip(nextFacing);

            if (weaponActor)
            {
                weaponActor.Flip(nextFacing);
                weaponActor.SetBehind(nextFacing);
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
            double beatDspTime = 0;
            HitTiming timing = hitWindow ? hitWindow.Classify(out beatDspTime) : HitTiming.OffBeat;
            Debug.Log($"Attack {timing}", this);
            weaponComp.Attack(timing, beatDspTime);
        }

        public void OnMovementAbility(InputAction.CallbackContext context)
        {
            if (!context.performed || !movementAbility) return;

            // Dash where the player is steering; standing still, toward the crosshair.
            Vector2 direction = move.sqrMagnitude > 0.01f ? move : (Vector2)(crosshair.transform.position - transform.position);
            if (direction.sqrMagnitude > 0.0001f) movementAbility.TryUse(direction);
        }
        #endregion
    }
}
