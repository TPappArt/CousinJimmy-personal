using System.Collections;
#if UNITY_WEBGL && !UNITY_EDITOR
using System.Runtime.InteropServices;
#endif

/// <summary>
/// The comic trailers of the web page, which lie over the game while they play. Their panels
/// are in Assets/WebGLTemplates/CousinJimmy/comic.js. Other builds go without them.
/// </summary>
public static class Comic
{
#if UNITY_WEBGL && !UNITY_EDITOR
    [DllImport("__Internal")] private static extern void ComicPrepare(string name);
    [DllImport("__Internal")] private static extern void ComicPlay(string name);
    [DllImport("__Internal")] private static extern int ComicIsDone();
#else
    private static void ComicPrepare(string name) { }
    private static void ComicPlay(string name) { }
    private static int ComicIsDone() { return 1; }
#endif

    /// <summary>Loads the pictures of a comic that comes up soon. Null does nothing.</summary>
    public static void Prepare(string name)
    {
        if (name != null)
            ComicPrepare(name);
    }

    /// <summary>Plays a comic and waits until it is over. Null does nothing.</summary>
    public static IEnumerator Play(string name)
    {
        if (name == null)
            yield break;

        ComicPlay(name);

        while (ComicIsDone() == 0)
            yield return null;
    }
}
