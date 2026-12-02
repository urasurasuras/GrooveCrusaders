using UnityEngine;

namespace GrooveCrusaders.Combat
{
    // Minimal HP holder. Put on anything that can take damage (e.g. test enemy next to Targetable).
    public class Health : MonoBehaviour
    {
        [SerializeField] float maxHp = 10f;

        public float Current { get; private set; }

        void Awake()
        {
            Current = maxHp;
        }

        public void TakeDamage(float amount)
        {
            if (Current <= 0f) return;

            Current -= amount;
            Debug.Log($"{name} took {amount}, HP {Current}/{maxHp}", this);
            if (Current <= 0f) Destroy(gameObject);
        }
    }
}
