using System.Collections.Generic;
using System.Globalization;
using UnityEngine;

/// <summary>
/// Builds what Jimmy looks at from a roof: a yard with houses round it, a landmark at the back and
/// the things that a contract needs. White like all levels, only what a bullet does something to
/// has a colour. The yard goes from -13 to 13 and, away from him, from 0 to 24.
/// </summary>
public class SniperPlace
{
    public const float RoofHeight = 12.5f, EyeHeight = 15.1f, EyeAt = -41.5f;
    private const float width = 28f, depth = 26f, back = 25f;

    /// <summary>Cars come and go along here.</summary>
    public const float RoadAt = 1.6f;

    private static readonly Vector3 farAway = new Vector3(0f, 0f, 400f); // from the bar

    public Transform Yard { get; private set; }
    public Vector3 JimmyStands { get { return Yard.TransformPoint(0f, RoofHeight, EyeAt - 1.2f); } }

    private Transform bell;
    private float bellSwings;

    public static SniperPlace Build(SniperCatalog.Contract contract)
    {
        SniperPlace place = new SniperPlace { Yard = new GameObject("Sniper job " + contract.Name).transform };
        place.Yard.position = farAway;
        place.Ground();
        place.Landmark(contract.Place);

        foreach (string piece in contract.Things.Split(';'))
        {
            string[] word = piece.Trim().Split(' ');

            if (word.Length > 2)
                place.Thing(word[0], At(word, 1));
        }

        return place;
    }

    public static Vector3 At(string[] word, int first)
    {
        return new Vector3(Number(word[first]), 0f, Number(word[first + 1]));
    }

    public static float Number(string text)
    {
        return float.Parse(text, CultureInfo.InvariantCulture);
    }

    private void Ground()
    {
        JobBuilder.Block(Yard, new Vector3(0f, -1f, depth / 2f - 1f), new Vector3(width, 1f, depth + 6f), true);

        // The street between the roof and the yard, a good deal lower.
        JobBuilder.Block(Yard, new Vector3(0f, -4f, -12f), new Vector3(90f, 1f, 90f), true);
        JobBuilder.Block(Yard, new Vector3(0f, -1f, RoadAt), new Vector3(96f, 1f, 5f), true);
        Roof();

        for (int side = -1; side <= 1; side += 2)
        {
            for (int i = 0; i < 4; ++i)
            {
                float high = 7f + (i * 5 + side + 1) % 7;

                // The first gap is for the road.
                if (i > 0)
                    House(new Vector3(side * 18.5f, -3f, 1.4f + i * 7.6f), new Vector3(7f, high + 3f, 7f), side);

                House(new Vector3(side * (13f + i * 3f), -3f, -8f - i * 8f), new Vector3(8f, 3f + (i * 3 + side + 1) % 4 * 1.6f, 6.5f), side);
            }
        }
    }

    // Windows in relief on the two sides that he sees.
    private void House(Vector3 at, Vector3 size, int side)
    {
        JobBuilder.Block(Yard, at, size, true);
        JobBuilder.Block(Yard, at + Vector3.up * size.y, new Vector3(size.x + 0.4f, 0.35f, size.z + 0.4f), false);

        for (float y = 4.4f; y < size.y - 1.4f; y += 2.6f)
        {
            for (int i = -1; i <= 1; ++i)
            {
                JobBuilder.Block(Yard, at + new Vector3(-side * size.x / 2f, y, i * 2f), new Vector3(0.25f, 1.3f, 0.9f), false);
                JobBuilder.Block(Yard, at + new Vector3(i * 2f, y, -size.z / 2f), new Vector3(0.9f, 1.3f, 0.25f), false);
            }
        }
    }

    // Where Jimmy lies, with a low wall to put the rifle on.
    private void Roof()
    {
        const float wide = 9f, deep = 9f;
        float middle = EyeAt - 2.6f;
        JobBuilder.Block(Yard, new Vector3(0f, -3f, middle), new Vector3(wide, RoofHeight + 3f, deep), true);

        for (int side = -1; side <= 1; side += 2)
        {
            JobBuilder.Block(Yard, new Vector3(side * (wide / 2f - 0.2f), RoofHeight, middle), new Vector3(0.4f, 1f, deep), false);
            JobBuilder.Block(Yard, new Vector3(side * 2.9f, RoofHeight, middle + deep / 2f - 0.2f), new Vector3(3.2f, 1f, 0.4f), false);
        }

        ModelLibrary.Prop("water_tower", Yard).transform.localPosition = new Vector3(-6.8f, 6f, middle - 9f);
        JobBuilder.Block(Yard, new Vector3(-7f, -3f, middle - 9f), new Vector3(8f, 9f, 8f), false);
    }

