using System.Collections.Generic;
using System.Globalization;
using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// Builds the levels that have no prefab, out of the rooms in JobCatalog. They are shaped like
/// the original ones: white platforms with a fight on each, in another direction every time, and
/// white bridges between them. Only the pieces that matter have a colour.
/// </summary>
public static class JobBuilder
{
    internal const float Ground = -0.5f;
    private const float front = -4.2f; // where a step starts, seen from where Jimmy stops
    private const float gap = 9f, bridgeWidth = 6.46f;
    private const float walkSpeed = 5.5f, lookAhead = 2.5f;         // metres
    private const float offCamera = 6.3f, screenAt = 5.6f, wallAt = 5.62f, behindWall = 6.6f; // where the ones wait who run in later

    private static readonly Vector3 root = new Vector3(-50.16f, 1f, 8.76f);

    // How much every step turns away from straight on, in degrees.
    private static readonly float[][] turns =
    {
        new[] { 0f, 38f, -8f, 30f, -16f, 24f, -20f },
        new[] { 0f, -42f, 4f, -34f, 12f, -26f, 18f },
        new[] { 0f, 30f, 60f, 18f, -24f, 14f, 48f },
        new[] { 0f, -34f, -60f, -16f, 26f, -12f, -44f },
        new[] { 0f, 44f, 2f, -38f, 4f, 40f, 0f },
        new[] { 0f, -28f, 20f, 56f, 14f, -26f, 16f }
    };

    private static Material white;

    private class Room
    {
        public readonly List<EnemyScript> Enemies = new List<EnemyScript>();
        public readonly List<FriendlyScript> Friends = new List<FriendlyScript>();
        public readonly List<ShootTarget> Stash = new List<ShootTarget>();
        public int WaitLeft, WaitRight;
        public bool IsInside;
        public float RoadSide; // -1 or 1 when a car needs the room behind the fight there
    }

    public static GameObject Build(int index)
    {
        JobCatalog.Job job = JobCatalog.All[index];
        JobCatalog.Chapter chapter = JobCatalog.ChapterOf(index);
        GameObject level = new GameObject("Job " + job.Name);
        level.transform.position = root;
        PickWhite(job.Type == JobType.Blackout);

        Transform phase = Child(level.transform, "Phase", Vector3.zero, 0f);
        Bridge(phase, new Vector3(-0.28f, 0f, -38f), new Vector3(-0.28f, 0f, -7f), 0f);

        List<Vector3> path = new List<Vector3>();
        LevelPhaseScript.Cluster[] clusters = new LevelPhaseScript.Cluster[job.Rooms.Length];
        float[] heading = turns[index % turns.Length];
        Vector3 at = new Vector3(-0.28f, 0f, -7f - front);
        Transform step = null;
        float back = 0f;

        for (int i = 0; i < job.Rooms.Length; ++i)
        {
            if (step != null)
            {
                Vector3 from = Local(phase, step, 0f, back);
                float middle = (heading[i - 1] + heading[i]) / 2f;
                Vector3 to = from + Quaternion.Euler(0f, middle, 0f) * Vector3.forward * gap;
                Bridge(phase, from, to, 2.2f);
                path.Add((from + to) / 2f);
                at = to - Quaternion.Euler(0f, heading[i], 0f) * Vector3.forward * front;
            }

            string plan = job.Rooms[i];
            Places.Place place = Places.Of(ref plan);
            back = place.Back;
            step = Child(phase, "Step " + (i + 1), at, heading[i]);
            Slab(step, new Vector3(0f, -1f, (front + back) / 2f), new Vector3(place.Width, 1f, back - front));
            Room room = Furnish(step, plan, job, place);
            float side = i % 2 == 0 ? -1f : 1f;

            if (place.Build == null)
                Decorate(step, chapter, index + i, room);
            else
                place.Build(step, room.RoadSide != 0f ? -room.RoadSide : side, i + 1 < job.Rooms.Length && heading[i + 1] < heading[i] ? -1f : 1f);

            Trigger(step);
            clusters[i] = new LevelPhaseScript.Cluster(room.Enemies.ToArray(), room.Friends.ToArray(), room.Stash.ToArray(), step.GetComponentsInChildren<DriveIn>());

            // Straight on at first, so that he faces the fight.
            path.Add(Local(phase, step, 0f, front + 1f));
            path.Add(at);

            foreach (Vector2 point in place.Path)
                path.Add(Local(phase, step, side * point.x, point.y));
        }

        float length = 0f;

        for (int i = 1; i < path.Count; ++i)
            length += Vector3.Distance(path[i - 1], path[i]);

        Vector3[] enter = { new Vector3(-0.28f, 0f, -33.8f), new Vector3(-0.28f, 0f, -7.9f) };
        LevelPhaseScript script = phase.gameObject.AddComponent<LevelPhaseScript>();
        script.Setup(ToWorld(level.transform, enter), ToWorld(level.transform, path.ToArray()), length / walkSpeed, lookAhead / length, clusters);

        Transform finish = Child(level.transform, "LevelEnd", Local(level.transform, step, 0f, back + 36f), heading[job.Rooms.Length - 1]);
        Slab(finish, new Vector3(0f, -1f, 0.8f), new Vector3(15f, 1f, 19f));
        Bridge(finish, new Vector3(0f, 0f, -36f), new Vector3(0f, 0f, -8f), 1f);
        Decorate(finish, chapter, index + 1, null);

        Vector3[] leave = { new Vector3(0f, 0f, -23.4f), new Vector3(0f, 0f, -7.9f), new Vector3(0f, 0f, 1f) };
        LevelEndScript endScript = finish.gameObject.AddComponent<LevelEndScript>();
        endScript.Setup(ToWorld(finish, leave));

        level.AddComponent<LevelInfoScript>().Setup(new[] { script }, endScript);
        return level;
    }

