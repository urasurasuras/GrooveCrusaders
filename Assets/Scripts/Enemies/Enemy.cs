using GrooveCrusaders.Architecture;
using GrooveCrusaders.Characters;
using GrooveCrusaders.Combat;
using GrooveCrusaders.Rendering;
using GrooveCrusaders.Rhythm;
using GrooveCrusaders.Targeting;
using UnityEngine;

namespace GrooveCrusaders.Enemies
{
    // Shared enemy setup: builds the body from data, follows the beat and hurts players.
    public abstract class Enemy : MonoBehaviour
    {
        const float HitShake = 0.05f; // world units

        protected BeatTracker Tracker { get; private set; }

        public static Enemy Spawn(EnemyData data, Vector2 position, BeatTracker tracker)
        {
            var body = new GameObject(data.name);
            body.transform.position = position;

            var renderer = body.AddComponent<SpriteRenderer>();
            renderer.sprite = data.sprite;
            renderer.sharedMaterial = data.material;
            renderer.color = data.tint; // before Targetable, which remembers it as the base colour

            body.AddComponent<Billboard>();
            body.AddComponent<Health>().SetMax(data.maxHp);
            body.AddComponent<Targetable>();

            Enemy enemy = data.AddBehaviour(body);
            enemy.Tracker = tracker;
            if (tracker) tracker.OnBeat += enemy.Beat;
            return enemy;
        }

        protected virtual void OnDestroy()
        {
            if (Tracker) Tracker.OnBeat -= Beat;
        }

        protected abstract void Beat(int beatIndex);

        // The closest living player, or null.
        protected Player NearestPlayer()
        {
            if (!GameManager.Instance) return null;

            Player nearest = null;
            float best = float.MaxValue;
            foreach (Player player in GameManager.Instance.playerList)
            {
                if (!player) continue;

                float sqr = ((Vector2)(player.transform.position - transform.position)).sqrMagnitude;
                if (sqr >= best) continue;

                best = sqr;
                nearest = player;
            }
            return nearest;
        }

        // Damages every player within `radius` of `centre`. Invulnerable players are unaffected.
        protected static void HitPlayers(Vector2 centre, float radius, float damage)
        {
            if (!GameManager.Instance) return;

            foreach (Player player in GameManager.Instance.playerList)
            {
                if (!player || ((Vector2)player.transform.position - centre).sqrMagnitude > radius * radius) continue;
                if (!player.TryGetComponent(out Health health) || health.IsInvulnerable) continue;

                health.TakeDamage(damage);
                if (CameraShake.Instance) CameraShake.Instance.Shake(HitShake);
            }
        }
    }
}
