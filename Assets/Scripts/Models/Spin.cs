using UnityEngine;

/// <summary>Turns something for ever, in real time: a disco ball, a ferris wheel.</summary>
public class Spin : MonoBehaviour
{
    private Vector3 speed;

    /// <param name="degrees">A second, around its own axes.</param>
    public static void Add(GameObject thing, Vector3 degrees)
    {
        thing.AddComponent<Spin>().speed = degrees;
    }

    private void Update()
    {
        transform.Rotate(speed * Mathf.Min(Time.unscaledDeltaTime, 0.1f), Space.Self);
    }
}
