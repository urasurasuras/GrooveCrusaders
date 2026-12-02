using System.Collections.Generic;
using GrooveCrusaders.Characters;
using UnityEngine;

namespace GrooveCrusaders.Architecture
{
    public class GameManager : MonoBehaviour
    {
        public static GameManager Instance { get; private set; }

        public List<Player> playerList = new List<Player>();

        Config cfg;

        void Awake()
        {
            if (Instance)
            {
                Destroy(gameObject);
                return;
            }

            Instance = this;
            DontDestroyOnLoad(gameObject);
            cfg = GetComponent<Config>();
        }

        public void RegisterPlayerControl(Player p)
        {
            if (!p) return;

            if (cfg && p.cfg)
            {
                p.cfg.ch_deadzone = cfg.ch_deadzone;
                p.cfg.ch_fade = cfg.ch_fade;
            }

            if (!playerList.Contains(p)) playerList.Add(p);
        }

        public void DeregisterPlayerControl(Player p)
        {
            playerList.Remove(p);
        }
    }
}
