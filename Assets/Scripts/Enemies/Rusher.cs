using GrooveCrusaders.Characters;
using UnityEngine;

namespace GrooveCrusaders.Enemies
{
    // Melee: hops toward the nearest player on every beat and hurts on landing.
    public class Rusher : Enemy
    {
        RusherData data;
        Vector2 from, to;
        float progress = 1f; // 0 to 1 through the current hop

        public void Init(RusherData rusherData) => data = rusherData;

        protected override void Beat(int beatIndex)
        {
            Player target = NearestPlayer();
            if (!target) return;

            from = transform.position;
            // Stops just inside reach, so it stands beside the player rather than on them.
            Vector2 toTarget = (Vector2)target.transform.position - from;
            float step = Mathf.Clamp(toTarget.magnitude - data.contactRadius * 0.75f, 0f, data.hopDistance);
            to = from + toTarget.normalized * step;
            progress = 0f;
        }

        void Update()
        {
            if (progress >= 1f) return;

            progress = Mathf.Min(1f, progress + Time.deltaTime / Mathf.Max(0.01f, data.hopSeconds));

            // Height is -Z (off the floor), which targeting ignores.
            Vector3 position = Vector2.Lerp(from, to, progress);
            position.z = -Mathf.Sin(progress * Mathf.PI) * data.hopHeight;
            transform.position = position;

            if (progress >= 1f) HitPlayers(to, data.contactRadius, data.damage);
        }
    }
}