    // The white of the original levels. It shines a little by itself, which would spoil a blackout.
    private static void PickWhite(bool dark)
    {
        white = dark ? ModelLibrary.Paint(ModelLibrary.ParseColor("#C4CAD6"))
            : Resources.Load<GameObject>("Pieces/Tree_1").GetComponent<MeshRenderer>().sharedMaterial;
    }

    /// <summary>Sky, fog and light of a chapter. A blackout leaves only a little of each.</summary>
    public static void SetMood(int index)
    {
        bool dark = JobCatalog.All[index].Type == JobType.Blackout;
        Color sky = dark ? new Color(0.055f, 0.06f, 0.13f) : (Color)ModelLibrary.ParseColor(JobCatalog.ChapterOf(index).Sky);

        CameraManager.Instance.MainCamera.backgroundColor = sky;
        RenderSettings.fogColor = sky;

        // The first chapter keeps the sky that the game always had.
        if (dark || index >= JobCatalog.JobsPerChapter)
            PaintSky(sky);

        if (!dark)
            return;

        RenderSettings.fogStartDistance = 9f;
        RenderSettings.fogEndDistance = 34f;
        RenderSettings.ambientSkyColor = new Color(0.22f, 0.24f, 0.38f);
        RenderSettings.ambientEquatorColor = new Color(0.13f, 0.14f, 0.24f);

        foreach (Light light in Object.FindObjectsOfType<Light>())
        {
            if (light.type == LightType.Directional)
            {
                light.intensity *= 0.35f;
                light.color = new Color(0.62f, 0.7f, 1f);
            }
        }
    }

    // From the colour of the fog at the horizon to a deeper one at the top.
    private static void PaintSky(Color horizon)
    {
        const int height = 64;
        Color top = Color.Lerp(horizon, new Color(0.16f, 0.1f, 0.3f), 0.55f);
        Texture2D texture = new Texture2D(1, height, TextureFormat.RGB24, false) { wrapMode = TextureWrapMode.Clamp };

        for (int y = 0; y < height; ++y)
            texture.SetPixel(0, y, Color.Lerp(horizon, top, Mathf.InverseLerp(0.6f, 1f, y / (height - 1f))));

        texture.Apply();
        Image background = GameObject.Find("GameBg").GetComponent<Image>();
        background.sprite = Sprite.Create(texture, new Rect(0f, 0f, 1f, height), Vector2.one * 0.5f);
        background.type = Image.Type.Simple;
        background.color = Color.white;
    }

