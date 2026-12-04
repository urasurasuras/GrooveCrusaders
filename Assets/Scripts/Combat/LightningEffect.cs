using UnityEngine;

namespace GrooveCrusaders.Combat
{
    // Short-lived jagged lightning: either a bolt between two points or a spark burst at one.
    public class LightningEffect : MonoBehaviour
    {
        const int BoltPoints = 12;
        const int SparkPoints = 9;
        // The floor is on Default; effects created there get painted over (see the roadmap's known bugs).
        const string SortingLayerName = "UI";

        LineRenderer line;
        Vector3 from, to;
        float jitter, age, lifetime, width;
        bool bolt;

        public static LightningEffect Spawn(Vector3 from, Vector3 to, AttackProfile profile, Material material)
        {
            var go = new GameObject(profile.beam ? "Lightning Beam" : "Spark");
            var effect = go.AddComponent<LightningEffect>();
            effect.from = from;
            effect.to = to;
            effect.bolt = profile.beam;
            effect.jitter = profile.jitter;
            effect.lifetime = Mathf.Max(0.01f, profile.lifetime);
            effect.width = profile.width;

            var line = go.AddComponent<LineRenderer>();
            line.sharedMaterial = material;
            line.sortingLayerName = SortingLayerName;
            line.positionCount = profile.beam ? BoltPoints : SparkPoints;
            line.startColor = line.endColor = profile.color;
            effect.line = line;
            effect.Redraw();
            return effect;
        }

        void Update()
        {
            age += Time.deltaTime;
            if (age >= lifetime)
            {
                Destroy(gameObject);
                return;
            }
            Redraw();
        }

        // New random zigzag every frame, thinning out over the lifetime.
        void Redraw()
        {
            line.widthMultiplier = width * (1f - age / lifetime);
            int last = line.positionCount - 1;
            for (int i = 0; i <= last; i++)
            {
                Vector3 point;
                if (bolt)
                {
                    point = Vector3.Lerp(from, to, (float)i / last);
                    if (i > 0 && i < last) point += (Vector3)(Random.insideUnitCircle * jitter);
                }
                else
                {
                    // Spikes alternating between the centre and the rim.
                    point = to;
                    if (i % 2 == 1) point += (Vector3)(Random.insideUnitCircle.normalized * (jitter * 2f));
                }
                line.SetPosition(i, point);
            }
        }
    }
}
