using GrooveCrusaders.Combat;
using UnityEngine;

namespace GrooveCrusaders.Characters
{
    // Base for a character's slotted ability: cooldown, duration and invulnerability frames.
    // Timed with game time, so a slow-motion effect slows abilities too.
    public abstract class Ability : MonoBehaviour
    {
        [SerializeField] protected float duration = 0.15f; // seconds the ability is active
        [SerializeField] float cooldown = 0.8f;            // seconds from one use to the next
        [SerializeField] float invulnerableTime = 0.2f;    // seconds damage is ignored after use

        float readyAt, activeUntil;

        public bool IsActive => Time.fixedTime < activeUntil;
        public bool IsReady => Time.time >= readyAt;

        // Returns false while cooling down. `direction` is where the user wants to go.
        public bool TryUse(Vector2 direction)
        {
            if (!IsReady) return false;

            readyAt = Time.time + cooldown;
            activeUntil = Time.fixedTime + duration;
            if (TryGetComponent(out Health health)) health.GrantInvulnerability(invulnerableTime);
            Begin(direction);
            return true;
        }

        protected abstract void Begin(Vector2 direction);

        // Called every physics step by the owner. Returns true if the ability moved the body this step,
        // in which case normal movement is skipped.
        public abstract bool FixedTick(Rigidbody2D body);
    }
}
