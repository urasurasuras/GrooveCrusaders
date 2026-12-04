using System.Collections.Generic;
using GrooveCrusaders.Architecture;
using GrooveCrusaders.Characters;
using UnityEngine;

namespace GrooveCrusaders.Rendering
{
    // Single place to edit the camera angle and position. Billboards read Pitch, so changing it here re-aims everything.
    [ExecuteAlways]
    [RequireComponent(typeof(Camera))]
    public class CameraRig : MonoBehaviour
    {
        public static float Pitch { get; private set; } = 20f;

        [Tooltip("Degrees the camera looks down. Sprites and the back wall tilt to match.")]
        [Range(0f, 80f)] [SerializeField] float pitch = 20f;
        [SerializeField] float fieldOfView = 60f;
        [SerializeField] float farClip = 50f;

        [Header("Follow (off = fixed stage camera)")]
        [SerializeField] bool follow;
        [Tooltip("The camera centres on the bounds of all of these. Left empty, it follows every registered player.")]
        [SerializeField] List<Transform> followTargets = new List<Transform>();
        [Tooltip("Camera position relative to the followed point, along the camera's own axes: Z is the distance back from it, X and Y shift it on screen.")]
        [SerializeField] Vector3 targetOffset = new Vector3(0f, -0.21f, -9.65f); // same framing as the stage camera at pitch 20
        [Tooltip("Roughly the seconds taken to catch up. 0 locks the camera to the target.")]
        [Range(0f, 1f)] [SerializeField] float smoothTime = 0.15f;
        [SerializeField] bool clampToBounds = true;
        [Tooltip("World XY area the followed point is kept inside.")]
        [SerializeField] Rect focusBounds = new Rect(-4f, -2f, 8f, 4f);

        // The stage view to return to. Serialized so a scene saved while previewing follow still remembers it.
        [SerializeField, HideInInspector] Vector3 stagePosition;
        [SerializeField, HideInInspector] bool awayFromStage;

        Vector3 focus, focusVelocity;
        bool following;

        public bool Follow
        {
            get => follow;
            set => follow = value;
        }

        void OnEnable() => Apply();

        // Also moves the camera in edit mode, so the offset can be tuned without pressing Play.
        void OnValidate()
        {
            Apply();
            if (!Application.isPlaying) PreviewPosition();
        }

        // Runs after targets have moved this frame.
        void LateUpdate()
        {
            Apply();
            if (Application.isPlaying) UpdatePosition();
            else PreviewPosition(); // keeps up when a target is moved in the editor
        }

        void Apply()
        {
            Pitch = pitch;
            transform.rotation = Quaternion.Euler(-pitch, 0f, 0f);

            var cam = GetComponent<Camera>();
            cam.orthographic = false;
            cam.fieldOfView = fieldOfView;
            cam.farClipPlane = farClip;
        }

        // Edit mode: jump straight to where follow would settle, with no smoothing.
        void PreviewPosition()
        {
            if (!follow) ReturnToStage();
            else if (TryGetTargetCentre(out Vector3 target)) PlaceAt(Clamp(target));
        }

        void PlaceAt(Vector3 point)
        {
            if (!awayFromStage)
            {
                stagePosition = transform.position;
                awayFromStage = true;
            }
            transform.position = point + transform.rotation * targetOffset;
        }

        void ReturnToStage()
        {
            if (!awayFromStage) return;

            transform.position = stagePosition;
            awayFromStage = false;
        }

        Vector3 Clamp(Vector3 point)
        {
            if (!clampToBounds) return point;

            point.x = Mathf.Clamp(point.x, focusBounds.xMin, focusBounds.xMax);
            point.y = Mathf.Clamp(point.y, focusBounds.yMin, focusBounds.yMax);
            return point;
        }

        void UpdatePosition()
        {
            if (!follow || !TryGetTargetCentre(out Vector3 target))
            {
                ReturnToStage();
                following = false;
                return;
            }

            if (!following)
            {
                // Glide from wherever the camera is to the target.
                focus = transform.position - transform.rotation * targetOffset;
                focusVelocity = Vector3.zero;
                following = true;
            }

            target = Clamp(target);
            if (smoothTime <= 0f) focus = target;
            else if (Time.deltaTime > 0f) focus = Vector3.SmoothDamp(focus, target, ref focusVelocity, smoothTime);

            PlaceAt(focus);
        }

        bool TryGetTargetCentre(out Vector3 centre)
        {
            var bounds = new Bounds();
            bool any = false;
            foreach (Transform t in followTargets) Include(t, ref bounds, ref any);

            // No GameManager in edit mode, so find the players in the scene.
            if (!any && !Application.isPlaying)
            {
                foreach (var player in FindObjectsByType<Player>(FindObjectsSortMode.None))
                    Include(player.transform, ref bounds, ref any);
            }

            if (!any && GameManager.Instance)
            {
                foreach (var player in GameManager.Instance.playerList)
                    if (player) Include(player.transform, ref bounds, ref any);
            }

            centre = bounds.center;
            return any;
        }

        static void Include(Transform t, ref Bounds bounds, ref bool any)
        {
            if (!t) return;

            if (any) bounds.Encapsulate(t.position);
            else bounds = new Bounds(t.position, Vector3.zero);
            any = true;
        }
    }
}
