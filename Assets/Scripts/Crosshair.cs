using UnityEngine;

public class Crosshair : MonoBehaviour
{
    [SerializeField] Player owner;
    [SerializeField] float softLockRadius = 0.75f; // world units, XY plane
    [SerializeField] float mouseDepth = -0.1f;

    public Targetable CurrentTarget { get; private set; }

    void Start()
    {
        if (!owner) owner = transform.parent.GetComponent<Player>();
    }

    // Called once per frame by Player.Update.
    public void UpdateAim(Vector2 aim, bool gamepad)
    {
        if (gamepad)
            transform.localPosition = aim * owner.range;
        else
            MoveToMouseGround(aim);

        SetTarget(SoftLockSelector.Pick(transform.position, TargetRegistry.All, softLockRadius));

        if (DebugManager.Instance) DebugManager.Instance.Deboog("World pos", transform.position);
    }

    // Mouse path: 3D raycast from the camera onto the Plane/Ground colliders.
    void MoveToMouseGround(Vector2 screenPos)
    {
        if (!Camera.main) return;

        Ray ray = Camera.main.ScreenPointToRay(screenPos);
        if (!Physics.Raycast(ray, out RaycastHit hit)) return;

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