    private static Room Furnish(Transform step, string plan, JobCatalog.Job job, Places.Place place)
    {
        Room room = new Room { IsInside = place.IsInside };

        foreach (string piece in plan.Split(';'))
        {
            string[] word = piece.Trim().Split(' ');
            string kind = word[0];
            Vector3 position = new Vector3(Number(word[1]), Ground, Number(word[2]));

            switch (kind[0])
            {
                case 'E':
                    if (kind.EndsWith("^"))
                        position.y = Tower(step, position);

                    room.Enemies.Add(WithToughness(Enemy(step, position, job), kind, false));
                    break;
                case 'D':
                    room.Enemies.Add(WithToughness(Enemy(step, position, job), kind.Length > 1 ? kind : "D2", true));
                    break;
                case 'A':
                    room.Enemies.Add(WithToughness(Enemy(step, position, job).ComeFrom(Aside(step, position, room), false), kind, false));
                    break;
                case 'R':
                    room.Enemies.Add(WithToughness(Enemy(step, position, job).ComeFrom(Aside(step, position, room), true), kind, false));
                    break;
                case 'T':
                case 'O':
                    room.Enemies.Add(WithToughness(Enemy(step, position, job).MakeThrower(kind[0] == 'O'), kind.Length > 1 ? kind : "T1", false));
                    break;
                case 'N':
                    room.Enemies.Add(Enemy(step, position, job).Toughen(2, true).Mark());
                    break;
                case 'W':
                    room.Enemies.Add(Enemy(step, position, job).GiveShield());
                    break;
                case 'M':
                    room.Enemies.Add(Enemy(step, position, job).Mark());
                    break;
                case 'B':
                    room.Enemies.Add(Enemy(step, position, job).MakeBoss(int.Parse(kind.Substring(2)), job.Name));
                    break;
                case 'F':
                    GameObject friend = Object.Instantiate(Resources.Load<GameObject>("Pieces/Friendly"), step);
                    Stand(friend.transform, position);
                    room.Friends.Add(friend.GetComponent<FriendlyScript>());
                    break;
                case 'K':
                    ShootTarget.Create("powder_keg", step, position, new Vector3(0.8f, 1.1f, 0.8f), ShootTarget.Kind.Keg, Blueprints.ForKeg);
                    break;
                case 'S':
                    room.Stash.Add(ShootTarget.Create("stash_crate", step, position, new Vector3(1f, 0.9f, 0.8f), ShootTarget.Kind.Crate, Blueprints.ForCrate));
                    break;
                case 'C':
                    GameObject crates = Whiten(ModelLibrary.Prop("cover_crates", step));
                    crates.transform.localPosition = position;
                    crates.transform.localScale = Vector3.one * 0.85f;
                    ShootTarget.Create(crates, 5);
                    break;
                case 'G':
                    GameObject bags = Whiten(ModelLibrary.Prop("sandbags", step));
                    bags.transform.localPosition = position;
                    BoxCollider box = bags.AddComponent<BoxCollider>();
                    box.size = new Vector3(2.2f, 0.9f, 0.5f);
                    box.center = Vector3.up * 0.45f;
                    break;
                case 'P':
                    Piece(step, "Paravan", position, 90f);
                    break;
                case 'L':
                    Crane(step, position);
                    break;
                case 'V':
                    Road(step, position, place.Width);
                    room.RoadSide = Mathf.Sign(position.x);
                    DriveIn car = DriveIn.Create(step, position);

                    if (kind.Length > 1)
                        Fill(car, step, kind[1] - '0', room, job);

                    break;
                case 'H':
                    ShootTarget.CreateLoad("chandelier", step, position, 4.4f, 8.8f);
                    break;
            }
        }

        return room;
    }

    // The men in a car. They come at once when nobody else is there, or else after the others.
    private static void Fill(DriveIn car, Transform step, int count, Room room, JobCatalog.Job job)
    {
        Vector2[] spots = { new Vector2(3.4f, 8.8f), new Vector2(-3.3f, 9.2f), new Vector2(1.9f, 9.8f), new Vector2(-1.2f, 10.4f) };
        EnemyScript[] men = new EnemyScript[count];

        for (int i = 0; i < count; ++i)
            men[i] = Enemy(step, new Vector3(room.RoadSide * spots[i].x, Ground, spots[i].y), job).Toughen(1);

        car.Load(men, room.Enemies.Count > 0);
        room.Enemies.AddRange(men);
    }

    // "E3" takes three shots. A plain "E" gets his toughness from the job, see LevelPhaseScript.
    private static EnemyScript WithToughness(EnemyScript enemy, string kind, bool dodges)
    {
        return kind.Length > 1 && char.IsDigit(kind[1]) ? enemy.Toughen(kind[1] - '0', dodges) : enemy;
    }

    private static EnemyScript Enemy(Transform step, Vector3 position, JobCatalog.Job job)
    {
        GameObject obj = Object.Instantiate(Resources.Load<GameObject>("Pieces/Enemy"), step);
        Stand(obj.transform, position);
        EnemyScript enemy = obj.GetComponent<EnemyScript>();
        enemy.Patience = job.Patience;
        return enemy;
    }

