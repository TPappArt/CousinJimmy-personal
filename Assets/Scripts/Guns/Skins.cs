using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// Paint for the guns, for sale in the shop. Once he has a skin it goes on as many guns as he likes.
/// </summary>
public static class Skins
{
    public class Skin
    {
        public string Name;
        public int Price;
        public string Metal, Grip;
        public bool Shines; // the grip glows
    }

    public static readonly Skin[] All =
    {
        new Skin { Name = "PLAIN" },
        new Skin { Name = "MINT", Price = 400, Metal = "#8FE3C4", Grip = "#F7F4EC" },
        new Skin { Name = "CHERRY PIE", Price = 600, Metal = "#C9222F", Grip = "#F0D58C" },
        new Skin { Name = "BUBBLEGUM", Price = 800, Metal = "#FF7FBF", Grip = "#FFFFFF" },
        new Skin { Name = "BLUE STEEL", Price = 1100, Metal = "#2F6FB5", Grip = "#262A33" },
        new Skin { Name = "SNOW", Price = 1500, Metal = "#FFFFFF", Grip = "#C9393B" },
        new Skin { Name = "NEON NIGHTS", Price = 2500, Metal = "#23263A", Grip = "#4DF3FF", Shines = true },
        new Skin { Name = "HOT SAUCE", Price = 3500, Metal = "#2B1512", Grip = "#FF6A1F", Shines = true },
        new Skin { Name = "SOLID GOLD", Price = 6000, Metal = "#F2B632", Grip = "#FFF3C4" }
    };

    private static readonly Dictionary<Renderer, Material[]> plain = new Dictionary<Renderer, Material[]>();

    private static DataManager.GlobalData Data { get { return DataManager.Instance.CurrentGlobalData; } }

    public static bool Owns(int skin)
    {
        return skin == 0 || Data.Skins[skin] == 1;
    }

    public static int Of(int gun)
    {
        return Owns(Data.GunSkins[gun]) ? Data.GunSkins[gun] : 0;
    }

    public static bool Buy(int skin)
    {
        if (Owns(skin) || !DataManager.Instance.Pay(All[skin].Price))
            return false;

        Data.Skins[skin] = 1;
        return true;
    }

    /// <summary>Puts a skin that he owns on a gun.</summary>
    public static void PutOn(int skin, int gun)
    {
        Data.GunSkins[gun] = skin;
        DataManager.Instance.SaveGlobalData();
    }

    /// <summary>Paints a gun: what is grey becomes the metal, the wood becomes the grip.</summary>
    public static void Paint(GameObject gun, int number)
    {
        const float grey = 0.36f; // how much colour the metal may have

        foreach (MeshRenderer part in gun.GetComponentsInChildren<MeshRenderer>())
        {
            Material[] before;

            if (!plain.TryGetValue(part, out before))
                before = plain[part] = part.sharedMaterials;

            Material[] painted = (Material[])before.Clone();
            Skin skin = All[number];

            for (int i = 0; i < painted.Length && number > 0; ++i)
            {
                float hue, colour, light;
                Color.RGBToHSV(before[i].GetColor("_BaseColor"), out hue, out colour, out light);
                Color32 metal = ModelLibrary.ParseColor(skin.Metal), grip = ModelLibrary.ParseColor(skin.Grip);
                painted[i] = colour < grey ? ModelLibrary.Paint(metal) : skin.Shines ? ModelLibrary.Glow(grip) : ModelLibrary.Paint(grip);
            }

            part.sharedMaterials = painted;
        }
    }
}
