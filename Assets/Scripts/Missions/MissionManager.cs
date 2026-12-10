using System.Collections.Generic;
using GrooveCrusaders.Characters;
using GrooveCrusaders.Combat;
using GrooveCrusaders.Enemies;
using GrooveCrusaders.Rhythm;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace GrooveCrusaders.Missions
{
    // Runs one exterminate mission: spawns waves on the beat, wins when the last is cleared,
    // loses when a player is downed, then restarts the scene.
    public class MissionManager : MonoBehaviour
    {
        enum State { Break, Fighting, Won, Lost }

        [SerializeField] BeatTracker tracker;
        [SerializeField] MissionData mission; // the tier to play; the hub will choose it later
        [SerializeField] Vector2[] spawnPoints;
        [SerializeField] float restartSeconds = 4f;

        readonly List<Health> enemies = new List<Health>();
        Player[] players;
        State state;
        int wave;       // index of the current or upcoming wave
        int breakBeats; // beats left before it spawns

        void Start()
        {
            if (!tracker || !mission || mission.waves.Length == 0 || spawnPoints.Length == 0)
            {
                Debug.LogError("MissionManager needs a tracker, a mission with waves and spawn points.", this);
                enabled = false;
                return;
            }

            players = FindObjectsByType<Player>(FindObjectsSortMode.None);
            foreach (Player player in players)
                if (player.TryGetComponent(out Health health)) health.Died += Lose;

            tracker.OnBeat += Beat;
            StartBreak();
        }

        void OnDestroy()
        {
            if (tracker) tracker.OnBeat -= Beat;
        }

        void Beat(int beatIndex)
        {
            if (state == State.Break && --breakBeats <= 0) SpawnWave();
        }

        void StartBreak()
        {
            state = State.Break;
            breakBeats = mission.breakBeats;
        }

        void SpawnWave()
        {
            state = State.Fighting;
            Vector2[] points = PointsFarthestFromPlayers();
            int next = 0;
            foreach (MissionData.Group group in mission.waves[wave].groups)
                for (int i = 0; i < group.count; i++)
                    SpawnEnemy(group.enemy, points[next++ % points.Length]);

            if (enemies.Count == 0) ClearWave(); // an empty wave must not stall the mission
        }

        void SpawnEnemy(EnemyData data, Vector2 position)
        {
            Health health = Enemy.Spawn(data, position, tracker).GetComponent<Health>();
            health.Died += () => Remove(health);
            enemies.Add(health);
        }

        void Remove(Health enemy)
        {
            enemies.Remove(enemy);
            if (state == State.Fighting && enemies.Count == 0) ClearWave();
        }

        void ClearWave()
        {
            wave++;
            if (wave < mission.waves.Length) StartBreak();
            else End(State.Won);
        }

        void Lose()
        {
            if (state == State.Won || state == State.Lost) return;

            foreach (Health enemy in enemies)
                Destroy(enemy.gameObject);
            enemies.Clear();
            End(State.Lost);
        }

        void End(State result)
        {
            state = result;
            Debug.Log($"Mission {result}", this);
            Invoke(nameof(Restart), restartSeconds);
        }

        void Restart() => SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);

        Vector2[] PointsFarthestFromPlayers()
        {
            var points = (Vector2[])spawnPoints.Clone();
            System.Array.Sort(points, (a, b) => DistanceToPlayers(b).CompareTo(DistanceToPlayers(a)));
            return points;
        }

        float DistanceToPlayers(Vector2 point)
        {
            float best = float.MaxValue;
            foreach (Player player in players)
                if (player) best = Mathf.Min(best, ((Vector2)player.transform.position - point).sqrMagnitude);
            return best;
        }

        // PLACEHOLDER until the HUD (step 6.2).
        void OnGUI()
        {
            string text = state switch
            {
                State.Won => "MISSION COMPLETE",
                State.Lost => "MISSION FAILED",
                _ => $"{mission.name}  -  Wave {wave + 1}/{mission.waves.Length}  -  Enemies {enemies.Count}"
            };
            GUI.Label(new Rect(10f, 10f, 400f, 25f), text);
        }
    }
}
