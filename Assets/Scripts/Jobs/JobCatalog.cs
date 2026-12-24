using UnityEngine;

public enum JobType { Shootout, Hostages, HitList, PowderKeg, Stash, Ambush, Blackout, Boss }

/// <summary>
/// The 30 jobs: six chapters of five, with a boss at the end of each. Jobs with an Original
/// number are the levels the game started with, the others are built by JobBuilder.
/// </summary>
public static class JobCatalog
{
    public class Job
    {
        public string Name;
        public JobType Type;
        public int Original;
        public float Patience = 5f; // seconds until an enemy shoots
        public string[] Rooms;
    }

    public class Chapter
    {
        public string Name;
        public string Sky;
        public string Floor;
        public string Trim;
        public string[] Scenery;
    }

    public const int JobsPerChapter = 5;

    public static readonly Chapter[] Chapters =
    {
        new Chapter { Name = "THE BLOCK", Sky = "#86CCFA", Floor = "#7FA6B8", Trim = "#5B7C8C", Scenery = new[] { "street_lamp", "car", "barrel" } },
        new Chapter { Name = "BAR ROW", Sky = "#F0A36B", Floor = "#A8674A", Trim = "#6E3F2E", Scenery = new[] { "street_lamp", "barrel_stack", "card_table", "piano" } },
        new Chapter { Name = "THE DOCKS", Sky = "#5FA6B5", Floor = "#8C7354", Trim = "#5A4632", Scenery = new[] { "container", "dock_post", "container_red", "barrel" } },
        new Chapter { Name = "POLICE ROW", Sky = "#8E9BC9", Floor = "#8A93A6", Trim = "#4E5870", Scenery = new[] { "jail_bars", "police_desk", "street_lamp", "car" } },
        new Chapter { Name = "THE RAIL YARD", Sky = "#D98B62", Floor = "#8B7A6C", Trim = "#54463C", Scenery = new[] { "boxcar", "rails", "barrel", "street_lamp" } },
        new Chapter { Name = "MORETTI MANSION", Sky = "#C59AD6", Floor = "#D9CDB4", Trim = "#9A7B4F", Scenery = new[] { "column", "hedge", "fountain", "column" } }
    };

