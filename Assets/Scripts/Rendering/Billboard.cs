using UnityEngine;

namespace GrooveCrusaders.Rendering
{
    // Tilts an upright sprite to face the camera. Matching the camera pitch keeps every billboard
    // perpendicular to the view direction, so depth depends only on the object's Y and the depth
    // buffer sorts entities without sorting orders.
    [ExecuteAlways]
    public class Billboard : MonoBehaviour
    {
        void LateUpdate()
        {
            transform.rotation = Quaternion.Euler(-CameraRig.Pitch, 0f, 0f);
        }
    }
}
