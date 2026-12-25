using System.Collections.Generic;
using System.Globalization;
using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// Builds the levels that have no prefab, out of the rooms in JobCatalog. They are shaped like
/// the original ones: a platform with fights on it, and bridges to the bar and to the end.
/// </summary>
public static class JobBuilder
{
    private const float roomLength = 14f, width = 14f, ground = -0.5f;
    private const float start = -7f;        // where the bridge from the bar arrives
    private const float walkSpeed = 5.5f;
    private const float slowTime = 0.15f, bossTime = 0.08f;

    private static readonly Vector3 root = new Vector3(-50.16f, 1f, 8.76f);

    private class Room
    {
        public readonly List<EnemyScript> Enemies = new List<EnemyScript>();
        public readonly List<FriendlyScript> Friends = new List<FriendlyScript>();
        public readonly List<ShootTarget> Stash = new List<ShootTarget>();
        public bool HasBoss;
    }

    public static GameObject Build(int index)
    {
        JobCatalog.Job job = JobCatalog.All[index];
        JobCatalog.Chapter chapter = JobCatalog.ChapterOf(index);
        GameObject level = new GameObject("Job " + job.Name);
        level.transform.position = root;

        float end = start + 3f + job.Rooms.Length * roomLength + 4f;
        float exit = end + 37f;

        Transform phase = Child(level.transform, "Phase", Vector3.zero);
        Platform(phase, start, end, chapter);
        Bridge(phase, start, chapter);

        List<Vector3> path = new List<Vector3> { new Vector3(-0.28f, 0f, start + 0.4f) };
        LevelPhaseScript.Cluster[] clusters = new LevelPhaseScript.Cluster[job.Rooms.Length];

        for (int i = 0; i < job.Rooms.Length; ++i)
        {
            float z = start + 3f + i * roomLength;
            float side = i % 2 == 0 ? -0.8f : 0.8f;
            Room room = Furnish(phase, job.Rooms[i], z, job);

            clusters[i] = new LevelPhaseScript.Cluster(room.Enemies.ToArray(), room.Friends.ToArray(), room.Stash.ToArray(), room.HasBoss ? bossTime : slowTime);
            Trigger(phase, z);
            path.Add(new Vector3(side * 0.5f, 0f, z));
            path.Add(new Vector3(side, 0f, z + roomLength * 0.5f));
            Decorate(phase, chapter, z, i);
        }

        path.Add(new Vector3(0f, 0f, end - 1f));
        Vector3[] enter = { new Vector3(-0.28f, 0f, -33.8f), new Vector3(-0.28f, 0f, -7.9f) };
        LevelPhaseScript script = phase.gameObject.AddComponent<LevelPhaseScript>();
        script.Setup(ToWorld(enter), ToWorld(path.ToArray()), (end - start) / walkSpeed, clusters);

        Transform finish = Child(level.transform, "LevelEnd", Vector3.forward * exit);
        Platform(finish, -9f, 10.7f, chapter);
        Bridge(finish, -6.65f, chapter);
        Decorate(finish, chapter, -5f, 1);

        Vector3[] leave = { new Vector3(-0.28f, 0f, exit - 23.4f), new Vector3(-0.28f, 0f, exit - 7.9f), new Vector3(-0.28f, 0f, exit + 1f) };
        LevelEndScript endScript = finish.gameObject.AddComponent<LevelEndScript>();
        endScript.Setup(ToWorld(leave));

        level.AddComponent<LevelInfoScript>().Setup(new[] { script }, endScript);
        return level;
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

    private static Room Furnish(Transform parent, string plan, float z, JobCatalog.Job job)
    {
        Room room = new Room();

        foreach (string piece in plan.Split(';'))
        {
            string[] word = piece.Trim().Split(' ');
            string kind = word[0];
            Vector3 position = new Vector3(Number(word[1]), ground, z + Number(word[2]));

            switch (kind[0])
            {
                case 'E':
                    room.Enemies.Add(WithToughness(Enemy(parent, position, job), kind, false));
                    break;
                case 'D':
                    room.Enemies.Add(WithToughness(Enemy(parent, position, job), kind.Length > 1 ? kind : "D2", true));
                    break;
                case 'A':
                    room.Enemies.Add(WithToughness(Enemy(parent, position, job).Hide(), kind, false));
                    break;
                case 'N':
                    room.Enemies.Add(Enemy(parent, position, job).Toughen(2, true).Mark());
                    break;
                case 'M':
                    room.Enemies.Add(Enemy(parent, position, job).Mark());
                    break;
                case 'B':
                    room.Enemies.Add(Enemy(parent, position, job).MakeBoss(int.Parse(kind.Substring(2)), job.Name));
                    room.HasBoss = true;
                    break;
                case 'F':
                    GameObject friend = Object.Instantiate(Resources.Load<GameObject>("Pieces/Friendly"), parent);
                    Stand(friend.transform, position);
                    room.Friends.Add(friend.GetComponent<FriendlyScript>());
                    break;
                case 'K':
                    ShootTarget.Create("powder_keg", parent, position, new Vector3(0.8f, 1.1f, 0.8f), ShootTarget.Kind.Keg, Blueprints.ForKeg);
                    break;
                case 'S':
                    room.Stash.Add(ShootTarget.Create("stash_crate", parent, position, new Vector3(1f, 0.9f, 0.8f), ShootTarget.Kind.Crate, Blueprints.ForCrate));
                    break;
                case 'C':
                    Solid("cover_crates", parent, position, new Vector3(2f, 1f, 0.9f), 0f).transform.localScale = new Vector3(0.85f, 0.85f, 0.85f);
                    break;
                case 'G':
                    Solid("sandbags", parent, position, new Vector3(2.2f, 0.9f, 0.5f), 0f);
                    break;
            }
        }

        return room;
    }

    // "E3" takes three shots. A plain "E" gets his toughness from the job, see LevelPhaseScript.
    private static EnemyScript WithToughness(EnemyScript enemy, string kind, bool dodges)
    {
        return kind.Length > 1 ? enemy.Toughen(kind[1] - '0', dodges) : enemy;
    }

    private static EnemyScript Enemy(Transform parent, Vector3 position, JobCatalog.Job job)
    {
        GameObject obj = Object.Instantiate(Resources.Load<GameObject>("Pieces/Enemy"), parent);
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

    private static void Decorate(Transform parent, JobCatalog.Chapter chapter, float z, int room)
    {
        for (int side = -1; side <= 1; side += 2)
        {
            string name = chapter.Scenery[(room * 2 + (side + 1) / 2) % chapter.Scenery.Length];
            bool isLong = name.StartsWith("container") || name == "boxcar" || name == "rails" || name == "car";
            GameObject prop = ModelLibrary.Prop(name, parent);
            prop.transform.localPosition = new Vector3(side * 5.75f, ground, z + 4f);
            prop.transform.localRotation = Quaternion.Euler(0f, isLong ? 0f : -side * 90f, 0f);
            int points = JobCatalog.WorthOf(name);

            if (points > 0)
                ShootTarget.Create(prop, points);
        }
    }

    private static GameObject Solid(string model, Transform parent, Vector3 position, Vector3 size, float turn)
    {
        GameObject prop = ModelLibrary.Prop(model, parent);
        prop.transform.localPosition = position;
        prop.transform.localRotation = Quaternion.Euler(0f, turn, 0f);
        BoxCollider box = prop.AddComponent<BoxCollider>();
        box.size = size;
        box.center = Vector3.up * size.y / 2f;
        return prop;
    }

    private static void Platform(Transform parent, float from, float to, JobCatalog.Chapter chapter)
    {
        Slab(parent, new Vector3(-0.28f, -1f, (from + to) / 2f), new Vector3(width, 1f, to - from), chapter.Floor);

        // A trim along the edges, slightly lower than knee height.
        for (int side = -1; side <= 1; side += 2)
            Slab(parent, new Vector3(-0.28f + side * (width / 2f - 0.12f), -0.4f, (from + to) / 2f), new Vector3(0.24f, 0.2f, to - from), chapter.Trim);
    }

    private static void Bridge(Transform parent, float to, JobCatalog.Chapter chapter)
    {
        Slab(parent, new Vector3(-0.28f, -1.01f, to - 15.6f), new Vector3(6.46f, 1f, 31.2f), chapter.Trim);
    }

    private static void Slab(Transform parent, Vector3 center, Vector3 size, string color)
    {
        ModelLibrary.Box(parent, center - Vector3.up * size.y / 2f, size, ModelLibrary.ParseColor(color), true);
    }

    private static void Trigger(Transform parent, float z)
    {
        Transform trigger = Child(parent, "ClusterEventTrigger", new Vector3(0f, 0.8f, z));
        BoxCollider box = trigger.gameObject.AddComponent<BoxCollider>();
        box.isTrigger = true;
        box.size = new Vector3(6f, 3f, 1.5f);
        trigger.gameObject.AddComponent<OnClusterEventTrigger>();
    }

    private static Transform Child(Transform parent, string name, Vector3 position)
    {
        Transform child = new GameObject(name).transform;
        child.SetParent(parent, false);
        child.localPosition = position;
        return child;
    }

    // Jimmy walks half a metre above zero, like in the original levels.
    private static Vector3[] ToWorld(Vector3[] points)
    {
        for (int i = 0; i < points.Length; ++i)
        {
            points[i] += root;
            points[i].y = 0.5f;
        }

        return points;
    }

    private static float Number(string text)
    {
        return float.Parse(text, CultureInfo.InvariantCulture);
    }
}
