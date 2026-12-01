using System.Diagnostics;

namespace Debooger
{
    public class Debooger
    {
        [Conditional("UNITY_EDITOR")]
        public void Deboog(string key, object value)
        {
            if (!DebugManager.Instance) return;
            DebugManager.Instance.Deboog(key, value);
        }
    }
}
