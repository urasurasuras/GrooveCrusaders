using UnityEngine;

namespace GrooveCrusaders.Characters
{
    // Front/back sprite swap and render-order flip for a character part.
    [RequireComponent(typeof(SpriteRenderer))]
    public class Actor : MonoBehaviour
    {
        public Sprite frontSprite;
        public Sprite backSprite;

        [SerializeField] float depthOffset = 0.02f; // world units between body and part

        SpriteRenderer sr;

        void Awake()
        {
            sr = GetComponent<SpriteRenderer>();
        }

        public void Flip(bool facingLeft)
        {
            sr.sprite = facingLeft ? backSprite : frontSprite;
        }

        // Layers this part in front of or behind its siblings by depth (local Z on the billboarded holder),
        // not by sorting order. Negative local Z is toward the camera.
        public void SetBehind(bool behind)
        {
            Vector3 p = transform.localPosition;
            p.z = behind ? depthOffset : -depthOffset;
            transform.localPosition = p;
        }
    }
}
