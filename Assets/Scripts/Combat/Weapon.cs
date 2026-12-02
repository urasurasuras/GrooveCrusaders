using GrooveCrusaders.Targeting;
using UnityEngine;

namespace GrooveCrusaders.Combat
{
    // Aims the guitar at the crosshair and hits the soft-locked target instantly.
    public class Weapon : MonoBehaviour
    {
        public float rotationDZ;

        [SerializeField] float attackDamage = 1f;
        [SerializeField] float attackRange = 6f; // world units from owner to target

        Transform owner;
        Transform crosshair;
        Crosshair aim;

        void Start()
        {
            owner = transform.parent;
            crosshair = owner.GetChild(0); // prefab contract: Sprite Holder child 0 is the crosshair
            aim = crosshair.GetComponent<Crosshair>();
        }

        void Update()
        {
            Vector3 diff = owner.position - crosshair.position;
            if (diff.magnitude <= rotationDZ) return;

            float angle = Mathf.Atan2(diff.y, diff.x) * Mathf.Rad2Deg - 180f;
            transform.rotation = owner.rotation * Quaternion.Euler(0f, 0f, angle); // tilt comes from the billboarded holder
        }

        public void Attack()
        {
            Targetable target = aim ? aim.CurrentTarget : null;
            if (!target || !InRange(target)) return;

            if (target.TryGetComponent(out Health health)) health.TakeDamage(attackDamage);
        }

        bool InRange(Targetable target)
        {
            float sqrDist = ((Vector2)target.transform.position - (Vector2)owner.position).sqrMagnitude;
            return sqrDist <= attackRange * attackRange;
        }
    }
}
