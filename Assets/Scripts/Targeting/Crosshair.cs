using GrooveCrusaders.Characters;
using UnityEngine;

namespace GrooveCrusaders.Targeting
{
    public class Crosshair : MonoBehaviour
    {
        [SerializeField] Player owner;
        [SerializeField] float softLockRadius = 0.75f; // world units, XY plane
        [SerializeField] LayerMask groundMask = ~0;
        [SerializeField] float mouseDepth = -0.1f;

        public Targetable CurrentTarget { get; private set; }

        void Start()
        {
            if (!owner) owner = GetComponentInParent<Player>();
        }

        // Called once per frame by Player.Update.
        public void UpdateAim(Vector2 aim, bool gamepad)
        {
            if (gamepad) MoveByStick(aim);
            else MoveToMouseGround(aim);

            SetTarget(SoftLockSelector.Pick(transform.position, TargetRegistry.All, softLockRadius));

        }

        // Gamepad path: offset from the player in world XY, same depth as the mouse path.
        void MoveByStick(Vector2 aim)
        {
            Vector3 origin = owner.transform.position;
            transform.position = new Vector3(origin.x + aim.x * owner.range, origin.y + aim.y * owner.range, mouseDepth);
        }

        // Mouse path: 3D raycast from the camera onto the Plane/Ground colliders.
        void MoveToMouseGround(Vector2 screenPos)
        {
            if (!Camera.main) return;

            Ray ray = Camera.main.ScreenPointToRay(screenPos);
            if (!Physics.Raycast(ray, out RaycastHit hit, Mathf.Infinity, groundMask)) return;

            transform.position = new Vector3(hit.point.x, hit.point.y, mouseDepth);
        }

        void SetTarget(Targetable next)
        {
            if (next == CurrentTarget) return;

            if (CurrentTarget) CurrentTarget.SetHighlighted(false);
            CurrentTarget = next;
            if (CurrentTarget) CurrentTarget.SetHighlighted(true);
        }
    }
}
