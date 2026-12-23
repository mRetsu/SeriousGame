#if UNITY_WEBGL && !UNITY_EDITOR
using UnityEngine;
using UnityEngine.InputSystem.EnhancedTouch;

/// <summary>Das Spiel liest nur Touch. Am Rechner uebernimmt die Maus im Browser die Rolle des Fingers.</summary>
public static class WebMouseAsTouch
{
    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
    private static void Enable()
    {
        if (!Application.isMobilePlatform) TouchSimulation.Enable();
    }
}
#endif
