using UnityEngine;

/// <summary>
/// Now and then a pigeon with somebody's savings flies over a fight. It does nobody any harm, and
/// it is worth a bullet only for who has the time.
/// </summary>
public class MoneyPigeon : MonoBehaviour
{
    public const int Cash = 50;

    private const float flightTime = 7f, wide = 8.5f; // seconds, metres to both sides
    private const float size = 1.5f;

    private Vector3 from, to;
    private float flown;
    private ShootTarget target;

    public static void Release()
    {
        Transform player = GameManager.Instance.RequestPlayerScript().transform;
        float side = Random.value < 0.5f ? -1f : 1f;
        Vector3 middle = player.position + player.forward * Random.Range(9f, 11.5f) + Vector3.up * Random.Range(3.9f, 4.7f);
        GameObject obj = ModelLibrary.Prop("pigeon", null);
        MoneyPigeon pigeon = obj.AddComponent<MoneyPigeon>();
        pigeon.target = ShootTarget.Create(obj, 0, ShootTarget.Kind.Pigeon);
        obj.GetComponent<BoxCollider>().size *= 1.25f;
        pigeon.from = middle - player.right * side * wide;
        pigeon.to = middle + player.right * side * wide;
        obj.transform.position = pigeon.from;

        // The model looks to its right.
        obj.transform.rotation = Quaternion.LookRotation(pigeon.to - pigeon.from) * Quaternion.Euler(0f, -90f, 0f);
    }

    private void Update()
    {
        flown += Mathf.Min(Time.unscaledDeltaTime, 0.05f) / flightTime;

        if (flown >= 1f || target.IsBroken)
        {
            Destroy(gameObject, target.IsBroken ? 0.1f : 0f);
            return;
        }

        float flap = Mathf.Sin(Time.unscaledTime * 16f);
        transform.position = Vector3.Lerp(from, to, flown) + Vector3.up * (Mathf.Sin(flown * 9f) * 0.35f + flap * 0.05f);
        transform.localScale = new Vector3(1f, 1f + flap * 0.13f, 1f - flap * 0.18f) * size;
    }
}
