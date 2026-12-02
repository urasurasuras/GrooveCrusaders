using UnityEngine;

namespace GrooveCrusaders.Rendering
{
    // Single place to edit the camera angle. Billboards read Pitch, so changing it here re-aims everything.
    [ExecuteAlways]
    [RequireComponent(typeof(Camera))]
    public class CameraRig : MonoBehaviour
    {
        public static float Pitch { get; private set; } = 20f;

        [Tooltip("Degrees the camera looks down. Sprites and the back wall tilt to match.")]
        [Range(0f, 80f)] [SerializeField] float pitch = 20f;
        [SerializeField] float fieldOfView = 60f;
        [SerializeField] float farClip = 50f;

        void OnEnable() => Apply();

        void OnValidate() => Apply();

        void LateUpdate() => Apply();

        void Apply()
        {
            Pitch = pitch;
            transform.rotation = Quaternion.Euler(-pitch, 0f, 0f);

            var cam = GetComponent<Camera>();
            cam.orthographic = false;
            cam.fieldOfView = fieldOfView;
            cam.farClipPlane = farClip;
        }
    }
}
