using UnityEngine;

namespace GrooveCrusaders.Targeting
{
    // Put on any enemy that the crosshair can soft-lock onto.
    public class Targetable : MonoBehaviour
    {
        [SerializeField] Color highlightColor = new Color(1f, 0.9f, 0.4f);
        [SerializeField] Color flashColor = new Color(0.3f, 1f, 1f);
        [SerializeField] float flashSeconds = 0.08f; // game time

        SpriteRenderer sr;
        Color baseColor;
        bool highlighted;
        float flashUntil;

        void Awake()
        {
            sr = GetComponentInChildren<SpriteRenderer>();
            if (sr) baseColor = sr.color;
        }

        void OnEnable()
        {
            TargetRegistry.Register(this);
        }

        void OnDisable()
        {
            TargetRegistry.Unregister(this);
        }

        public void SetHighlighted(bool on)
        {
            highlighted = on;
            Refresh();
        }

        // Brief colour swap when hit.
        public void Flash()
        {
            flashUntil = Time.time + flashSeconds;
            Refresh();
        }

        void Update()
        {
            if (flashUntil <= 0f || Time.time < flashUntil) return;

            flashUntil = 0f;
            Refresh();
        }

        void Refresh()
        {
            if (sr) sr.color = flashUntil > 0f ? flashColor : highlighted ? highlightColor : baseColor;
        }
    }
}
