using UnityEngine;

namespace GrooveCrusaders.Enemies
{
    // Danger area on the floor: a fixed rim and an inner ring that grows to meet it.
    public class TelegraphCircle : MonoBehaviour
    {
        const int Segments = 48;
        const float Lift = -0.02f; // just above the floor
        // The floor is on Default; effects created there get painted over.
        const string SortingLayerName = "UI";

        LineRenderer rim, fill;
        float radius;

        public static TelegraphCircle Create(HazardData data)
        {
            var circle = new GameObject("Telegraph").AddComponent<TelegraphCircle>();
            circle.radius = data.blastRadius;
            circle.rim = circle.CreateRing("Rim", data, data.telegraphWidth);
            circle.fill = circle.CreateRing("Fill", data, data.telegraphWidth * 2f);
            circle.SetRadius(circle.rim, circle.radius);
            return circle;
        }

        public void Show(Vector2 centre)
        {
            transform.position = new Vector3(centre.x, centre.y, Lift);
            SetFill(0f);
            gameObject.SetActive(true);
        }

        public void Hide() => gameObject.SetActive(false);

        public void SetFill(float amount) => SetRadius(fill, radius * Mathf.Clamp01(amount));

        LineRenderer CreateRing(string ringName, HazardData data, float width)
        {
            var ring = new GameObject(ringName);
            ring.transform.SetParent(transform, false);

            var line = ring.AddComponent<LineRenderer>();
            line.useWorldSpace = false;
            line.loop = true;
            line.positionCount = Segments;
            line.widthMultiplier = width;
            line.sharedMaterial = data.telegraphMaterial;
            line.sortingLayerName = SortingLayerName;
            line.startColor = line.endColor = data.telegraphColor;
            return line;
        }

        void SetRadius(LineRenderer line, float ringRadius)
        {
            for (int i = 0; i < Segments; i++)
            {
                float angle = 2f * Mathf.PI * i / Segments;
                line.SetPosition(i, new Vector3(Mathf.Cos(angle) * ringRadius, Mathf.Sin(angle) * ringRadius, 0f));
            }
        }
    }
}
