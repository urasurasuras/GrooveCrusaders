using UnityEngine;

namespace GrooveCrusaders.Enemies
{
    [CreateAssetMenu(menuName = "GrooveCrusaders/Enemy/Rusher")]
    public class RusherData : EnemyData
    {
        [Header("Hop (one per beat)")]
        public float hopDistance = 0.4f;   // world units
        public float hopSeconds = 0.2f;    // game time
        public float hopHeight = 0.15f;    // world units
        public float contactRadius = 0.2f; // hurts players this close when it lands

        public override Enemy AddBehaviour(GameObject body)
        {
            var rusher = body.AddComponent<Rusher>();
            rusher.Init(this);
            return rusher;
        }
    }
}
