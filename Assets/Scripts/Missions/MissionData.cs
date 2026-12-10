using System;
using GrooveCrusaders.Enemies;
using UnityEngine;

namespace GrooveCrusaders.Missions
{
    // One mission tier: the waves to exterminate. Difficulty comes from composition, so enemy HP stays memorable.
    [CreateAssetMenu(menuName = "GrooveCrusaders/Mission")]
    public class MissionData : ScriptableObject
    {
        [Serializable]
        public struct Group
        {
            public EnemyData enemy;
            [Min(1)] public int count;
        }

        [Serializable]
        public struct Wave
        {
            public Group[] groups;
        }

        [Min(1)] public int breakBeats = 4; // pause before each wave
        public Wave[] waves;
    }
}
