using UnityEngine;

public enum JobType { Shootout, Hostages, HitList, PowderKeg, Stash, Ambush, Blackout, Boss, Dodgers, DriveBy }

/// <summary>
/// The 50 jobs: ten chapters of five, with a boss at the end of each. Jobs with an Original
/// number are the levels the game started with, the others are built by JobBuilder.
/// </summary>
public static class JobCatalog
{
    public class Job
    {
        public string Name;
        public JobType Type;
        public int Original;
        public float Patience = 5f; // the clocks of the enemies come from this, see LevelPhaseScript
        public string Muscle = "1"; // shots that the enemies take, one after the other: 1, 2 or 3
        public string[] Rooms;
    }

    public class Chapter
    {
        public string Name;
        public string Sky;
        public string[] Plain; // stands around in white
        public string[] Focus; // one of these at every step, in colour
    }

    public const int JobsPerChapter = 5;

    public static readonly Chapter[] Chapters =
    {
        new Chapter { Name = "THE BLOCK", Sky = "#86CCFA", Plain = new[] { "building", "Tree_1", "Bench", "Lamp", "Tree_2", "Pillar" }, Focus = new[] { "car", "Bar", "Paravan" } },
        new Chapter { Name = "BAR ROW", Sky = "#F0A36B", Plain = new[] { "Couch", "building", "Pillar", "Lamp" }, Focus = new[] { "Bar", "piano", "card_table" } },
        new Chapter { Name = "THE DOCKS", Sky = "#5FA6B5", Plain = new[] { "container", "dock_post", "barrel_stack" }, Focus = new[] { "container_red", "barrel_stack", "container" } },
        new Chapter { Name = "POLICE ROW", Sky = "#8E9BC9", Plain = new[] { "building", "jail_bars", "Pillar", "Lamp" }, Focus = new[] { "police_desk", "car", "Bar" } },
        new Chapter { Name = "THE RAIL YARD", Sky = "#D98B62", Plain = new[] { "boxcar", "Lamp", "barrel_stack", "building" }, Focus = new[] { "boxcar", "barrel_stack" } },
        new Chapter { Name = "MORETTI MANSION", Sky = "#C59AD6", Plain = new[] { "column", "hedge", "Tree_2", "fountain", "Tree_1" }, Focus = new[] { "fountain", "piano", "Bar" } },
        new Chapter { Name = "THE CASINO", Sky = "#E0A85C", Plain = new[] { "column", "slot_machine", "Couch", "Pillar" }, Focus = new[] { "roulette_table", "slot_machine", "card_table" } },
        new Chapter { Name = "TONY'S PLACE", Sky = "#5C7FA8", Plain = new[] { "barrel_stack", "Pillar", "Couch", "building" }, Focus = new[] { "still", "piano", "Bar" } },
        new Chapter { Name = "THE BIG TOP", Sky = "#7FB8E6", Plain = new[] { "Tree_2", "barrel_stack", "Lamp", "Bench" }, Focus = new[] { "Paravan", "barrel_stack", "piano" } },
        new Chapter { Name = "OLD MONEY", Sky = "#9DBFA8", Plain = new[] { "column", "building", "fountain", "Lamp" }, Focus = new[] { "fountain", "police_desk", "car" } }
    };

    /// <summary>Points for breaking a piece of scenery, 0 when it is too solid.</summary>
    public static int WorthOf(string scenery)
    {
        switch (scenery)
        {
            case "car": return 40;
            case "still": return 40;
            case "piano": return 30;
            case "slot_machine": return 30;
            case "roulette_table": return 25;
            case "fountain": return 25;
            case "barrel_stack": return 25;
            case "police_desk": return 20;
            case "card_table": return 15;
            case "street_lamp": return 10;
            case "barrel": return 10;
            default: return 0;
        }
    }

