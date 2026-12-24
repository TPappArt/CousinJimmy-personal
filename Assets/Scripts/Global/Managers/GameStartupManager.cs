using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

public class GameStartupManager : MonoBehaviour
{
    private void Awake()
    {
#if UNITY_WEBGL && !UNITY_EDITOR
        // Let the browser drive the frame rate (requestAnimationFrame).
        Application.targetFrameRate = -1;
#else
        Application.targetFrameRate = 120;
#endif
        Screen.sleepTimeout = SleepTimeout.NeverSleep;
    }
}
