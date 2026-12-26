using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// The steps that are more than a platform: a park with a statue, the opera, a station. A room
/// in JobCatalog starts with "@" and the name of its place. The big models are made by
/// Tools/Models/places.py, in white except for a few pieces.
/// </summary>
public class Places
{
    public class Place
    {
        public float Back = 14.5f, Width = 16.8f; // see JobBuilder
        public bool IsInside;
        public Vector2[] Path;                    // from the fight to the end; x is mirrored at every other step
        public System.Action<Transform, float, float> Build; // the step, its lucky side, and the side that the way turns to
    }

    public static readonly Place Plain = new Place { Path = new[] { new Vector2(0f, 3f), new Vector2(0.8f, 6.5f), new Vector2(0.5f, 10f), new Vector2(0f, 13.5f) } };

    private static readonly Vector2[] straight = { new Vector2(0f, 3f), new Vector2(0.4f, 7f), new Vector2(0.3f, 11f), new Vector2(0f, 16f) };

    private static readonly Dictionary<string, Place> all = new Dictionary<string, Place>
    {
        // Round the statue, which stands in the way.
        { "park", new Place { Back = 21f, Width = 19f, Build = Park, Path = new[] { new Vector2(0f, 3f), new Vector2(0.8f, 6.5f), new Vector2(3.7f, 10.6f), new Vector2(4.4f, 14f), new Vector2(3.2f, 17.4f), new Vector2(0f, 20f) } } },
        { "street", new Place { Back = 18f, Build = Street, Path = straight } },
        { "opera", new Place { Back = 17f, Build = (step, side, turn) => Front(step, "opera_front"), Path = straight } },
        { "casino", new Place { Back = 17f, Build = (step, side, turn) => Front(step, "casino_front"), Path = straight } },
        { "hall", new Place { Back = 20.3f, Width = 11.8f, IsInside = true, Build = (step, side, turn) => Put(step, "opera_hall", 0f, 0f), Path = straight } },
        { "mansion", new Place { Back = 20.3f, Width = 11.8f, IsInside = true, Build = (step, side, turn) => Put(step, "mansion_hall", 0f, 0f), Path = straight } },
        { "station", new Place { Back = 20.3f, Width = 12.2f, IsInside = true, Build = (step, side, turn) => Put(step, "station_hall", 0f, 0f), Path = straight } },
        { "circus", Hall("circus_hall") },
        { "museum", Hall("museum_hall") },
        { "church", Hall("church_hall") },
        { "bowling", Hall("bowling_hall") },
        { "bank", Hall("bank_hall") },
        { "brewery", Hall("brewery_hall") },
        { "greenhouse", Hall("green_hall") },
        { "cinema", new Place { Back = 17f, Build = (step, side, turn) => Front(step, "cinema_front"), Path = straight } },
        { "airfield", new Place { Back = 21f, Width = 19f, Build = Airfield, Path = straight } },
        { "fair", new Place { Back = 17f, Build = Fair, Path = straight } },
        { "docks", new Place { Build = Docks, Path = Plain.Path } },
        { "roof", new Place { Build = Roof, Path = Plain.Path } }
    };

    private static Place Hall(string model)
    {
        return new Place { Back = 20.3f, Width = 11.8f, IsInside = true, Build = (step, side, turn) => Put(step, model, 0f, 0f), Path = straight };
    }

    /// <summary>Takes the name of the place off the plan of a room.</summary>
    public static Place Of(ref string plan)
    {
        if (plan[0] != '@')
            return Plain;

        int end = plan.IndexOf(' ');
        Place place = all[plan.Substring(1, end - 1)];
        plan = plan.Substring(end + 1);
        return place;
    }

    private static GameObject Put(Transform step, string model, float x, float z, float turn = 0f)
    {
        GameObject prop = JobBuilder.KeepWhite(ModelLibrary.Prop(model, step));
        prop.transform.localPosition = new Vector3(x, JobBuilder.Ground, z);
        prop.transform.localRotation = Quaternion.Euler(0f, turn, 0f);
        return prop;
    }