    private void Landmark(string name)
    {
        switch (name)
        {
            case "docks":
                Prop("liner", 9f, back + 9f, 24f);
                Prop("container", -9.5f, back - 1f, 90f);
                Prop("container", -4f, back - 1.6f, 90f);
                Prop("container", -7f, back - 1.4f, 90f, 2.6f);
                JobBuilder.Block(Yard, new Vector3(0f, -3f, back + 12f), new Vector3(60f, 2f, 22f), false);
                break;
            case "rails":
                for (int i = -1; i <= 1; ++i)
                    Prop("boxcar", i * 9.4f, back, 90f);

                Prop("water_tower", 9f, back + 6f, 0f);
                Wall(back + 11f, 9f);
                break;
            case "fair":
                Prop("ferris_stand", -3f, back + 6f, 0f);
                Spin.Add(Prop("ferris_wheel", -3f, back + 6f, 0f, 7.4f), Vector3.forward * 14f);
                Prop("stall", 9f, back - 1f, -160f);
                Prop("stall", -11f, back - 1f, 160f);
                Wall(back + 13f, 5f);
                break;
            case "bell":
                BellTower();
                break;
            case "hangar":
                Prop("hangar", 0f, back, 0f);
                Prop("biplane", -7.5f, back - 3.4f, 28f).transform.localScale = Vector3.one * 0.8f;
                Wall(back + 14f, 8f);
                break;
            default:
                Prop(name + "_front", 0f, back - 1f, 0f);
                Wall(back + 7f, 13f);
                break;
        }
    }

    // Nobody shoots or looks past the end.
    private void Wall(float z, float height)
    {
        JobBuilder.Block(Yard, new Vector3(0f, -3f, z), new Vector3(44f, height + 3f, 3f), true);
    }

    private void BellTower()
    {
        const float half = 2.6f, open = 11f;
        JobBuilder.Block(Yard, new Vector3(0f, 0f, back + 3f), new Vector3(half * 2f, open, half * 2f), true);
        JobBuilder.Block(Yard, new Vector3(0f, 0f, back + 8f), new Vector3(15f, 8f, 9f), true);

        for (int x = -1; x <= 1; x += 2)
        {
            JobBuilder.Block(Yard, new Vector3(x * 1.3f, 0f, back + 0.3f), new Vector3(0.4f, 3.6f, 0.4f), false);

            for (int z = -1; z <= 1; z += 2)
                JobBuilder.Block(Yard, new Vector3(x * 2.2f, open, back + 3f + z * 2.2f), new Vector3(0.7f, 4f, 0.7f), false);
        }

        JobBuilder.Block(Yard, new Vector3(0f, 3.6f, back + 0.3f), new Vector3(3.4f, 0.5f, 0.6f), false);
        JobBuilder.Block(Yard, new Vector3(0f, open + 4f, back + 3f), new Vector3(6f, 0.6f, 6f), false);
        GameObject top = ModelLibrary.Prop("tower_roof", Yard);
        top.transform.localPosition = new Vector3(0f, open + 4.6f, back + 3f);
        bell = ModelLibrary.Prop("church_bell", Yard).transform;
        bell.localPosition = new Vector3(0f, open + 3.9f, back + 3f);
        Wall(back + 15f, 6f);
    }

    /// <summary>Call it every frame while the bell should ring, and with false otherwise.</summary>
    public void Ring(bool isRinging)
    {
        if (bell == null)
            return;

        bellSwings = Mathf.MoveTowards(bellSwings, isRinging ? 1f : 0f, Time.deltaTime * 1.5f);
        bell.localRotation = Quaternion.Euler(0f, 0f, Mathf.Sin(Time.time * 5f) * 38f * bellSwings);
    }

    /// <summary>One rocket over the houses.</summary>
    public void Firework()
    {
        Color32[] colors = { new Color32(255, 92, 92, 255), new Color32(255, 205, 80, 255), new Color32(110, 200, 255, 255), new Color32(140, 235, 140, 255) };
        Vector3 at = new Vector3(Random.Range(-13f, 13f), Random.Range(12f, 21f), back + 9f);
        Color32 color = colors[Random.Range(0, colors.Length)];

        for (int i = 0; i < 22; ++i)
        {
            GameObject spark = ModelLibrary.Box(Yard, at, Vector3.one * 0.42f, Color.white, false);
            spark.GetComponent<MeshRenderer>().sharedMaterial = ModelLibrary.Glow(color);
            spark.AddComponent<Spark>().Way = Random.onUnitSphere * Random.Range(6f, 9f);
        }

        SoundManager.Instance.PlaySound(SoundManager.SoundType.PistolSound);
    }

