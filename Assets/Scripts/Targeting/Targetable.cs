using UnityEngine;

namespace GrooveCrusaders.Targeting
{
    // Put on any enemy that the crosshair can soft-lock onto.
    public class Targetable : MonoBehaviour
    {
        [SerializeField] Color highlightColor = new Color(1f, 0.9f, 0.4f);

        SpriteRenderer sr;
        Color baseColor;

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
            if (sr) sr.color = on ? highlightColor : baseColor;
        }
    }
}
