using System.Collections.Generic;
using UnityEngine;

public class GameManager : MonoBehaviour
{
    #region Singleton
    private static GameManager _instance;

    public static GameManager Instance
    {
        get
        {
            return _instance;
        }
    }
    private void Awake()
    {
        if (_instance == null)
        {
            _instance = this;
            DontDestroyOnLoad(gameObject);
            cfg = GetComponent<Config>();
        }
        else
        {
            Destroy(gameObject);
        }
    }
    #endregion

    Config cfg;
    public List<Player> playerList = new List<Player>();

    public Plane m_Plane;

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

    public void deRegisterPlayerControl(Player p)
    {
        playerList.Remove(p);
    }
}
