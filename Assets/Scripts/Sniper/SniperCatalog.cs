using UnityEngine;

/// <summary>
/// The sniper jobs. Every four to seven jobs one of them is up next: Jimmy lies on a roof and
/// either covers the way out of somebody who is tied up, or gets one man at the right moment.
/// They are not in JobCatalog, so the numbers of the jobs stay as they are in the saves.
/// </summary>
public static class SniperCatalog
{
    public class Contract
    {
        public string Name;
        public int After;       // so many jobs are done when it turns up
        public string Place;    // see SniperPlace
        public int Wind;        // dots in the scope that it carries a bullet, at most
        public float Patience = 10f;     // seconds until a guard shoots
        public StoryCatalog.Card Card;
        public string Things = "";      // what stands around, see SniperPlace

        // A rescue. The first stage is where he is tied up, the others where he hides on his way:
        // "x z : men". S stands there and shoots, V does that in an iron vest, T stands on a roof
        // (x z height), R runs after him. The last one is the way out.
        public string[] Stages;
        public string Friend;           // what he wears, or she
        public string Whom;             // the name for "They got ...!"

        // A hit. The man walks from point to point, "x z seconds" that he stays there.
        public string Walk;
        public string Look;             // his hat and beard
        public string Tell;             // how to know him
        public string[] Doubles = new string[0]; // walks of men who only look like him: "hat beard : walk"
        public string Guests = "";      // walks of people who should not be shot, with | between them
        public string Noise;            // what covers the shot: "fireworks", "bell" or null
        public float[] Windows;         // when that starts and how long it lasts, in seconds
        public float ComesAt;           // he arrives by car then, and is only there until he is inside

        public bool IsRescue { get { return Stages != null; } }

        public int Cash { get { return 150 + After * 10; } }
    }

    public static readonly Contract[] All =
    {
        new Contract
        {
            Name = "Cousin Vito", After = 4, Place = "cinema", Patience = 10.5f, Friend = "hat_party", Whom = "Vito",
            Card = new StoryCatalog.Card(StoryCatalog.Nonna, "They tied Cousin Vito to a post! At his own birthday! Go on the roof. Shoot the rope, then everybody who goes near him."),
            Stages = new[] { "-7 16 : S -3 18; S -10 10", "-3 11 : S 6 15; S -9 17", "4 6 : S 9 13; S -6 15; T 10 20 4", "10 2 :" }
        },
        new Contract
        {
            Name = "The toast", After = 9, Place = "opera", Noise = "fireworks", Windows = new[] { 9f, 4f, 19f, 4f, 29f, 4f },
            Card = new StoryCatalog.Card(StoryCatalog.Jimmy, "The man with the viking helmet pays Fat Sal's boys. Tonight there are fireworks. If I shoot while they bang, nobody hears a thing."),
            Look = "hat_viking beard_ginger", Tell = "The viking helmet. Wait for the fireworks!",
            Walk = "-6 14 3; 0 9 3; 6 13 4; 2 17 2",
            Guests = "-9 9 9|-2 15 5; 3 12 5|8 8 9|4 6 4; -4 6 4|10 16 9"
        },
        new Contract
        {
            Name = "Uncle Gino swims badly", After = 15, Place = "docks", Patience = 10.5f, Friend = "hat_bowler", Whom = "Uncle Gino",
            Card = new StoryCatalog.Card(StoryCatalog.Tony, "They want to throw Uncle Gino into the harbour! He can't swim, cousin, he can only bowl. There is powder lying around, by the way."),
            Things = "K 6.5 14; K -8 7.5; C 0 14",
            Stages = new[] { "7 18 : S 3 17; S 10 13", "3 12 : S -7 15; S -9.2 8.5; S 7.6 13", "-3 8 : R -12 18; S 8 15", "-7 3 : T -11 20 4; R 12 12; S 4 16", "-11 1 :" }
        },
        new Contract
        {
            Name = "For whom the bell tolls", After = 20, Place = "bell", Noise = "bell", Windows = new[] { 11f, 3.6f, 21f, 3.6f, 31f, 3.6f },
            Card = new StoryCatalog.Card(StoryCatalog.Nonna, "The judge who freed them has a white beard and glasses. The other old man is Father Paolo, he has NO glasses. Shoot when the bell rings!"),
            Look = "hat_bowler beard_wizard eye_round", Tell = "White beard AND glasses. Wait for the bell!",
            Walk = "7 8 3; -2 12 4; -8 8 3; 1 6 3",
            Doubles = new[] { "hat_bowler beard_wizard : -8 15 4; 3 15 4; 8 12 3" },
            Guests = "-10 6 9|0 18 9|5 17 5; -5 17 5|10 14 9|-3 8 4; 5 10 5"
        },
        new Contract
        {
            Name = "The conductor", After = 26, Place = "rails", Wind = 1, Patience = 10.5f, Friend = "hat_steel", Whom = "the conductor",
            Card = new StoryCatalog.Card(StoryCatalog.Jimmy, "The conductor let me ride without a ticket. Now they have him. It is windy up here: the arrow says how many dots the bullet drifts."),
            Things = "K 9 11.5; C 2 16; K -5.5 13",
            Stages = new[] { "-8 17 : S -4 18; S -11 12", "-4 11 : S 8.2 12.5; V 5 17", "2 9 : R 12 16; R -12 14; S 9 18", "7 5 : V -6.5 12.5; T -10 20 4; R 13 14", "11 1 :" }
        },
        new Contract
        {
            Name = "Eight o'clock sharp", After = 31, Place = "casino", Wind = 1, ComesAt = 9f,
            Card = new StoryCatalog.Card(StoryCatalog.Tony, "Mr. Eight gets out of his car at eight o'clock, every day, and walks into the casino. A few steps, cousin. That's all you get."),
            Look = "hat_steel beard_moustache", Tell = "He comes at eight, by car. Get him before the door!",
            Walk = "-5 5 0.6; -1 10 0.9; 1 14 0.4; 0 24 0",
            Guests = "-9 12 9|6 9 5; 9 14 5|4 15 9|-6 16 5; 6 17 5"
        },
        new Contract
        {
            Name = "The tightrope walker", After = 37, Place = "fair", Wind = 1, Patience = 10f, Friend = "headband", Whom = "the girl",
            Card = new StoryCatalog.Card(StoryCatalog.Nonna, "The girl on the tightrope saw who bought the dessert. They have her! Some of them wear iron now. Aim for the head, like I taught you."),
            Things = "K -9 15.5; C 4 13; K 6 17",
            Stages = new[] { "0 18 : V -4 17; S 5 18; S 9 12", "5 12 : R -12 9; V -8 16", "0 8 : S 10 15; T -10 20 4; R 12 6", "-6 6 : V 7 16; R 12 17; S 3 18", "-11 2 :" }
        },
        new Contract
        {
            Name = "Three clowns", After = 42, Place = "fair", Wind = 2, Noise = "fireworks", Windows = new[] { 10f, 3.4f, 20f, 3.4f, 30f, 3.2f },
            Card = new StoryCatalog.Card(StoryCatalog.Tony, "The dessert went through a clown. Three of them are here, cousin! Only the crooked one wears a viking helmet. Wait for the fireworks."),
            Look = "hat_viking eye_clown", Tell = "Clown nose AND helmet. Wait for the fireworks!",
            Walk = "8 15 3; 0 11 3; -7 14 4; -2 7 3",
            Doubles = new[] { "hat_party eye_clown : -8 9 4; 5 8 4; 1 16 3", "hat_bowler eye_clown : 4 17 4; -5 16 4; 6 6 3" },
            Guests = "-10 13 9|9 10 9|2 13 5; -3 10 5|10 6 9"
        },
        new Contract
        {
            Name = "Nobody ties up Nonna", After = 48, Place = "hangar", Wind = 2, Patience = 10f, Friend = "", Whom = "Nonna",
            Card = new StoryCatalog.Card(StoryCatalog.Tony, "Cousin!! The Banker's men took NONNA! She is so angry! I'm not afraid for her, I'm afraid for the airfield!"),
            Things = "K 8 15; C -3 14; K -7.5 11",
            Stages = new[] { "6 18 : V 2 18; V 10 15", "2 13 : R -12 16; S -8 12.5; V -6 17", "-4 10 : R 12 8; T 10 20 4; S 9 14", "2 6 : V -9 16; R -12 6; R 12 15", "7 3 : V -5 15; S -11 11; T -10 20 4; S 5 18", "11 1 :" }
        }
    };

