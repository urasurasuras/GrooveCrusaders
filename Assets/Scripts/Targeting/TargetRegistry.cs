using System.Collections.Generic;
using UnityEngine;

namespace GrooveCrusaders.Targeting
{
    // Live list of soft-lock candidates. Targetable adds and removes itself.
    public static class TargetRegistry
    {
        static readonly List<Targetable> targets = new List<Targetable>();

        public static IReadOnlyList<Targetable> All => targets;

        public static void Register(Targetable t)
        {
            if (!targets.Contains(t)) targets.Add(t);
        }

        public static void Unregister(Targetable t)
        {
            targets.Remove(t);
        }

        // Clears stale entries if domain reload is disabled in the editor.
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        static void ResetOnLoad()
        {
            targets.Clear();
        }
    }
}
