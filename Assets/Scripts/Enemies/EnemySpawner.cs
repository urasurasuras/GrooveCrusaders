using System;
using GrooveCrusaders.Rhythm;
using UnityEngine;

namespace GrooveCrusaders.Enemies
{
    // Places a fixed set of enemies at start. Stands in until the mission manager spawns waves.
    public class EnemySpawner : MonoBehaviour
    {
        [Serializable]
        struct Placement
        {
            public EnemyData data;
            public Vector2 position;
        }

        [SerializeField] BeatTracker tracker;
        [SerializeField] Placement[] enemies;

        void Start()
        {
            foreach (Placement placement in enemies)
                if (placement.data) Enemy.Spawn(placement.data, placement.position, tracker);
        }
    }
}
