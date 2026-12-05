using GrooveCrusaders.Characters;
using UnityEngine;

namespace GrooveCrusaders.Enemies
{
    // Ranged: marks where a player stands, fills the circle over a few beats, then detonates.
    public class Hazard : Enemy
    {
        HazardData data;
        TelegraphCircle telegraph;
        int beats; // beats since the current rest or charge began
        bool charging;

        public void Init(HazardData hazardData) => data = hazardData;

        protected override void Beat(int beatIndex)
        {
            beats++;
            if (!charging)
            {
                if (beats > data.restBeats) StartCharge();
            }
            else if (beats >= data.chargeBeats) Detonate();
        }

        void LateUpdate()
        {
            if (charging) telegraph.SetFill((beats + Tracker.BeatProgress) / data.chargeBeats);
        }

        void StartCharge()
        {
            Player target = NearestPlayer();
            if (!target) return;

            if (!telegraph) telegraph = TelegraphCircle.Create(data);
            telegraph.Show(target.transform.position);
            charging = true;
            beats = 0;
        }

        void Detonate()
        {
            HitPlayers(telegraph.transform.position, data.blastRadius, data.damage);
            telegraph.Hide();
            charging = false;
            beats = 0;
        }

        protected override void OnDestroy()
        {
            base.OnDestroy();
            if (telegraph) Destroy(telegraph.gameObject);
        }
    }
}