    private static void Park(Transform step, float side, float turn)
    {
        GameObject statue = Put(step, "statue", 0f, 14f);
        BoxCollider box = statue.AddComponent<BoxCollider>();
        box.size = new Vector3(2.6f, 8f, 2.6f);
        box.center = Vector3.up * 4f;

        for (int s = -1; s <= 1; s += 2)
        {
            JobBuilder.Piece(step, "white hedge", new Vector3(s * (s == side ? 8.8f : 6.6f), JobBuilder.Ground, 9f), -s * 90f);
            JobBuilder.Piece(step, "Tree_2", new Vector3(s * 8.2f, JobBuilder.Ground, 5f), 0f);

            // Jimmy goes round this side, and a tree there would hide him.
            if (s == side)
                continue;

            JobBuilder.Piece(step, "Bench", new Vector3(s * 6.2f, JobBuilder.Ground, 12.4f), s * 90f);
            JobBuilder.Piece(step, "Lamp", new Vector3(s * 6.2f, JobBuilder.Ground, 15f), 0f);
            JobBuilder.Piece(step, "Tree_1", new Vector3(s * 8.2f, JobBuilder.Ground, 17f), 0f);
            JobBuilder.Piece(step, "Tree_2", new Vector3(s * 5.4f, JobBuilder.Ground, 19.6f), 0f);
        }
    }

    // A road across the step, with houses on the other side of it.
    private static void Street(Transform step, float side, float turn)
    {
        const float middle = 11.6f, half = 2.5f;
        Color32 grey = new Color32(176, 183, 197, 255);
        GameObject road = ModelLibrary.Box(step, new Vector3(0f, JobBuilder.Ground - 0.02f, middle), new Vector3(16.8f, 0.05f, half * 2f), grey, false);
        road.name = "Road";

        for (int i = -4; i <= 4; ++i)
        {
            if (i != 0)
                JobBuilder.Block(step, new Vector3(i * 1.9f, JobBuilder.Ground, middle), new Vector3(1f, 0.05f, 0.16f), false);
        }

        // Where Jimmy crosses it.
        for (int i = -2; i <= 2; ++i)
            JobBuilder.Block(step, new Vector3(0f, JobBuilder.Ground + 0.01f, middle + i * 0.95f), new Vector3(2.6f, 0.05f, 0.5f), false);

        for (int s = -1; s <= 1; s += 2)
        {
            JobBuilder.Block(step, new Vector3(s * 5.6f, JobBuilder.Ground, 16.6f), new Vector3(5.2f, s == side ? 9f : 7f, 3.2f), true);
            JobBuilder.Block(step, new Vector3(s * 5.6f, JobBuilder.Ground + 2.6f, 14.7f), new Vector3(4.2f, 0.2f, 1.1f), false);
            JobBuilder.Piece(step, "Lamp", new Vector3(s * 5.4f, JobBuilder.Ground, 7.6f), 0f);
            JobBuilder.Piece(step, "white street_lamp", new Vector3(s * 7.4f, JobBuilder.Ground, 3f), 0f);

            for (int i = 0; i < 6; ++i)
                ModelLibrary.Box(step, new Vector3(s * 5.6f + (i % 3 - 1) * 1.5f, JobBuilder.Ground + 3.4f + i / 3 * 1.8f, 14.97f), new Vector3(0.8f, 1.1f, 0.08f), i == (s == side ? 1 : 5) ? new Color32(255, 200, 90, 255) : new Color32(196, 208, 226, 255), false);
        }

        // One shop has an awning in red, that is all the colour there is.
        ModelLibrary.Box(step, new Vector3(side * 5.6f, JobBuilder.Ground + 2.45f, 14.6f), new Vector3(4.4f, 0.16f, 1.4f), new Color32(194, 50, 58, 255), false);
        ModelLibrary.Box(step, new Vector3(side * 5.6f, JobBuilder.Ground, 14.98f), new Vector3(1.2f, 2.3f, 0.08f), new Color32(94, 55, 34, 255), false);
    }

    // Out through the hangar, past a plane that somebody will miss.
    private static void Airfield(Transform step, float side, float turn)
    {
        const int worth = 40; // points
        Put(step, "hangar", 0f, 15f);
        GameObject plane = Put(step, "biplane", -side * 6.2f, 11.6f, -side * 38f);
        plane.transform.localScale = Vector3.one * 0.72f;
        ShootTarget.Create(plane, worth);
        Put(step, "windsock", side * 7.8f, 9f, side < 0f ? 0f : 180f);

        for (int s = -1; s <= 1; s += 2)
        {
            for (int i = 0; i < 5; ++i)
                ModelLibrary.Box(step, new Vector3(s * 3.4f, JobBuilder.Ground, -2.4f + i * 3.6f), new Vector3(0.22f, 0.16f, 0.22f), new Color32(255, 200, 90, 255), false);
        }

        // The middle line of the runway.
        for (int i = 0; i < 6; ++i)
            ModelLibrary.Box(step, new Vector3(0f, JobBuilder.Ground - 0.02f, -2.6f + i * 3.2f), new Vector3(0.3f, 0.05f, 1.7f), new Color32(176, 183, 197, 255), false);
    }

