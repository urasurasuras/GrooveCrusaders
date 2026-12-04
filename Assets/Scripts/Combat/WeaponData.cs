using UnityEngine;

namespace GrooveCrusaders.Combat
{
    // How one kind of attack hits, looks and sounds.
    [System.Serializable]
    public class AttackProfile
    {
        public float damage = 1f;

        [Header("Beam")]
        public Color color = new Color(0.5f, 0.85f, 1f);
        public float width = 0.02f;       // world units
        public float jitter = 0.08f;      // sideways zigzag, world units
        public float lifetime = 0.08f;    // game seconds, so slow-motion stretches it
        [Tooltip("Off: only a small spark at the target. On: a beam from the guitar.")]
        public bool beam;

        [Header("Slow motion (0 seconds = none)")]
        public float slowSeconds;
        [Range(0.05f, 1f)] public float slowScale = 0.2f;

        [Header("Juice")]
        public float shake;               // world units
        [Tooltip("Leave empty to use a generated PLACEHOLDER_ tone.")]
        public AudioClip sfx;
    }

    // Data for a weapon, so new ones are assets rather than code.
    [CreateAssetMenu(menuName = "GrooveCrusaders/Weapon")]
    public class WeaponData : ScriptableObject
    {
        public float range = 6f; // world units from owner to target

        public AttackProfile offBeat = new AttackProfile();

        public AttackProfile onBeat = new AttackProfile
        {
            damage = 3f,
            color = new Color(0.75f, 0.95f, 1f),
            width = 0.09f,
            jitter = 0.15f,
            lifetime = 0.15f,
            beam = true,
            slowSeconds = 0.15f,
            slowScale = 0.2f,
            shake = 0.08f
        };
    }
}