    // Rooms: E enemy (E^ stands on a tower), F bystander, A enemy who runs in from the side, R one
    // who does that when all others are down, D dodger who runs to another spot when he is hit,
    // T thrower of grenades, O thrower of burning bottles, W man behind a shield, M marked man, N marked man who dodges
    // once, B boss (with his strength; he dodges too, and puts on armour from 4 up), K powder keg, S stash crate, C crates to
    // hide behind, G sandbags, P folding screen to shoot through, L piano on a rope, H chandelier,
    // V car that drives in, V4 with four men who come when all others are down; then x (left to
    // right) and z (metres from where Jimmy stops). A number after a man is how many shots he
    // takes, otherwise Muscle decides. "@" and a name in front is the place, see Places. Nothing
    // solid stands within 1.4 metres of the middle, because Jimmy runs there, and nothing solid
    // at all in the park, where he runs round the statue. The mansion has no side doors.
    public static readonly Job[] All =
    {
        new Job { Name = "Warm-up on 5th", Original = 1 },
        new Job { Name = "Double parked", Original = 2 },
        new Job { Name = "Wrong table", Muscle = "112", Original = 3 },
        new Job { Name = "Happy hour", Muscle = "12", Original = 4 },
        new Job { Name = "Fat Sal", Muscle = "112", Type = JobType.Boss, Patience = 5.5f, Rooms = new[] {
            "@park E -3 8; E 3 9.5",
            "@street E -3.2 9; V3 4.8 11.7",
            "P -3.2 7.6; E -3.2 9; E 3.4 8; C 3.4 7",
            "B:4 0 10; E -3.6 9; G -3.6 7.8; R 3.4 9" } },

        new Job { Name = "Road closed", Muscle = "112", Original = 5 },
        new Job { Name = "Pillar talk", Muscle = "121", Original = 6 },
        new Job { Name = "Rush hour", Muscle = "1123", Original = 7 },
        new Job { Name = "Last orders", Muscle = "121", Original = 8 },
        new Job { Name = "The Bruno Twins", Muscle = "12", Type = JobType.Boss, Rooms = new[] {
            "@opera E -3 8; F -4.4 9; E 3 9; L 3 9.2",
            "@hall E -3.4 9; E 0.6 10.4; H 0.2 10.2; R 3.4 9",
            "A -3.2 9; C -3.2 7.9; A 3.2 9; C 3.2 7.9",
            "B:3 -2.7 10; B:3 2.7 10" } },

        new Job { Name = "Powder on the pier", Muscle = "121", Type = JobType.PowderKeg, Rooms = new[] {
            "@docks E -3.6 8.5; E -2 9.5; K -2.6 8.6; E 3.5 9",
            "E -3 9; T 3 10",
            "E 2.4 8; E 3.8 8.4; E 3.2 10; K 2.9 8.9; E^ -3.4 10",
            "E -3.6 9; E -2.2 10; K -2.6 9; E 2.2 10; E 3.6 9; K 2.6 9" } },
        new Job { Name = "Sink the shipment", Muscle = "12", Type = JobType.Stash, Rooms = new[] {
            "S -3 8; E 3 9; S 3.9 7.6",
            "@street E -3.4 9; S 2.2 8; V3 -4.8 11.7",
            "@docks E -3.4 9; S -2.4 7.6; S 3 8.6; E 4 9.4; L 3.4 9.2",
            "S -3.8 8.4; E -2.4 9.6; T 2.4 9.6; S 3.8 8.4" } },
        new Job { Name = "Room for ten", Muscle = "1213", Original = 9 },
        new Job { Name = "Lights out", Muscle = "12", Type = JobType.Blackout, Patience = 4.4f, Rooms = new[] {
            "E -3 8.5; E 3 9.5",
            "@roof E -3 9; O 3 9.6",
            "E -3.6 9; E 0.6 10.5; E 3.6 8",
            "E -2.6 9.5; F -4.2 8.6; E 3.2 8.6; C 3.2 7.5; R 2.4 9.6" } },
        new Job { Name = "Captain Hook-Nose", Muscle = "13", Type = JobType.Boss, Rooms = new[] {
            "@docks E -3.6 8.5; E -2.2 9.6; K -2.6 8.6; E 3.2 9",
            "@street E 3 9.6; V4 -4.8 11.7",
            "T -3 9.6; E 4.2 9.6; A 2.4 10; C 2.6 8.9",
            "B:5 0 10.5; E -3.8 9; K -4.6 9.6; E 3.8 9; G 3.8 7.8" } },

        new Job { Name = "The snitch", Muscle = "122", Type = JobType.HitList, Rooms = new[] {
            "@park E -3 8.5; E 3.4 9.8",
            "P 2.8 7.8; E 2.8 9.2; E -3.4 9; R -2.2 9.6",
            "@roof E -3.2 9; E 0.6 10.6; T 3.4 9.4",
            "M 0.8 10.5; E -3.4 8.6; E 3.6 8.8; C 3.6 7.7" } },
        new Job { Name = "Wrong cell", Muscle = "12", Type = JobType.Hostages, Patience = 5.4f, Rooms = new[] {
            "E -2.6 9; F -3.9 9; F 3 8.4",
            "@street F -4.2 8.4; E -2 9.6; V3 4.8 11.7",
            "F -3 8.6; E -1.9 9.8; P 3.4 7.6; E 3.6 9",
            "F -4.2 8.8; E -2.9 9; F -1.6 9.4; E 3 9.4; F 4.3 9" } },
        new Job { Name = "Grand reopening", Muscle = "1213", Original = 10 },
        new Job { Name = "Evidence room", Muscle = "123", Type = JobType.Stash, Patience = 4.7f, Rooms = new[] {
            "S -3.4 8; S 3.4 8; E^ 3.4 10.4",
            "@roof E -3.4 9; O 0.8 10.4; S 3.4 8.4",
            "E -3.6 9.2; S -2.3 8; A 3 9; C 3 7.9",
            "S -4 9; E -2.6 9.4; S 2.4 8; E 3.8 9.4; R 2.2 10" } },
        new Job { Name = "Sergeant Crook", Muscle = "132", Type = JobType.Boss, Patience = 4.8f, Rooms = new[] {
            "@park E -3.4 8.6; D 3.4 9",
            "E -3.4 9; G -3.4 7.8; T 3 9.6; E 4.2 9",
            "@street F -4 8.4; E -2.6 9.4; V4 4.8 11.7",
            "B:6 0 10.5; A -3.6 9; G -3.6 7.8; A 3.6 9; G 3.6 7.8" } },

        new Job { Name = "Jack-in-the-box", Muscle = "2", Type = JobType.Ambush, Patience = 4.6f, Rooms = new[] {
            "A -3.4 8.8; C -3.4 7.7; R 3.4 9; C 3.4 7.7",
            "@station A -3.2 9; E 0.8 10.6; A 3.4 9",
            "@street V4 4.8 11.7",
            "A -2.6 9; C -2.6 7.9; A 3.6 8.6; C 3.6 7.5; R -3.6 9.6",
            "A -4 9; C -4 7.9; A 2.4 9.4; C 2.4 8.3; A 4.4 8.8; C 4.6 7.7" } },
        new Job { Name = "Short fuse", Muscle = "122", Type = JobType.PowderKeg, Patience = 4.9f, Rooms = new[] {
            "E -4 8.8; E -2.6 8.8; K -3.3 9.6; E 2.6 9.6; E 4 9.6; K 3.3 8.8",
            "@airfield T -3 9.4; E 0.6 10.6; T 3.2 9.4",
            "A -3.2 9; C -3.2 7.9; E 2.4 9; E 3.9 9.8; K 3.4 8.9",
            "@station E -3 9; O 0.6 10.6; E 3.4 9",
            "E -4 9; E -2.4 10; K -3 9.2; A 0.6 11; E 3.6 9; K 4.5 9.4" } },
        new Job { Name = "Night train", Muscle = "12", Type = JobType.Blackout, Patience = 4.2f, Rooms = new[] {
            "@station E -3 9; E 3.4 9.4",
            "E -3.6 9; A 3 9; C 3 7.9",
            "@street O -3 9.4; V3 4.8 11.7",
            "E -2.4 10; F -4 9; E 2.6 8.6; R 3.8 9.6",
            "A -3.4 9; C -3.4 7.9; E 0.6 10.6; A 3.6 9; C 3.6 7.9" } },
        new Job { Name = "The bookkeeper", Muscle = "123", Type = JobType.HitList, Patience = 4.6f, Rooms = new[] {
            "E -3 9; F 2.6 8.4; E^ -3.4 11",
            "@station E -3 9.4; E 0.8 10.6; R 3.4 9",
            "A -3.4 9; C -3.4 7.9; E 2.8 9.2; E 4 9.6; L 3.4 9.4",
            "@street E 3 9; V4 -4.8 11.7",
            "M -0.8 11; F 1 10.4; E -3.8 9; E 3.8 9; G 3.8 7.8" } },
        new Job { Name = "Dynamite Dino", Muscle = "213", Type = JobType.Boss, Patience = 4.6f, Rooms = new[] {
            "E -3.8 9; E -2.4 9; K -3.1 9.7; E 3.4 9; K 4.3 9.4",
            "@station T -3 9.6; T 3.4 9.6",
            "@roof E -3.4 9; O 0.8 10.6; E 3.4 9",
            "A -3 9; C -3 7.9; E 2.6 9.6; E 4 9.4; V 4.8 11.8",
            "B:7 0 11; K -2.4 10.6; T -3.8 9.4; K 2.4 10.6; E 3.8 9.6" } },

        new Job { Name = "Garden party", Muscle = "122", Type = JobType.Hostages, Patience = 4.8f, Rooms = new[] {
            "@park F -4 8.6; E -2.7 9; E 2.7 9; F 4 8.6",
            "F -2.4 8.6; E -3.7 9.6; F 2 9; E^ 3.6 10.2",
            "@street E 3 9; F 4.2 8.6; V3 -4.8 11.7",
            "@mansion E -3.4 9; F -2 9.4; O 0.8 10.6; E 3.4 9",
            "E -4 9; F -2.8 9.2; E 0.8 11; F 2.4 9; E 3.7 9.2" } },
        new Job { Name = "Wine cellar", Muscle = "123", Type = JobType.Stash, Patience = 4.4f, Rooms = new[] {
            "S -4 8; A -2.8 9.4; C -2.8 8.3; S 3 8.8; E 3.8 9.6; L 3.4 9.4",
            "@mansion S -3.4 8.4; E 0.6 10.4; H 0.4 10.2; E -2.6 10; S 3.4 8.4",
            "D -3.8 9.4; S -2.4 8.4; S 2.4 8.4; E 3.8 9.4",
            "T -3.4 9.6; S -2.2 8; S 3 8; T 3.6 9.6",
            "S -3 8; S -4.2 9; E 0.8 10.6; S 3.2 8; R 4.2 9.4" } },
        new Job { Name = "Power cut", Muscle = "12", Type = JobType.Blackout, Patience = 4.5f, Rooms = new[] {
            "A -3 9; C -3 7.9; E 3.4 9; F 4.8 9.4",
            "@mansion E -3 9; O 3 9.6; H -2.8 9",
            "E -4 9; E -2.4 10; K -3.4 9.8; R 3 9; C 3 7.9",
            "@street V4 4.8 11.7",
            "@fair E -3.8 9; F -2.4 9.4; A 0.8 11; E 2.6 9.8; E 4.2 9" } },
        new Job { Name = "The butler did it", Muscle = "223", Type = JobType.HitList, Patience = 4.2f, Rooms = new[] {
            "@park E -3 9; D 3 9.4",
            "P -3 7.7; E -3.6 9; E -2.2 9.8; D 3.4 9",
            "@mansion E -3.4 9; T 0.6 10.6; E 3.4 9; H 0.4 10.4",
            "A -3.8 9; C -3.8 7.9; F -2.2 9; E^ 3.4 10",
            "@church F -2.4 9.6; N 0 11; F 2.4 9.6; E -4 9; E 4 9" } },
        new Job { Name = "Don Moretti", Muscle = "23", Type = JobType.Boss, Patience = 4.8f, Rooms = new[] {
            "@park E -3.6 9.4; E -2.2 10; D 3 9",
            "@street E 3 9; V4 -4.8 11.7",
            "F -4.2 9; E -3 9.2; A 0.8 10.8; T 2.8 9.2; F 4 9",
            "@mansion B:3 -2.6 10; E -4 9; B:3 2.6 10; H 0 10.4",
            "B:8 0 11; A -3.6 9; G -3.6 7.8; A 3.6 9; G 3.6 7.8; R 2 11.5" } },

        new Job { Name = "Place your bets", Type = JobType.Dodgers, Muscle = "12", Patience = 5f, Rooms = new[] {
            "@casino D -3 9; E 3 9",
            "D 2.6 9.4; E -3.4 9; E -2.6 10.2; L -3 9.6",
            "@street E -3 9; V3 4.8 11.7",
            "T -3 9.6; D 3 9.2",
            "@hall D -3 9.4; H 0.4 10; E 0.8 10.6",
            "@circus D -2.4 9.6; D 3 9" } },
        new Job { Name = "House rules", Type = JobType.Hostages, Muscle = "12", Patience = 5f, Rooms = new[] {
            "@casino F -4 9; E -2.6 9.4; E 3 9; F 4.4 9.4",
            "@hall F -3.4 8.8; E -2 9.8; E 3.2 9.4",
            "@cinema F -4.2 9; E -2.6 9.6; F 2.2 9; E 3.6 9.4",
            "@roof O -3 9.6; F 0.8 9.4; E 3.4 9",
            "@street F -4.3 8.6; V4 4.8 11.7",
            "E3 0.8 11; F -2.4 9.4; E -4 9; F 3 9; E 4.4 9.6" } },
        new Job { Name = "Jackpot", Type = JobType.Stash, Muscle = "123", Patience = 4.8f, Rooms = new[] {
            "@casino S -3.4 8; E -3 9.6; E 3.4 9; S 2.2 8",
            "S -4.4 9; E^ -3.4 11; E 3.4 9; S 2.4 8",
            "D 2.6 9.6; S -3 8; S 3.8 8.2; E -4.2 9.4",
            "@mansion S -3.2 8; T 0.8 10.6; H -3 9.8; E -3 10; S 3.2 8",
            "@street S -2.2 8; E 3 9; V3 -4.8 11.7",
            "S -4 8.4; E -2.6 9.6; S 2.6 8; S 3.8 8; E 3.4 9.8" } },
        new Job { Name = "The card shark", Type = JobType.HitList, Muscle = "122", Patience = 4.8f, Rooms = new[] {
            "@park E -3.6 9; E -2.2 9.8; D 3 9",
            "@casino E -3.4 9; O 0.8 10.6; E 3.4 9",
            "A -3.4 9; C -3.4 7.9; E3 3.2 9.4; G 3.2 8.2; R -2.2 9.8",
            "@street V4 -4.8 11.7",
            "@hall E -3 9; D 3 9.4; H 0 10",
            "N 0.6 10.8; F -2.6 9.6; E -4.2 9; E 4 9" } },
        new Job { Name = "Lucky Louie", Type = JobType.Boss, Muscle = "12", Patience = 5f, Rooms = new[] {
            "@casino D -3 9; E3 3 9.4",
            "@hall A -3.4 9; E 0.6 10.4; H 0.4 10.2; A 3.4 9",
            "@street E -3 9; V4 4.8 11.7",
            "T -3.4 9.4; D 0.8 10.6; T 3.4 9.4",
            "A -3.6 9; C -3.6 7.9; D 0.6 10.6; A 3.6 9; C 3.6 7.9",
            "B:9 0 10.5; E -4 9.4; E 4 9.4" } },

        new Job { Name = "Family matters", Type = JobType.DriveBy, Muscle = "223", Patience = 4.8f, Rooms = new[] {
            "@street V3 -4.8 11.7",
            "@airfield E -3.6 9.4; E -2.2 9.8; T 3.2 9",
            "@street E 3 9; V4 -4.8 11.7",
            "@roof E3 0.8 10.4; E -3.4 9; R 3.6 9.2",
            "@street O -3.2 9.4; V4 4.8 11.7",
            "A1 -4 9; C -4 7.9; E2 -2.2 10; A1 2.6 9.4; C 2.6 8.3; E3 4.2 9.4" } },
        new Job { Name = "Unpaid bill", Type = JobType.Blackout, Muscle = "122", Patience = 4.8f, Rooms = new[] {
            "@bowling D -3 9; E 3 9.4",
            "@station E -3 9; O 3.4 9.6",
            "@street E 3 9; V3 -4.8 11.7",
            "E -3.8 9; A 0.8 10.8; E 3.4 9; R -2.4 9.8",
            "@roof O -3.2 9.4; E 0.8 10.6; O 3.2 9.4",
            "D 3 9.4; E -2.6 9.8; F -4.4 9; A 4.4 10.6" } },
        new Job { Name = "Closing time", Type = JobType.Stash, Muscle = "213", Patience = 4.8f, Rooms = new[] {
            "S -3 8; S -4.2 8.8; E -3 9.8; L -3.4 9.4; S 3 8; E 3.4 9.6",
            "@opera S -3 8.4; T 3 9.6; E -3.4 10",
            "@hall S -3 8; E -3 9.8; H -2.8 9.8; S 3 8; E 3.4 9.4",
            "S 3.8 8.4; D 2 10; S -2.6 8; E^ -3.8 10",
            "@street S 2.2 8; E 3 10; V4 -4.8 11.7",
            "S -3.6 8.4; S -2.4 8.4; E 0.8 10.8; S 2.4 8.4; S 3.6 8.4; D -4.4 10; E 4.4 9.8" } },
        new Job { Name = "The quick and the dead", Type = JobType.Dodgers, Muscle = "123", Patience = 5f, Rooms = new[] {
            "@park D -3 9; D 3 9.4",
            "D3 0.8 10.4; P -3.4 7.6; E -3.6 9; E 3.8 9",
            "@mansion D -3 9; T 0.8 10.6; H 0.4 10.4; D 3 9",
            "@street D 3 9; V4 -4.8 11.7",
            "@roof O -3.2 9.4; D 3 9.4",
            "@fair D -3.8 9; D 0.8 10.8; R3 3.6 9.4" } },
        new Job { Name = "Cousin Tony", Type = JobType.Boss, Muscle = "23", Patience = 5f, Rooms = new[] {
            "@docks D -3 9.2; E 3 9; E 4 9.6; L 3.4 9.4",
            "@street E -3.4 9; V4 4.8 11.7",
            "@opera T -3.4 9.4; E 0.8 10.6; O 3.4 9.4",
            "@hall E -3.4 9; E -2 10; H -2.6 9.6; D 3 9; R 3.6 10",
            "@roof D3 -2.8 10; F -4.4 9; T 3.2 9.4",
            "E 0.8 10.8; F 4.5 8.6; A 2.6 9; C 2.6 7.9; V3 -4.8 11.8",
            "B:10 0 11; A -3.8 9; G -3.8 7.8; A 3.8 9; G 3.8 7.8" } },

        new Job { Name = "Send in the clowns", Muscle = "121", Patience = 5.5f, Rooms = new[] {
            "@fair E -3 9; W 3 9.4",
            "@circus E -2.6 10; W 0.4 10.8; E 2.6 10",
            "T -3 9.6; D 3 9.2; L -3 9.4",
            "@fair A -3.4 9; C -3.4 7.9; E 2.8 9.4; R 3.8 10",
            "@circus D -2.4 10.4; O 0.6 11; D 2.6 10.2" } },
        new Job { Name = "Popcorn", Type = JobType.Hostages, Muscle = "12", Patience = 5.5f, Rooms = new[] {
            "@cinema F -4 9; E -2.6 9.6; W 3 9.2",
            "@museum F -3.2 9; E -1.6 10; E 1.8 9.4",
            "@fair E -3.6 9.4; F -1.6 9; T 2.6 9.8; F 4.4 8.8",
            "@street F -4.2 8.6; E -2.6 9.4; V4 4.8 11.7",
            "@circus F -2.8 10; W 0.4 10.8; F 2.6 9.8; D -1.2 11.4" } },
        new Job { Name = "Loop the loop", Type = JobType.DriveBy, Muscle = "122", Patience = 5.4f, Rooms = new[] {
            "@airfield E -3 9; W 1.6 10",
            "@street V4 -4.8 11.7",
            "@airfield T -2.8 9.4; D 2.8 9.6",
            "W -3 9; E -1.6 10.2; A 3.2 9; C 3.2 7.9; R 2.2 10.4",
            "@street O 3.2 9.4; E 1.8 10; V4 -4.8 11.7" } },
        new Job { Name = "Strike!", Type = JobType.Dodgers, Muscle = "12", Patience = 5.5f, Rooms = new[] {
            "@bowling D -2.8 9.4; D 2.8 9.6",
            "@fair W -3 9; D 3 9.6",
            "@bowling E -3 9; T 0.6 10.6; D 3 9.4",
            "K -3 9.4; E -4 9; E -2 9.8; D3 3 9.6",
            "@bowling D -3 9.4; W 0.4 10.8; D 3 9.4; R -1.6 10" } },
        new Job { Name = "The Ringmaster", Type = JobType.Boss, Muscle = "12", Patience = 5.5f, Rooms = new[] {
            "@fair D -3 9; W 3 9.4",
            "@church E -3 9.4; O 0.6 10.8; E 3 9.4",
            "@street E 3 9; V4 -4.8 11.7",
            "@airfield W -3 9.4; T 1 10.6; W 3 9.4",
            "@cinema D -3 9.4; E 3.2 9; R 0.6 10.6",
            "@circus B:10 0 11; W -2.8 10; W 2.8 10" } },

        new Job { Name = "Night at the museum", Type = JobType.Blackout, Muscle = "12", Patience = 5.5f, Rooms = new[] {
            "@museum E -3 9; W 1.6 9.8",
            "@church T -3 9.6; E 0.6 10.6; E 3 9.4",
            "@street E -3.2 9; V3 4.8 11.7",
            "@greenhouse W -2.6 9.4; O 0.6 11; D 2.6 9.6",
            "@museum D -2.8 9.4; E 0.4 10.8; R -1.4 10.4" } },
        new Job { Name = "Weeds", Type = JobType.Stash, Muscle = "122", Patience = 5.4f, Rooms = new[] {
            "@greenhouse S -2.6 8; E -2.8 9.8; S 2.6 8; E 2.8 9.6",
            "@brewery S -2.2 8.4; W 0.6 10.4; S 2.2 8.4",
            "S -3.4 8; T -3 9.8; D 3 9.6; S 3.4 8",
            "@greenhouse S -2.8 8.2; D 0.6 10.6; S 2.8 8.2; R -2.4 9.8",
            "@brewery S -2.2 8; O -1.8 10.6; E 1.8 10.2; S 2.2 8" } },
        new Job { Name = "Sunday service", Type = JobType.Hostages, Muscle = "12", Patience = 5.5f, Rooms = new[] {
            "@church F -3 9; E -1.8 10; W 2.8 9.6",
            "@park F -4 8.6; D -2.6 9.4; E 3 9; F 4.2 9.4",
            "@church F -3 9.4; T 0.6 10.8; F 2 9.4; E 3.2 10",
            "@street F 4.2 8.6; W 2.8 9.4; V4 -4.8 11.7",
            "@greenhouse F -2.8 9.2; D -1.4 10.4; F 1.6 9.4; W 2.8 10; R 0.4 11.2" } },
        new Job { Name = "Inside man", Type = JobType.HitList, Muscle = "123", Patience = 5.4f, Rooms = new[] {
            "@bank E -3 9; W 3 9.4",
            "@airfield D -3 9.4; O 0.6 10.8; E 3 9",
            "@street W 3 9.2; V4 -4.8 11.7",
            "@brewery E -2 9.6; T 0.4 10.8; W 2 9.6",
            "@bank N 0.4 11; F -1.6 10; W -3 9.4; E 3 9.2" } },
        new Job { Name = "The Banker", Type = JobType.Boss, Muscle = "123", Patience = 5.5f, Rooms = new[] {
            "@cinema W -3 9.2; D 3 9.4",
            "@bowling E -3 9.4; T 0.6 10.8; W 3 9.4",
            "@street W -3.2 9; V4 4.8 11.7",
            "@museum D -2.8 9.4; O 0.4 10.8; W 1.8 9.6",
            "@brewery W -2 9.4; D 0.4 10.8; W 2 9.4",
            "@bank B:12 0 11; W -3 9.6; W 3 9.6; R -2.2 11" } }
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
            case JobType.Dodgers: return "QUICK FEET";
            case JobType.DriveBy: return "DRIVE-BY";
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
            case JobType.Ambush: return "They come from the sides!";
            case JobType.Blackout: return "Who turned off the lights?";
            case JobType.Boss: return "He runs when he is hit. Stay on him!";
            case JobType.Dodgers: return "They run when they are hit. Stay on them!";
            case JobType.DriveBy: return "Mind the cars. They are full!";
            default: return "Shoot them before they shoot you!";
        }
    }
}