    private class Spark : MonoBehaviour
    {
        private const float lasts = 1.3f; // seconds

        public Vector3 Way;
        private float age;

        private void Update()
        {
            age += Time.deltaTime;
            Way += (Vector3.down * 5f - Way * 1.6f) * Time.deltaTime;
            transform.localPosition += Way * Time.deltaTime;
            transform.localScale = Vector3.one * 0.42f * (1f - age / lasts);

            if (age >= lasts)
                Destroy(gameObject);
        }
    }

    private void Thing(string kind, Vector3 at)
    {
        if (kind == "K")
            ShootTarget.Create("powder_keg", Yard, at, new Vector3(0.9f, 1.2f, 0.9f), ShootTarget.Kind.Keg, Blueprints.ForKeg).transform.localScale = Vector3.one * 1.15f;
        else
            Cover(at);
    }

    /// <summary>Crates to hide beside. They stay whole and white.</summary>
    public void Cover(Vector3 at)
    {
        GameObject crates = ModelLibrary.Prop("cover_crates", Yard);
        crates.transform.localPosition = at;
        BoxCollider box = crates.AddComponent<BoxCollider>();
        Bounds bounds = crates.GetComponent<MeshFilter>().sharedMesh.bounds;
        box.center = bounds.center;
        box.size = bounds.size;
    }

    /// <summary>A shed with a flat roof for somebody to stand on.</summary>
    public void Shed(Vector3 at, float height)
    {
        JobBuilder.Block(Yard, at, new Vector3(3.4f, height, 3f), true);
        JobBuilder.Block(Yard, at + new Vector3(0f, height, -1.4f), new Vector3(3.7f, 0.35f, 0.3f), false);
        JobBuilder.Block(Yard, at + new Vector3(0f, 0f, -1.55f), new Vector3(1.2f, 2.3f, 0.2f), false);
    }

    /// <summary>A post, and the rope that ties somebody to it. Shoot the rope.</summary>
    public ShootTarget Post(Vector3 at, out Vector3 standsAt)
    {
        const float away = 1.5f, height = 1.75f; // metres
        standsAt = at + Vector3.right * away;
        JobBuilder.Block(Yard, at, new Vector3(0.4f, 3.6f, 0.4f), true);
        JobBuilder.Block(Yard, at + Vector3.up * 3.6f, new Vector3(0.7f, 0.25f, 0.7f), false);
        GameObject rope = ModelLibrary.Prop("tied_rope", Yard);
        rope.transform.localPosition = at + new Vector3(0f, height, 0f);
        ShootTarget target = ShootTarget.Create(rope, points);
        rope.GetComponent<BoxCollider>().size += new Vector3(-0.3f, 0.35f, 0.4f);
        return target;
    }

    private const int points = 10;

    private GameObject Prop(string name, float x, float z, float turn, float y = 0f)
    {
        GameObject prop = ModelLibrary.Prop(name, Yard);
        prop.transform.localPosition = new Vector3(x, y, z);
        prop.transform.localRotation = Quaternion.Euler(0f, turn, 0f);
        return prop;
    }

    /// <summary>Somebody new, at the edge of the yard or wherever.</summary>
    public SniperActor Person(bool isEnemy, Vector3 at, string look = "")
    {
        GameObject person = Object.Instantiate(Resources.Load<GameObject>(isEnemy ? "Pieces/Enemy" : "Pieces/Friendly"), Yard);
        person.transform.localPosition = at;
        person.transform.localRotation = Quaternion.Euler(0f, 180f, 0f);

        foreach (string model in look.Split(' '))
        {
            if (model.Length > 0)
                EnemyLook.Wear(person.transform, model, EnemyLook.Head, model.StartsWith("h"));
        }

        if (look.Length > 0)
            dressed.Add(person.transform);

        return SniperActor.Add(person);
    }

    private readonly List<Transform> dressed = new List<Transform>();

    /// <summary>
    /// Everybody gets clothes by chance in his first frame. Whoever has to be known by his face
    /// loses what hides it. Call it after that.
    /// </summary>
    public void Tidy()
    {
        foreach (Transform person in dressed)
        {
            foreach (string name in new[] { "Hat_01", "Hat_02", "Hat_03", "Hair", "Glasses", "Beard1", "Beard2", "Mustach" })
            {
                Transform piece = person == null ? null : ModelLibrary.FindDeep(person, name);

                if (piece != null)
                    piece.gameObject.SetActive(false);
            }
        }

        dressed.Clear();
    }

    /// <summary>A car on the road, with its nose to the right or to the left.</summary>
    public Transform Car(float x, bool toTheRight)
    {
        return Prop("car", x, RoadAt, toTheRight ? 90f : -90f).transform;
    }
}
