using System;
using GrooveCrusaders.Architecture;
using GrooveCrusaders.Rendering;
using GrooveCrusaders.Rhythm;
using GrooveCrusaders.Targeting;
using UnityEngine;

namespace GrooveCrusaders.Combat
{
    // Aims the guitar at the crosshair and hits the soft-locked target instantly.
    public class Weapon : MonoBehaviour
    {
        public float rotationDZ;

        [SerializeField] WeaponData data;

        Transform owner;
        Transform crosshair;
        Crosshair aim;
        AudioSource offBeatSource, onBeatSource;
        Material effectMaterial;
        AudioClip offBeatClip;

        // Raised after each hit, before damage is applied. Hook for pedal mods such as chain bounces.
        public event Action<Targetable, HitTiming> OnHit;

        void Start()
        {
            owner = transform.parent;
            crosshair = owner.GetChild(0); // prefab contract: Sprite Holder child 0 is the crosshair
            aim = crosshair.GetComponent<Crosshair>();
            effectMaterial = crosshair.GetComponent<SpriteRenderer>().sharedMaterial; // unlit, no depth write

            if (!data)
            {
                Debug.LogWarning("Weapon has no WeaponData; using defaults.", this);
                data = ScriptableObject.CreateInstance<WeaponData>();
            }

            offBeatSource = CreateSource();
            onBeatSource = CreateSource(); // separate, so it can be scheduled onto the beat
            offBeatClip = data.offBeat.sfx ? data.offBeat.sfx : PlaceholderSfx.Create("Zap", 0.06f, 220f);
            onBeatSource.clip = data.onBeat.sfx ? data.onBeat.sfx : PlaceholderSfx.Create("Riff", 0.07f, 330f, 440f, 660f);
        }

        AudioSource CreateSource()
        {
            var source = gameObject.AddComponent<AudioSource>();
            source.playOnAwake = false;
            return source;
        }

        void Update()
        {
            Vector3 diff = owner.position - crosshair.position;
            if (diff.magnitude <= rotationDZ) return;

            float angle = Mathf.Atan2(diff.y, diff.x) * Mathf.Rad2Deg - 180f;
            transform.rotation = owner.rotation * Quaternion.Euler(0f, 0f, angle); // tilt comes from the billboarded holder
        }

        public void Attack(HitTiming timing, double beatDspTime)
        {
            Targetable target = aim ? aim.CurrentTarget : null;
            if (!target || !InRange(target)) return;

            bool onBeat = timing == HitTiming.OnBeat;
            AttackProfile profile = onBeat ? data.onBeat : data.offBeat;

            // Read positions before damage, which may destroy the target.
            var body = target.GetComponentInChildren<SpriteRenderer>();
            Vector3 hitPoint = body ? body.bounds.center : target.transform.position;
            LightningEffect.Spawn(transform.position, hitPoint, profile, effectMaterial);

            PlaySfx(onBeat, beatDspTime);
            if (profile.slowSeconds > 0f && SlowMotion.Instance) SlowMotion.Instance.Play(profile.slowSeconds, profile.slowScale);
            if (profile.shake > 0f && CameraShake.Instance) CameraShake.Instance.Shake(profile.shake);

            target.Flash();
            OnHit?.Invoke(target, timing);
            if (target.TryGetComponent(out Health health)) health.TakeDamage(profile.damage);
        }

        // On-beat hits sound on the beat itself: an early press waits for it, a late one plays at once.
        void PlaySfx(bool onBeat, double beatDspTime)
        {
            if (onBeat) onBeatSource.PlayScheduled(beatDspTime);
            else offBeatSource.PlayOneShot(offBeatClip);
        }

        bool InRange(Targetable target)
        {
            float sqrDist = ((Vector2)target.transform.position - (Vector2)owner.position).sqrMagnitude;
            return sqrDist <= data.range * data.range;
        }
    }
}
