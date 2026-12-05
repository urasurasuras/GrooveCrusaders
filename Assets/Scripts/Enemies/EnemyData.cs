using UnityEngine;

namespace GrooveCrusaders.Enemies
{
    // Stats and look of one enemy type, so new enemies are assets rather than code or prefabs.
    public abstract class EnemyData : ScriptableObject
    {
        public float maxHp = 10f;
        public float damage = 1f;

        [Header("Look")]
        public Sprite sprite;
        public Material material;
        public Color tint = Color.white;

        // Adds the behaviour that drives this kind of enemy.
        public abstract Enemy AddBehaviour(GameObject body);
    }
}