    // The wheel stands where the way turns away from, and keeps turning.
    private static void Fair(Transform step, float side, float turn)
    {
        const int worth = 25; // points
        const float axle = 7.4f;
        Put(step, "ferris_stand", -turn * 6.6f, 23f);
        GameObject wheel = Put(step, "ferris_wheel", -turn * 6.6f, 23f);
        wheel.transform.localPosition += Vector3.up * axle;
        Spin.Add(wheel, Vector3.forward * 14f);
        JobBuilder.Block(step, new Vector3(-turn * 6.6f, JobBuilder.Ground - 1f, 23f), new Vector3(9f, 1f, 6f), false);

        for (int s = -1; s <= 1; s += 2)
        {
            GameObject stall = Put(step, "stall", s * 6.3f, 12.6f, -s * 28f);
            ShootTarget.Create(stall, worth);
            JobBuilder.Piece(step, "white street_lamp", new Vector3(s * 7.4f, JobBuilder.Ground, 4f), 0f);
        }

        // Flags across the way.
        Color32[] colors = { new Color32(201, 34, 47, 255), new Color32(242, 182, 50, 255), new Color32(63, 111, 181, 255) };

        for (int i = 0; i < 15; ++i)
        {
            float x = i - 7f;
            GameObject flag = ModelLibrary.Box(step, new Vector3(x, 4.6f + x * x * 0.03f, 15.4f), new Vector3(0.42f, 0.42f, 0.04f), colors[i % colors.Length], false);
            flag.transform.localRotation = Quaternion.Euler(0f, 0f, 45f);
        }

        for (int s = -1; s <= 1; s += 2)
            JobBuilder.Block(step, new Vector3(s * 7.5f, JobBuilder.Ground, 15.4f), new Vector3(0.2f, 7.1f, 0.2f), false);
    }

    private static void Front(Transform step, string model)
    {
        Put(step, model, 0f, 14.2f);

        for (int s = -1; s <= 1; s += 2)
        {
            JobBuilder.Piece(step, "Lamp", new Vector3(s * 5.8f, JobBuilder.Ground, 6.4f), 0f);
            JobBuilder.Piece(step, "Tree_2", new Vector3(s * 7.2f, JobBuilder.Ground, 9.6f), 0f);
        }
    }

    // The liner lies where the way turns away from.
    private static void Docks(Transform step, float side, float turn)
    {
        Put(step, "liner", -turn * 8.5f, 25f, -turn * 24f);

        for (int s = -1; s <= 1; s += 2)
        {
            for (int i = 0; i < 4; ++i)
                JobBuilder.Piece(step, "white dock_post", new Vector3(s * 7.8f, JobBuilder.Ground, 1f + i * 4f), 0f);
        }

        JobBuilder.Piece(step, "container_red", new Vector3(turn * 5.2f, JobBuilder.Ground, 13f), 90f);
        JobBuilder.Piece(step, "white barrel_stack", new Vector3(-6.6f, JobBuilder.Ground, 6f), 90f);
    }

    // High over the city.
    private static void Roof(Transform step, float side, float turn)
    {
        Put(step, "water_tower", side * 5f, 12.4f, 20f);
        JobBuilder.Block(step, new Vector3(0f, -16f, 5.15f), new Vector3(16f, 14.6f, 18f), false);

        for (int s = -1; s <= 1; s += 2)
        {
            JobBuilder.Block(step, new Vector3(s * 8.2f, JobBuilder.Ground, 5.15f), new Vector3(0.4f, 0.8f, 18.7f), true);
            JobBuilder.Block(step, new Vector3(s * 5.8f, JobBuilder.Ground, 14.3f), new Vector3(5.2f, 0.8f, 0.4f), true);
        }

        JobBuilder.Block(step, new Vector3(-side * 5.6f, JobBuilder.Ground, 12f), new Vector3(1.5f, 2.6f, 1.5f), true);
        JobBuilder.Block(step, new Vector3(-side * 5.6f, JobBuilder.Ground + 2.6f, 12f), new Vector3(1.8f, 0.25f, 1.8f), false);

        // The other roofs, all lower than this one.
        for (int i = 0; i < 9; ++i)
        {
            float x = -turn * (i * 5f - 6f);
            float top = -3f - i * 7 % 5;
            JobBuilder.Block(step, new Vector3(x, top - 16f, 27f + i * 11 % 9), new Vector3(4.2f, 16f, 4.2f), false);
        }
    }
}
