using System.Collections;
using System.Collections.Generic;
using UnityEngine;
#if !UNITY_WEBGL
using Facebook.Unity;
#endif

public class FacebookManager : MonoBehaviour
{
    public static FacebookManager Instance;

    void Awake()
    {
        Instance = this;

#if !UNITY_WEBGL
        // The browser build has no Facebook app events, so the SDK is never started there.
        if (FB.IsInitialized)
        {
            FB.ActivateApp();
        }
        else
        {
            //Handle FB.Init
            FB.Init(() => {
                FB.ActivateApp();
            });
        }
#endif
    }

    //public void LogLevelStartEvent(int levelCount)
    //{
    //    var parameters = new Dictionary<string, object>();
    //    parameters["LevelCount"] = levelCount;

    //    FB.LogAppEvent("LevelStart", null, parameters);
    //}

    //public void LogLevelWonEvent(int levelCount)
    //{
    //    var parameters = new Dictionary<string, object>();
    //    parameters["LevelCount"] = levelCount;

    //    FB.LogAppEvent("LevelWon", null, parameters);
    //}

    //public void LogLevelFailedEvent(int levelCount)
    //{
    //    var parameters = new Dictionary<string, object>();
    //    parameters["LevelCount"] = levelCount;

    //    FB.LogAppEvent("LevelFailed", null, parameters);
    //}

    // Unity will call OnApplicationPause(false) when an app is resumed
    // from the background
    void OnApplicationPause(bool pauseStatus)
    {
#if !UNITY_WEBGL
        // Check the pauseStatus to see if we are in the foreground
        // or background
        if (!pauseStatus)
        {
            //app resume
            if (FB.IsInitialized)
            {
                FB.ActivateApp();
            }
            else
            {
                //Handle FB.Init
                FB.Init(() => {
                    FB.ActivateApp();
                });
            }
        }
#endif
    }
}
