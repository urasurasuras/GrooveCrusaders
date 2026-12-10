using System;
using UnityEngine;

namespace GrooveCrusaders.Combat
{
    // Minimal HP holder. Put on anything that can take damage (e.g. test enemy next to Targetable).
    public class Health : MonoBehaviour
    {
        [SerializeField] float maxHp = 10f;
        [Tooltip("Off: refills instead of being destroyed at 0 HP.")]
        [SerializeField] bool destroyOnDeath = true;

        float invulnerableUntil;

        public float Current { get; private set; }
        public bool IsInvulnerable => Time.time < invulnerableUntil;

        // Raised at 0 HP, before the object is destroyed or refilled.
        public event Action Died;

        void Awake()
        {
            Current = maxHp;
        }

        public void SetMax(float value)
        {
            maxHp = Current = value;
        }

        public void GrantInvulnerability(float seconds)
        {
            invulnerableUntil = Mathf.Max(invulnerableUntil, Time.time + seconds);
        }

        public void TakeDamage(float amount)
        {
            if (Current <= 0f || IsInvulnerable) return;

            Current -= amount;
            Debug.Log($"{name} took {amount}, HP {Current}/{maxHp}", this);
            if (Current <= 0f) Die();
        }

        void Die()
        {
            Died?.Invoke();
            if (destroyOnDeath)
            {
                Destroy(gameObject);
                return;
            }

            Debug.Log($"{name} was downed; HP refilled", this);
            Current = maxHp;
        }
    }
}
