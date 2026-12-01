using System.Collections.Generic;
using System.Diagnostics;
using UnityEngine;

public class DebugManager : MonoBehaviour
{
    #region Singleton
    private static DebugManager _instance;

    public static DebugManager Instance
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
        }
        else
        {
            Destroy(gameObject);
        }
    }
    #endregion

    public List<string> debugVars = new List<string>();

    private void Update()
    {
        debugVars.Clear();
    }

    // Calls compile to nothing in player builds, so arguments are not evaluated there.
    [Conditional("UNITY_EDITOR")]
    public void Deboog(string key, object value)
    {
        debugVars.Add(key + ": " + value);
    }
}