    private static DataManager.GlobalData Data { get { return DataManager.Instance.CurrentGlobalData; } }

    /// <summary>The one in front of the bar, or -1 when a job of the board is.</summary>
    public static int Now { get; private set; } = -1;

    private static int putOff = -1;
    private static bool isFinished;

    /// <summary>What is up next when the bar opens.</summary>
    public static void Refresh()
    {
        if (Preview.Sniper > 0 && Preview.Sniper <= All.Length)
        {
            Now = Preview.Sniper - 1;
            return;
        }

        // A lost one stays there for another try.
        if (Now >= 0 && !isFinished && IsOpen(Now))
            return;

        isFinished = false;
        int due = Due;
        Now = due != putOff && JobCatalog.Picked < 0 && (!Preview.IsOn || Preview.Sniper > 0) ? due : -1;
    }

    // The latest one that has turned up. The board has the ones before it.
    private static int Due
    {
        get
        {
            int last = -1;

            for (int i = 0; i < All.Length; ++i)
            {
                if (IsOpen(i))
                    last = i;
            }

            return last >= 0 && !IsDone(last) ? last : -1;
        }
    }

    public static bool IsOpen(int contract)
    {
        return Data.LevelIndex >= All[contract].After;
    }

    public static bool IsDone(int contract)
    {
        return Data.SniperStars[contract] > 0;
    }

    public static void Pick(int contract)
    {
        Now = contract;
        isFinished = false;
        putOff = -1;
    }

    /// <summary>Jimmy would rather do another job first.</summary>
    public static void PutOff()
    {
        if (Now >= 0)
            putOff = Now;

        Now = -1;
    }

    /// <summary>True the first time.</summary>
    public static bool Finish(int contract, int stars)
    {
        bool isFirst = !IsDone(contract);
        isFinished = true;
        Data.SniperStars[contract] = Mathf.Max(Data.SniperStars[contract], stars);
        return isFirst;
    }

    public static string Goal(Contract contract)
    {
        return contract.IsRescue ? "Sniper rescue  -  Free them and cover the way out" : "Sniper hit  -  One man, one moment";
    }
}
