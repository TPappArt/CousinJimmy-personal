using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// Takes the pictures for the wardrobe: a second Jimmy stands far below the bar, puts on one piece
/// after the other and is photographed, one picture in every frame.
/// </summary>
public class ClothesPhotos : MonoBehaviour
{
    private const int pixels = 192;
    private const float away = 6f, fromTheSide = 24f, fromAbove = 6f; // metres, degrees

    // Where to look for a part, seen from the head, and half of the height of the picture.
    private static readonly Vector2[] frames =
    {
        new Vector2(0.42f, 0.62f), new Vector2(0.2f, 0.42f), new Vector2(0.06f, 0.44f), new Vector2(-0.62f, 0.78f), new Vector2(-1.62f, 0.82f), new Vector2(-2.28f, 0.42f)
    };

    private static readonly Vector2 wholeMan = new Vector2(-0.95f, 1.66f);

    private class Order
    {
        public Wardrobe.Piece[] Clothes;
        public Vector2 Frame;
        public RenderTexture Picture;
    }

    private readonly Dictionary<string, RenderTexture> pictures = new Dictionary<string, RenderTexture>();
    private readonly Queue<Order> orders = new Queue<Order>();
    private HumanItemsManagementHolder model;
    private Transform head;
    private Camera lens;

    public static ClothesPhotos Create()
    {
        ClothesPhotos photos = new GameObject("ClothesPhotos").AddComponent<ClothesPhotos>();
        photos.transform.position = Vector3.down * 200f;
        photos.Build();
        return photos;
    }

    private void Build()
    {
        // Asleep until everything is off him that would play along.
        GameObject cloakroom = new GameObject("Cloakroom");
        cloakroom.SetActive(false);
        GameObject jimmy = Instantiate(GameManager.Instance.RequestPlayerScript().gameObject, cloakroom.transform);
        DestroyImmediate(jimmy.GetComponent<PlayerScript>());

        foreach (Collider part in jimmy.GetComponentsInChildren<Collider>(true))
            part.enabled = false;

        model = jimmy.GetComponent<HumanItemsManagementHolder>();
        model.enabled = false;
        model.DropGuns();
        jimmy.transform.SetParent(transform, false);
        jimmy.transform.localPosition = Vector3.zero;
        jimmy.transform.localRotation = Quaternion.identity;
        Destroy(cloakroom);
        head = ModelLibrary.FindDeep(jimmy.transform, EnemyLook.Head);

        lens = new GameObject("Lens").AddComponent<Camera>();
        lens.transform.SetParent(transform, false);
        lens.clearFlags = CameraClearFlags.SolidColor;
        lens.backgroundColor = new Color(0.95f, 0.89f, 0.76f);
        lens.orthographic = true;
        lens.nearClipPlane = 0.1f;
        lens.farClipPlane = 20f;
        lens.cullingMask = ~(1 << LayerMask.NameToLayer("UI"));
        lens.enabled = false;
    }

    /// <summary>One piece on him, with the rest of what he wears.</summary>
    public Texture Of(Wardrobe.Piece piece)
    {
        Wardrobe.Piece[] clothes = Wardrobe.Mix;
        clothes[(int)piece.Part] = piece;

        // Nothing should hide what it is about.
        if (piece.Part == Wardrobe.Part.Eyes || piece.Part == Wardrobe.Part.Beard)
            clothes[(int)Wardrobe.Part.Hat] = Wardrobe.Plain(Wardrobe.Part.Hat);

        if (piece.Part == Wardrobe.Part.Hat || piece.Part == Wardrobe.Part.Eyes)
            clothes[(int)Wardrobe.Part.Beard] = Wardrobe.Plain(Wardrobe.Part.Beard);

        return Take(piece.Id, clothes, frames[(int)piece.Part]);
    }

    public Texture Of(int outfit)
    {
        return Take("outfit" + outfit, Wardrobe.Of(outfit), wholeMan);
    }

    /// <summary>His own mix has changed.</summary>
    public void Forget(int outfit)
    {
        RenderTexture old;

        if (!pictures.TryGetValue("outfit" + outfit, out old))
            return;

        pictures.Remove("outfit" + outfit);
        Destroy(old);
    }

    private Texture Take(string key, Wardrobe.Piece[] clothes, Vector2 frame)
    {
        RenderTexture picture;

        if (pictures.TryGetValue(key, out picture))
            return picture;

        picture = new RenderTexture(pixels, pixels, 16) { antiAliasing = 1 };
        pictures[key] = picture;
        orders.Enqueue(new Order { Clothes = clothes, Frame = frame, Picture = picture });
        return picture;
    }

    // The camera takes it at the end of this frame.
    private void Update()
    {
        while (orders.Count > 0 && orders.Peek().Picture == null)
            orders.Dequeue();

        lens.enabled = orders.Count > 0;

        if (orders.Count == 0)
            return;

        Order order = orders.Dequeue();
        model.ShowPieces(order.Clothes);
        lens.targetTexture = order.Picture;
        lens.orthographicSize = order.Frame.y;
        Quaternion turn = Quaternion.Euler(fromAbove, 180f + fromTheSide, 0f);
        Vector3 middle = new Vector3(transform.position.x, head.position.y + order.Frame.x, transform.position.z);
        lens.transform.SetPositionAndRotation(middle - turn * Vector3.forward * away, turn);
    }

    private void OnDestroy()
    {
        foreach (RenderTexture picture in pictures.Values)
        {
            if (picture != null)
                Destroy(picture);
        }
    }
}