    // Everybody looks towards the way Jimmy comes from.
    private static void Stand(Transform person, Vector3 position)
    {
        person.localPosition = position;
        person.localRotation = Quaternion.Euler(0f, 180f, 0f);
    }

    // Where somebody waits before he runs in: behind a folding screen at the edge of the step.
    private static Vector3 Aside(Transform step, Vector3 standing, Room room)
    {
        bool left = Mathf.Abs(standing.x) > 1f ? standing.x < 0f : room.WaitLeft < room.WaitRight;
        int others = left ? room.WaitLeft++ : room.WaitRight++;
        float side = left ? -1f : 1f;

        if (room.IsInside)
        {
            if (others > 0)
                return new Vector3(side * behindWall, Ground, standing.z + others * 0.4f);

            KeepWhite(ModelLibrary.Prop("side_door", step)).transform.localPosition = new Vector3(side * wallAt, Ground, standing.z);
            step.GetChild(step.childCount - 1).localRotation = Quaternion.Euler(0f, -side * 90f, 0f);
            return new Vector3(side * behindWall, Ground, standing.z);
        }

        if (others == 0)
            Piece(step, "Paravan", new Vector3(side * screenAt, Ground, standing.z - 1f), 90f);

        return new Vector3(side * offCamera, Ground, standing.z + 0.6f + others * 1.3f);
    }

    // A block to stand on. Returns how high its roof is.
    private static float Tower(Transform step, Vector3 position)
    {
        const float height = 2.1f;
        Block(step, position, new Vector3(2.4f, height, 2f), true);
        Block(step, position + new Vector3(0f, 0f, -1.15f), new Vector3(2.7f, height + 0.35f, 0.3f), true);
        return position.y + height;
    }

    // A piano that hangs over somebody's head.
    private static void Crane(Transform step, Vector3 position)
    {
        const float hangs = 3.4f, top = 6.4f, arm = 2.5f;
        float side = position.x < 0f ? -1f : 1f;
        Vector3 post = position + Vector3.right * side * arm;
        Block(step, post, new Vector3(0.4f, top, 0.4f), false);
        Block(step, position + new Vector3(side * arm / 2f, top, 0f), new Vector3(arm + 1f, 0.35f, 0.35f), false);
        ShootTarget.CreateLoad("piano", step, position, hangs, top);
    }

    // The way for a car that comes from the side.
    private static void Road(Transform step, Vector3 position, float width)
    {
        float side = position.x < 0f ? -1f : 1f;
        Slab(step, new Vector3(side * (width / 2f + 9.5f), -1f, position.z), new Vector3(20f, 1f, 4.6f));
    }

    // Two pieces behind the fight and two at its sides. One of them has a colour.
    private static void Decorate(Transform step, JobCatalog.Chapter chapter, int seed, Room room)
    {
        float behind = room == null ? 6.4f : 13f, beside = room == null ? 0f : 4f;
        float focus = room != null && room.RoadSide != 0f ? -room.RoadSide : seed % 2 == 0 ? -1f : 1f;

        for (int side = -1; side <= 1; side += 2)
        {
            string plain = chapter.Plain[(seed * 2 + side + 1) % chapter.Plain.Length];
            string far = side == focus ? chapter.Focus[seed % chapter.Focus.Length] : "white " + plain;

            if (room == null || room.RoadSide != side)
                Piece(step, far, new Vector3(side * 5f, Ground, behind), IsLong(far) ? 90f : 180f + side * 20f);

            string near = "white " + chapter.Plain[(seed * 2 + side + 2) % chapter.Plain.Length];
            Piece(step, near, new Vector3(side * 7.1f, Ground, beside), IsLong(near) ? 0f : -side * 90f);
        }
    }

    private static bool IsLong(string name)
    {
        return name.EndsWith("Car_01") || name.EndsWith("car") || name.Contains("container") || name.EndsWith("boxcar") || name.EndsWith("rails");
    }