    // Rooms: E enemy, F bystander, A enemy who pops up, M marked man, B boss (with his strength),
    // K powder keg, S stash crate, C crates to hide behind, G sandbags; then x (left to right)
    // and z (metres into the room). JobBuilder puts 14 metres between one room and the next.
    public static readonly Job[] All =
    {
        new Job { Name = "Warm-up on 5th", Original = 1 },
        new Job { Name = "Double parked", Original = 2 },
        new Job { Name = "Wrong table", Original = 3 },
        new Job { Name = "Happy hour", Original = 4 },
        new Job { Name = "Fat Sal", Type = JobType.Boss, Patience = 5.5f, Rooms = new[] {
            "E -3 8; C -3 7; E 3 9.5",
            "E -3.4 9; E 3.4 8; C 3.4 7",
            "B:4 0 10; E -3.6 9; G -3.6 7.8" } },

        new Job { Name = "Road closed", Original = 5 },
        new Job { Name = "Pillar talk", Original = 6 },
        new Job { Name = "Rush hour", Original = 7 },
        new Job { Name = "Last orders", Original = 8 },
        new Job { Name = "The Bruno Twins", Type = JobType.Boss, Rooms = new[] {
            "E -3 8; F -4.4 9; E 3 9; C 3 8",
            "A -3.2 9; C -3.2 7.9; A 3.2 9; C 3.2 7.9",
            "B:3 -2.7 10; B:3 2.7 10" } },

        new Job { Name = "Powder on the pier", Type = JobType.PowderKeg, Rooms = new[] {
            "E -3.6 8.5; E -2 9.5; K -2.6 8.6; E 3.5 9",
            "E 2.4 8; E 3.8 8.4; E 3.2 10; K 2.9 8.9; C -3.5 8",
            "E -3.6 9; E -2.2 10; K -2.6 9; E 2.2 10; E 3.6 9; K 2.6 9" } },
        new Job { Name = "Sink the shipment", Type = JobType.Stash, Rooms = new[] {
            "S -3 8; E 3 9; S 3.9 7.6",
            "E -3.4 9; S -2.4 7.6; S 3 8; E 4 9.4",
            "S -3.8 8.4; E -2.4 9.6; E 2.4 9.6; S 3.8 8.4" } },
        new Job { Name = "Room for ten", Original = 9 },
        new Job { Name = "Lights out", Type = JobType.Blackout, Patience = 4.4f, Rooms = new[] {
            "E -3 8.5; E 3 9.5",
            "E -3.6 9; E 0.6 10.5; E 3.6 8",
            "E -2.6 9.5; F -4.2 8.6; E 3.2 8.6; C 3.2 7.5" } },
        new Job { Name = "Captain Hook-Nose", Type = JobType.Boss, Rooms = new[] {
            "E -3.6 8.5; E -2.2 9.6; K -2.6 8.6; E 3.2 9",
            "A -3 8.8; C -3 7.7; E 3.4 9; A 2 10; C 2 8.9",
            "B:6 0 10.5; E -3.8 9; K -4.6 9.6; E 3.8 9; G 3.8 7.8" } },

        new Job { Name = "The snitch", Type = JobType.HitList, Rooms = new[] {
            "E -3 8.5; E 3 9",
            "M 0.8 10.5; E -3.4 8.6; E 3.6 8.8; C 3.6 7.7" } },
        new Job { Name = "Wrong cell", Type = JobType.Hostages, Patience = 5.4f, Rooms = new[] {
            "E -2.6 9; F -3.9 9; F 3 8.4",
            "F -3 8.6; E -1.9 9.8; E 3.8 9; F 2.5 9",
            "F -4.2 8.8; E -2.9 9; F -1.6 9.4; E 3 9.4; F 4.3 9" } },
        new Job { Name = "Grand reopening", Original = 10 },
        new Job { Name = "Evidence room", Type = JobType.Stash, Patience = 4.7f, Rooms = new[] {
            "S -3.4 8; S 3.4 8; E 0.8 10",
            "E -3.6 9.2; S -2.3 8; A 3 9; C 3 7.9",
            "S -4 9; E -2.6 9.4; S 2.4 8; E 3.8 9.4" } },
        new Job { Name = "Sergeant Crook", Type = JobType.Boss, Patience = 4.8f, Rooms = new[] {
            "E -3.4 8.6; G -3.4 7.4; E 3.4 8.6; G 3.4 7.4",
            "F -4 8.4; E -2.6 9.4; A 2.6 9; C 2.6 7.9; E 4.2 9.8",
            "B:8 0 10.5; A -3.6 9; G -3.6 7.8; A 3.6 9; G 3.6 7.8" } },

        new Job { Name = "Jack-in-the-box", Type = JobType.Ambush, Patience = 4.6f, Rooms = new[] {
            "A -3.4 8.8; C -3.4 7.7; C 3.4 7.7",
            "A -2.6 9; C -2.6 7.9; A 3.6 8.6; C 3.6 7.5",
            "A -4 9; C -4 7.9; A 2.4 9.4; C 2.4 8.3; A 4.4 8.8; C 4.6 7.7" } },
        new Job { Name = "Short fuse", Type = JobType.PowderKeg, Patience = 4.5f, Rooms = new[] {
            "E -4 8.8; E -2.6 8.8; K -3.3 9.6; E 2.6 9.6; E 4 9.6; K 3.3 8.8",
            "A -3.2 9; C -3.2 7.9; E 2.4 9; E 3.9 9.8; K 3.4 8.9",
            "E -4 9; E -2.4 10; K -3 9.2; A 0.6 11; E 3.6 9; K 4.5 9.4" } },
        new Job { Name = "Night train", Type = JobType.Blackout, Patience = 4.2f, Rooms = new[] {
            "E -3.6 9; A 3 9; C 3 7.9",
            "E -2.4 10; F -4 9; E 2.6 8.6; E 4.2 9.6",
            "A -3.4 9; C -3.4 7.9; E 0.6 10.6; A 3.6 9; C 3.6 7.9" } },
        new Job { Name = "The bookkeeper", Type = JobType.HitList, Patience = 4.6f, Rooms = new[] {
            "E -3 9; F 2.6 8.4; E 4 9.4",
            "A -3.4 9; C -3.4 7.9; A 3.4 9; C 3.4 7.9",
            "M -0.8 11; F 1 10.4; E -3.8 9; E 3.8 9; G 3.8 7.8" } },
        new Job { Name = "Dynamite Dino", Type = JobType.Boss, Patience = 4.6f, Rooms = new[] {
            "E -3.8 9; E -2.4 9; K -3.1 9.7; E 3.4 9; K 4.3 9.4",
            "A -3 9; C -3 7.9; E 2.4 9.6; E 4 9; K 3.4 9.9",
            "B:9 0 11; K -2.4 10.6; E -3.8 9.6; K 2.4 10.6; E 3.8 9.6" } },

        new Job { Name = "Garden party", Type = JobType.Hostages, Patience = 4.8f, Rooms = new[] {
            "F -4 8.6; E -2.7 9; E 2.7 9; F 4 8.6",
            "F -2.4 8.6; E -3.7 9.6; F 2 9; E 3.3 9.4; F 4.5 8.8",
            "E -4 9; F -2.8 9.2; E 0.8 11; F 2.4 9; E 3.7 9.2" } },
        new Job { Name = "Wine cellar", Type = JobType.Stash, Patience = 4.4f, Rooms = new[] {
            "S -4 8; A -2.8 9.4; C -2.8 8.3; S 3 8; E 4.2 9.4",
            "E -3.8 9.4; S -2.4 8.4; S 2.4 8.4; E 3.8 9.4",
            "S -3 8; S -4.2 9; E 0.8 10.6; S 3.2 8; A 4.4 9.4; C 4.4 8.3" } },
        new Job { Name = "Power cut", Type = JobType.Blackout, Patience = 4f, Rooms = new[] {
            "A -3 9; C -3 7.9; E 3.4 9; F 4.8 9.4",
            "E -4 9; E -2.4 10; K -3.4 9.8; A 3 9; C 3 7.9",
            "E -3.8 9; F -2.4 9.4; A 0.8 11; E 2.6 9.8; E 4.2 9" } },
        new Job { Name = "The butler did it", Type = JobType.HitList, Patience = 4.2f, Rooms = new[] {
            "E -3.6 8.6; E -2.2 9.8; E 3.4 9; G 3.4 7.8",
            "A -3.8 9; C -3.8 7.9; F -2.2 9; A 3 9; C 3 7.9",
            "F -1.6 10.4; M 0 11; F 1.6 10.4; E -4 9; E 4 9" } },
        new Job { Name = "Don Moretti", Type = JobType.Boss, Patience = 4.2f, Rooms = new[] {
            "E -3.8 9; E -2.4 9.8; K -3.4 10; A 3 9; C 3 7.9",
            "F -4.2 9; E -3 9.2; A 0.8 10.8; E 2.8 9.2; F 4 9",
            "B:5 -2.6 10; E -4.4 9; B:5 2.6 10; E 4.4 9",
            "B:14 0 11; A -3.6 9; G -3.6 7.8; A 3.6 9; G 3.6 7.8; A 2 11.5" } }
    };

