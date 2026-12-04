using UnityEngine;

namespace GrooveCrusaders.Rendering
{
    // Adds a decaying jolt on top of wherever CameraRig put the camera. The offset is added after the rig
    // (late order) and removed before anything else runs next frame (early order), so it never builds up
    // and mouse aiming is not disturbed by it.
    [DefaultExecutionOrder(100)]
    [RequireComponent(typeof(Camera))]
    public class CameraShake : MonoBehaviour
    {
        public static CameraShake Instance { get; private set; }

        [SerializeField] float duration = 0.18f; // real seconds
        [Tooltip("Scales every shake. 0 turns it off.")]
        [SerializeField] float strength = 1f;

        Vector3 applied;
        float amplitude, remaining;

        void Awake()
        {
            Instance = this;
            gameObject.AddComponent<CameraShakeReset>().Init(this);
        }

        public void Shake(float worldUnits)
        {
            amplitude = worldUnits * strength;
            remaining = duration;
        }

        void LateUpdate()
        {
            if (remaining <= 0f) return;

            remaining -= Time.unscaledDeltaTime;
            float fade = Mathf.Clamp01(remaining / duration);
            applied = transform.rotation * (Vector3)(Random.insideUnitCircle * (amplitude * fade));
            transform.position += applied;
        }

        public void Remove()
        {
            transform.position -= applied;
            applied = Vector3.zero;
        }
    }
}