    // Names with a capital are pieces of the original levels, with their own colours. The others
    // come from ModelLibrary, and lose their colours when "white" stands before them.
    internal static void Piece(Transform step, string name, Vector3 position, float turn)
    {
        bool isWhite = name.StartsWith("white ");
        name = isWhite ? name.Substring(6) : name;

        if (name == "building")
        {
            Block(step, position + Vector3.right * Mathf.Sign(position.x) * 2.6f, new Vector3(4.4f, 6.5f + Mathf.Abs(position.z) % 3f, 5f), true);
            return;
        }

        if (char.IsUpper(name[0]))
        {
            GameObject prefab = Resources.Load<GameObject>("Pieces/" + name);
            GameObject piece = Object.Instantiate(prefab, step);
            piece.transform.localPosition = position + Vector3.up * (name.StartsWith("Tree") || name == "Lamp" ? prefab.transform.localPosition.y : 0f);
            piece.transform.localRotation = Quaternion.Euler(0f, turn, 0f) * (piece.GetComponent<MeshFilter>() != null ? prefab.transform.localRotation : Quaternion.identity);
            Centre(piece, step.TransformPoint(position));
            return;
        }

        GameObject prop = ModelLibrary.Prop(name, step);
        prop.transform.localPosition = position;
        prop.transform.localRotation = Quaternion.Euler(0f, turn, 0f);

        if (isWhite)
            Whiten(prop);

        int points = JobCatalog.WorthOf(name);

        if (points > 0)
            ShootTarget.Create(prop, points);
    }

    // The original models do not have their origin in the middle.
    private static void Centre(GameObject piece, Vector3 middle)
    {
        MeshRenderer[] parts = piece.GetComponentsInChildren<MeshRenderer>();
        Bounds bounds = parts[0].bounds;

        foreach (MeshRenderer part in parts)
            bounds.Encapsulate(part.bounds);

        Vector3 off = middle - bounds.center;
        off.y = 0f;
        piece.transform.position += off;
    }

    internal static GameObject Whiten(GameObject prop)
    {
        MeshRenderer renderer = prop.GetComponent<MeshRenderer>();
        Material[] materials = new Material[renderer.sharedMaterials.Length];

        for (int i = 0; i < materials.Length; ++i)
            materials[i] = white;

        renderer.sharedMaterials = materials;
        return prop;
    }

    /// <summary>What is painted white gets the white of the level, the rest keeps its colours.</summary>
    internal static GameObject KeepWhite(GameObject prop)
    {
        MeshRenderer renderer = prop.GetComponent<MeshRenderer>();
        Material[] materials = renderer.sharedMaterials;

        for (int i = 0; i < materials.Length; ++i)
        {
            if (materials[i] == ModelLibrary.Paint(Color.white))
                materials[i] = white;
        }

        renderer.sharedMaterials = materials;
        return prop;
    }

    internal static void Block(Transform parent, Vector3 position, Vector3 size, bool solid)
    {
        ModelLibrary.Box(parent, position, size, Color.white, solid).GetComponent<MeshRenderer>().sharedMaterial = white;
    }

    // Its top is half a metre over its centre, like all floors in the original levels.
    private static void Slab(Transform parent, Vector3 center, Vector3 size)
    {
        Block(parent, center - Vector3.up * size.y / 2f, size, true);
    }

    private static void Bridge(Transform parent, Vector3 from, Vector3 to, float overlap)
    {
        Vector3 way = to - from;
        Transform bridge = Child(parent, "Bridge", (from + to) / 2f, Quaternion.LookRotation(way).eulerAngles.y);
        Slab(bridge, new Vector3(0f, -1f, 0f), new Vector3(bridgeWidth, 1f, way.magnitude + overlap * 2f));
    }

    private static void Trigger(Transform step)
    {
        Transform trigger = Child(step, "ClusterEventTrigger", new Vector3(0f, 0.8f, 0f), 0f);
        BoxCollider box = trigger.gameObject.AddComponent<BoxCollider>();
        box.isTrigger = true;
        box.size = new Vector3(6f, 3f, 1.5f);
        trigger.gameObject.AddComponent<OnClusterEventTrigger>();
    }

    private static Transform Child(Transform parent, string name, Vector3 position, float turn)
    {
        Transform child = new GameObject(name).transform;
        child.SetParent(parent, false);
        child.localPosition = position;
        child.localRotation = Quaternion.Euler(0f, turn, 0f);
        return child;
    }

    // A place on a step, as its parent sees it.
    private static Vector3 Local(Transform parent, Transform step, float x, float z)
    {
        return parent.InverseTransformPoint(step.TransformPoint(new Vector3(x, 0f, z)));
    }

    // Jimmy walks half a metre above zero, like in the original levels.
    private static Vector3[] ToWorld(Transform from, Vector3[] points)
    {
        for (int i = 0; i < points.Length; ++i)
        {
            points[i] = from.TransformPoint(points[i]);
            points[i].y = 0.5f;
        }

        return points;
    }

    private static float Number(string text)
    {
        return float.Parse(text, CultureInfo.InvariantCulture);
    }
}
