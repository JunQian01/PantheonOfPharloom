#if DEBUG
using UnityExplorer;
#endif

namespace PantheonOfPharloom
{
    public static class PopLogger
    {
        #if DEBUG
                public static void Log(object message) => ExplorerCore.Log(message);
                public static void LogWarning(object message) => ExplorerCore.LogWarning(message);
                public static void LogError(object message) => ExplorerCore.LogError(message);
        #else
                public static void Log(object message) { }
                public static void LogWarning(object message) { }
                public static void LogError(object message) { }
        #endif
    }
}