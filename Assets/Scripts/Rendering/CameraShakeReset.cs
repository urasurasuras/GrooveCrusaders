using UnityEngine;

namespace GrooveCrusaders.Rendering
{
    // Takes last frame's shake off before other scripts read the camera. Added by CameraShake.
    [DefaultExecutionOrder(-100)]
    public class CameraShakeReset : MonoBehaviour
    {
        CameraShake shake;

        public void Init(CameraShake owner) => shake = owner;

        void Update()
        {
            if (shake) shake.Remove();
        }
    }
}
