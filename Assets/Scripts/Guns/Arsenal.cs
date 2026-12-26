using UnityEngine;

/// <summary>All the guns Jimmy can own. The first three are the ones the game started with.</summary>
public static class Arsenal
{
    public class Gun
    {
        public string Name;
        public string Note;
        public int Points;           // what its blueprint takes, see Blueprints
        public string Model;         // null: one of the original models
        public int Hold;             // the original gun whose grip and pose it uses
        public float Weight = 1f;    // 1 swings at once, 4 takes real effort
        public float AimTime = 0.5f; // seconds until the ring is full
        public int Burst = 1;        // shots after each other
        public int Pellets = 1;      // bullets in one shot
        public float Spread;         // degrees
        public float Cooldown = 0.45f; // seconds between two shots
        public int Damage = 1;       // of one bullet; the pistol's counts as one shot
        public bool Pierces;         // goes on after the first hit
        public float Blast;          // metres
        public bool Twin;            // one in each hand: the left one looks for somebody else
        public float Patience;       // extra seconds before enemies shoot
    }

    /// <summary>Enemies wait a little longer for the heavy guns, so that slow is not hopeless.</summary>
    public static float PatienceFor(Gun gun)
    {
        return gun.Patience + Mathf.Max(0f, gun.Weight - 1.7f) * 0.4f;
    }

    /// <summary>The weight in a word, for the gun cabinet.</summary>
    public static string Feel(Gun gun)
    {
        return gun.Weight < 1.5f ? "Light" : gun.Weight < 2.1f ? "Steady" : gun.Weight < 3.4f ? "Heavy" : "Very heavy";
    }

    /// <summary>About how many pistol shots one pull of the trigger is worth.</summary>
    public static int Power(Gun gun)
    {
        return gun.Damage * gun.Burst * (gun.Pellets > 1 ? 3 : 1) * (gun.Twin ? 2 : 1);
    }

    public static readonly Gun[] All =
    {
        new Gun { Name = "LUGER", Note = "Steady and honest.", Hold = 0, Weight = 1.7f, Cooldown = 0.45f },
        new Gun { Name = "TOMMY GUN", Note = "Three shots a pull. Bosses hate it.", Points = 1200, Hold = 1, Weight = 2.6f, Cooldown = 0.85f, AimTime = 0.6f, Burst = 3, Spread = 1f },
        new Gun { Name = "COLT", Note = "The quickest on the draw.", Points = 350, Hold = 2, Weight = 1f, Cooldown = 0.3f, AimTime = 0.36f },
        new Gun { Name = "SAWED-OFF", Note = "A wide blast. Mind the bystanders!", Points = 600, Model = "gun_sawed_off", Hold = 1, Weight = 2.2f, Cooldown = 1.0f, AimTime = 0.5f, Pellets = 7, Spread = 7f },
        new Gun { Name = "WHISPER", Note = "So quiet that they need longer to shoot back.", Points = 800, Model = "gun_whisper", Hold = 2, Weight = 1.3f, Cooldown = 0.45f, AimTime = 0.45f, Patience = 1.8f },
        new Gun { Name = "HUNTING RIFLE", Note = "Goes through a whole row. Hits bosses hard.", Points = 2200, Model = "gun_rifle", Hold = 1, Weight = 3.8f, Cooldown = 1.1f, AimTime = 0.6f, Damage = 4, Pierces = true },
        new Gun { Name = "GREASE GUN", Note = "Five shots a pull. Hold on tight.", Points = 1800, Model = "gun_grease", Hold = 1, Weight = 3f, Cooldown = 1.0f, AimTime = 0.5f, Burst = 5, Spread = 2.2f },
        new Gun { Name = "PINEAPPLE", Note = "Boom. Then a long breath, then boom.", Points = 3000, Model = "gun_pineapple", Hold = 1, Weight = 4.5f, Cooldown = 1.4f, AimTime = 0.6f, Damage = 4, Blast = 2.4f },
        new Gun { Name = "TWIN COLTS", Note = "One in each hand. The left one finds its own man.", Points = 1000, Hold = 2, Weight = 1.6f, Cooldown = 0.5f, AimTime = 0.42f, Twin = true },
        new Gun { Name = "TWIN SAWED-OFFS", Note = "Two wide blasts at once. Everybody, mind everybody!", Points = 2000, Model = "gun_sawed_off", Hold = 1, Weight = 2.9f, Cooldown = 1.2f, AimTime = 0.52f, Pellets = 7, Spread = 7f, Twin = true },
        new Gun { Name = "TWIN TOMMYS", Note = "Six shots a pull, both hands full.", Points = 3600, Hold = 1, Weight = 3.4f, Cooldown = 1.1f, AimTime = 0.6f, Burst = 3, Spread = 1.4f, Twin = true }
    };

    /// <summary>Only for the sniper jobs. How it shoots is in SniperRifle.</summary>
    public static readonly Gun Sniper = new Gun { Name = "THE LONG ONE", Model = "gun_sniper", Hold = 1 };

    public static Gun Current
    {
        get { return All[Mathf.Clamp(DataManager.Instance.ReturnPlayerDataIndexOfItems(0, 0), 0, All.Length - 1)]; }
    }

    public static bool Owns(int index)
    {
        return DataManager.Instance.ReturnGunLockState(index) == 1;
    }

    /// <summary>
    /// Hangs a gun from Resources/Models on one of the original guns, which only keeps its
    /// place in the hand. In those models the barrel points along -y and the sights along +z.
    /// </summary>
    public static void Dress(GameObject original, Gun gun)
    {
        Transform old = original.transform.Find("Model");

        if (old != null)
        {
            old.gameObject.SetActive(false);
            Object.Destroy(old.gameObject);
            old.name = "Old model";
        }

        original.GetComponent<MeshRenderer>().enabled = gun.Model == null;

        if (gun.Model == null)
            return;

        GameObject model = ModelLibrary.Prop(gun.Model, original.transform);
        model.name = "Model";
        model.layer = original.layer;
        model.transform.localPosition = new Vector3(0f, -0.12f, 0.17f);
        model.transform.localRotation = Quaternion.LookRotation(Vector3.down, Vector3.forward);
    }
}
