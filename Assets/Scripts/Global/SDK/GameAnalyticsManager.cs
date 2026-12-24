using UnityEngine;
using GameAnalyticsSDK;

public class GameAnalyticsManager : MonoBehaviour
{
    public static GameAnalyticsManager Instance;

    private void Awake()
    {
        Instance = this;
    }

    private void Start()
    {
#if !UNITY_WEBGL
        // The free browser build sends no analytics.
        GameAnalytics.Initialize();
#endif
    }

    public void LogLevelEvent(GAProgressionStatus status, int levelIndex)
    {
        //switch(status)
        //{
        //    case GAProgressionStatus.Start:
        //        break;
        //    case GAProgressionStatus.Fail:
        //        break;
        //    case GAProgressionStatus.Complete:
        //        break;
        //}

#if !UNITY_WEBGL
        GameAnalytics.NewProgressionEvent(status, "Level_0" + levelIndex.ToString());
#endif
    }
}
