using UnityEngine;

namespace GrooveCrusaders.Characters
{
    // Covers a fixed distance in `duration`, stopping short at solid colliders.
    public class Dash : Ability
    {
        const float Skin = 0.01f;

        [SerializeField] float distance = 2f; // world units

        readonly RaycastHit2D[] hits = new RaycastHit2D[8];
        Vector2 heading;
        float remaining;

        protected override void Begin(Vector2 direction)
        {
            heading = direction.normalized;
            remaining = distance;
        }

        public override bool FixedTick(Rigidbody2D body)
        {
            if (remaining <= 0f) return false;

            // Counted by distance, not time, so the total is the same at any physics step.
            float step = Mathf.Min(remaining, distance * Time.fixedDeltaTime / Mathf.Max(duration, Time.fixedDeltaTime));
            remaining -= step;

            // The stage edge is a zero-width collider, so sweep ahead to avoid tunnelling through it.
            var filter = new ContactFilter2D { useTriggers = false };
            int count = body.Cast(heading, filter, hits, step + Skin);
            for (int i = 0; i < count; i++)
            {
                if (Vector2.Dot(hits[i].normal, heading) >= -0.01f) continue; // sliding along or leaving it

                step = Mathf.Min(step, Mathf.Max(0f, hits[i].distance - Skin));
                remaining = 0f;
            }

            body.MovePosition(body.position + heading * step);
            return true;
        }
    }
}
