using UnityEngine;

/// <summary>All the guns Jimmy can own. The first three are the ones the game started with.</summary>
public static class Arsenal
{
    public class Gun
    {
        public string Name;
        public string Note;
        public int Price;            // 0: comes from finishing jobs
        public string Model;         // null: one of the original models
        public int Hold;             // the original gun whose grip and pose it uses
        public float Weight = 1f;    // 1 swings at once, 4 takes real effort
        public float AimTime = 0.5f; // seconds until the ring is full
        public int Burst = 1;        // shots after each other
        public int Pellets = 1;      // bullets in one shot
        public float Spread;         // degrees
        public int Magazine = 8;     // times it fires before a reload
        public float Reload = 1.1f;
        public int Damage = 1;       // only bosses take more than one
        public bool Pierces;         // goes on after the first hit
        public float Blast;          // metres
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

    public const int FirstForSale = 3;

    public static readonly Gun[] All =
    {
        new Gun { Name = "LUGER", Note = "Steady and honest.", Hold = 0, Weight = 1.7f },
        new Gun { Name = "TOMMY GUN", Note = "Three shots at once. Bosses hate it.", Hold = 1, Weight = 2.6f, AimTime = 0.6f, Burst = 3, Spread = 1f, Magazine = 6, Reload = 1.5f },
        new Gun { Name = "COLT", Note = "The quickest on the draw.", Hold = 2, Weight = 1f, AimTime = 0.36f, Magazine = 6 },
        new Gun { Name = "SAWED-OFF", Note = "A wide blast. Mind the bystanders!", Price = 300, Model = "gun_sawed_off", Hold = 1, Weight = 2.2f, AimTime = 0.5f, Pellets = 7, Spread = 7f, Magazine = 2, Reload = 1.3f },
        new Gun { Name = "WHISPER", Note = "So quiet that they need longer to shoot back.", Price = 550, Model = "gun_whisper", Hold = 2, Weight = 1.3f, AimTime = 0.45f, Magazine = 7, Patience = 1.8f },
        new Gun { Name = "HUNTING RIFLE", Note = "Goes through a whole row. Hits bosses hard.", Price = 900, Model = "gun_rifle", Hold = 1, Weight = 3.8f, AimTime = 0.6f, Magazine = 4, Reload = 1.4f, Damage = 4, Pierces = true },
        new Gun { Name = "GREASE GUN", Note = "Five shots a pull and a big magazine.", Price = 1300, Model = "gun_grease", Hold = 1, Weight = 3f, AimTime = 0.5f, Burst = 5, Spread = 2.2f, Magazine = 9, Reload = 1.6f },
        new Gun { Name = "PINEAPPLE", Note = "Boom. Two booms before a reload.", Price = 2000, Model = "gun_pineapple", Hold = 1, Weight = 4.5f, AimTime = 0.6f, Magazine = 2, Reload = 1.8f, Damage = 4, Blast = 2.4f }
    };

    public static Gun Current
    {
        get { return All[Mathf.Clamp(DataManager.Instance.ReturnPlayerDataIndexOfItems(0, 0), 0, All.Length - 1)]; }
    }

    public static bool Owns(int index)
    {
        return DataManager.Instance.ReturnGunLockState(index) == 1;
    }

    public static bool Buy(int index)
    {
        if (Owns(index) || All[index].Price == 0 || !DataManager.Instance.Pay(All[index].Price))
            return false;

        DataManager.Instance.CurrentGlobalData.PlayerLockedGunsData[index] = 1;
        DataManager.Instance.SaveGlobalData();
        return true;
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