    /// <summary>The job picked on the board, or -1 for the next one.</summary>
    public static int Picked = -1;

    public static int Count { get { return All.Length; } }

    /// <summary>How many jobs can be played: all that are done and the one after them.</summary>
    public static bool IsOpen(int job)
    {
        return job <= DataManager.Instance.CurrentGlobalData.LevelIndex;
    }

    public static bool AllDone
    {
        get { return DataManager.Instance.CurrentGlobalData.LevelIndex >= Count; }
    }

    public static int Next()
    {
        if (Picked >= 0)
            return Picked;

        return AllDone ? Random.Range(0, Count) : DataManager.Instance.CurrentGlobalData.LevelIndex;
    }

    public static Chapter ChapterOf(int job)
    {
        return Chapters[job / JobsPerChapter];
    }

    public static string Title(JobType type)
    {
        switch (type)
        {
            case JobType.Hostages: return "HOSTAGES";
            case JobType.HitList: return "HIT LIST";
            case JobType.PowderKeg: return "POWDER KEG";
            case JobType.Stash: return "SMASH THE STASH";
            case JobType.Ambush: return "AMBUSH";
            case JobType.Blackout: return "BLACKOUT";
            case JobType.Boss: return "BOSS";
            default: return "SHOOTOUT";
        }
    }

    public static string Goal(JobType type)
    {
        switch (type)
        {
            case JobType.Hostages: return "Don't hit the bystanders!";
            case JobType.HitList: return "Get the marked man before he slips away!";
            case JobType.PowderKeg: return "Shoot the red barrels!";
            case JobType.Stash: return "Smash every whiskey crate!";
            case JobType.Ambush: return "Watch the crates!";
            case JobType.Blackout: return "Who turned off the lights?";
            case JobType.Boss: return "Keep shooting the boss!";
            default: return "Shoot them before they shoot you!";
        }
    }
}
