using UnityEngine;

/// <summary>
/// What Jimmy can buy for his bar. It stays there for good, and can be put away and back. The
/// models are made by Tools/Models/decor.py, which also draws the bar with everything in it.
/// </summary>
public static class Decor
{
    public class Item
    {
        public string Name, Model;
        public int Price;
        public Vector3 At;
        public float Turn;
        public bool Spins;
    }

    public static readonly Item[] All =
    {
        new Item { Name = "DARTBOARD", Price = 200, Model = "decor_darts", At = new Vector3(5.82f, 2f, -4.7f), Turn = -90f },
        new Item { Name = "PORTRAIT OF NONNA", Price = 300, Model = "decor_portrait", At = new Vector3(5.82f, 2.9f, -3.1f), Turn = -90f },
        new Item { Name = "GRAMOPHONE", Price = 500, Model = "decor_gramophone", At = new Vector3(3.9f, 1.14f, -4.3f), Turn = -30f },
        new Item { Name = "NEON COCKTAIL", Price = 700, Model = "decor_neon", At = new Vector3(5.82f, 4.9f, -4.2f), Turn = -90f },
        new Item { Name = "FISH TANK", Price = 1200, Model = "decor_fish", At = new Vector3(1.75f, 1.14f, -4.3f), Turn = -20f },
        new Item { Name = "BRUNO THE BULLDOG", Price = 1800, Model = "decor_dog", At = new Vector3(1.6f, 0.05f, 0.1f), Turn = -50f },
        new Item { Name = "JUKEBOX", Price = 2200, Model = "decor_jukebox", At = new Vector3(5.3f, 0f, -3.1f), Turn = -70f },
        new Item { Name = "DISCO BALL", Price = 3000, Model = "decor_disco", At = new Vector3(1.2f, 6.5f, -2.6f), Turn = 0f, Spins = true },
        new Item { Name = "DANCE FLOOR", Price = 4500, Model = "decor_floor", At = new Vector3(0f, 0.02f, 0f), Turn = 0f },
        new Item { Name = "GOLDEN JIMMY", Price = 9000, Model = "decor_jimmy", At = new Vector3(-0.6f, 0f, -2f), Turn = -30f },
    };

    private static DataManager.GlobalData Data { get { return DataManager.Instance.CurrentGlobalData; } }

    /// <summary>0: not his, 1: put away, 2: in the bar.</summary>
    public static bool Owns(int item)
    {
        return Data.Decor[item] > 0;
    }

    public static bool IsShown(int item)
    {
        return Data.Decor[item] == 2;
    }

    public static bool Buy(int item)
    {
        if (Owns(item) || !DataManager.Instance.Pay(All[item].Price))
            return false;

        Data.Decor[item] = 2;
        DataManager.Instance.SaveGlobalData();
        return true;
    }

    public static void Toggle(int item)
    {
        Data.Decor[item] = IsShown(item) ? 1 : 2;
        DataManager.Instance.SaveGlobalData();
    }
}
