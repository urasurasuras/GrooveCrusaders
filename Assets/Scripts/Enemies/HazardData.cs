using UnityEngine;

namespace GrooveCrusaders.Enemies
{
    [CreateAssetMenu(menuName = "GrooveCrusaders/Enemy/Hazard")]
    public class HazardData : EnemyData
    {
        [Header("Blast")]
        [Min(1)] public int chargeBeats = 3; // telegraph length
        [Min(0)] public int restBeats = 2;   // pause after a blast
        public float blastRadius = 0.5f;     // world units

        [Header("Telegraph")]
        public Material telegraphMaterial;
        public Color telegraphColor = new Color(1f, 0.25f, 0.2f);
        public float telegraphWidth = 0.025f;

        public override Enemy AddBehaviour(GameObject body)
        {
            var hazard = body.AddComponent<Hazard>();
            hazard.Init(this);
            return hazard;
        }
    }
}
