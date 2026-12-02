using System.Collections.Generic;
using UnityEngine;

namespace GrooveCrusaders.Targeting
{
    // Pure selection logic: nearest candidate within radius, or null.
    public static class SoftLockSelector
    {
        public static Targetable Pick(Vector2 aimPoint, IReadOnlyList<Targetable> candidates, float radius)
        {
            Targetable best = null;
            float bestSqr = radius * radius;

            for (int i = 0; i < candidates.Count; i++)
            {
                Targetable c = candidates[i];
                if (!c) continue;

                float sqr = ((Vector2)c.transform.position - aimPoint).sqrMagnitude;
                if (sqr <= bestSqr)
                {
                    bestSqr = sqr;
                    best = c;
                }
            }
            return best;
        }
    }
}
