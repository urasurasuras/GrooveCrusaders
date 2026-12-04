using UnityEngine;

namespace GrooveCrusaders.Rhythm
{
    // Ring around the crosshair that closes in on each beat and flashes as it lands.
    // Sized through line points, not Transform.localScale.
    public class BeatRing : MonoBehaviour
    {
        const int Segments = 48;

        [SerializeField] float innerRadius = 0.15f; // world units, on the beat
        [SerializeField] float outerRadius = 0.35f; // world units, just after the previous beat
        [SerializeField] float width = 0.025f;
        [SerializeField] Color color = new Color(0.4f, 0.9f, 1f);

        BeatTracker tracker;
        LineRenderer line;

        void Start()
        {
            tracker = FindFirstObjectByType<BeatTracker>();

            var ring = new GameObject("Beat Ring");
            ring.layer = gameObject.layer;
            ring.transform.SetParent(transform, false);

            line = ring.AddComponent<LineRenderer>();
            line.useWorldSpace = false;
            line.loop = true;
            line.positionCount = Segments;
            line.widthMultiplier = width;
            if (TryGetComponent(out SpriteRenderer sprite))
            {
                line.sharedMaterial = sprite.sharedMaterial;
                // Same layer as the crosshair. On the default layer the floor paints over the ring in the stage's back half.
                line.sortingLayerID = sprite.sortingLayerID;
                line.sortingOrder = sprite.sortingOrder;
            }
        }

        void LateUpdate()
        {
            line.enabled = tracker && tracker.BeatIndex >= 0;
            if (!line.enabled) return;

            // Parallel to the floor. Following the billboard tilt would dip a wide ring's lower edge below it.
            line.transform.rotation = Quaternion.identity;

            float progress = tracker.BeatProgress;
            float radius = Mathf.Lerp(outerRadius, innerRadius, progress);
            for (int i = 0; i < Segments; i++)
            {
                float angle = 2f * Mathf.PI * i / Segments;
                line.SetPosition(i, new Vector3(Mathf.Cos(angle) * radius, Mathf.Sin(angle) * radius, 0f));
            }

            // Brightest at the beat, fading in again as the ring approaches the next one.
            Color c = color;
            c.a = Mathf.Lerp(0.25f, 1f, Mathf.Abs(progress * 2f - 1f));
            line.startColor = line.endColor = c;
        }
    }
}
