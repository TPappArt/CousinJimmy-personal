using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// Every single piece that Jimmy can wear, for the mixing tab: the clothes the game started with,
/// the pieces of all outfits that he has, and eyewear, beards and hats that are for sale. The
/// models of those are made by Tools/Models/wear.py.
/// </summary>
public static class Wardrobe
{
    public enum Part { Hat, Eyes, Beard, Top, Pants, Shoes }

    public const int Parts = 6;

    public class Piece
    {
        public string Id, Name;
        public Part Part;
        public int Index;       // of the original clothes, see HumanItemsManagementHolder
        public string Colors;   // null: as they are
        public string Model;    // one of Resources/Models/Props instead
        public int Outfit;      // it belongs to this one
        public int Price;
        public bool IsSecret;   // nobody hears about it before he has it
    }

    private static readonly List<Piece> all = Collect();

    private static DataManager.GlobalData Data { get { return DataManager.Instance.CurrentGlobalData; } }

    private static List<Piece> Collect()
    {
        List<Piece> pieces = new List<Piece>();
        Add(pieces, Part.Hat, "NO HAT", "BOWLER", "FEDORA", "CAP");
        Add(pieces, Part.Eyes, "NO GLASSES", "SHADES");
        Add(pieces, Part.Beard, "CLEAN SHAVE");
        Add(pieces, Part.Top, "JACKET", "WAISTCOAT", "LONG COAT");
        Add(pieces, Part.Pants, "SUIT PANTS", "WORK PANTS", "EVERYDAY PANTS");
        Add(pieces, Part.Shoes, "SPATS", "LEATHER SHOES", "BOOTS");

        Sell(pieces, Part.Hat, "hat_party", "PARTY HAT", 250);
        Sell(pieces, Part.Hat, "hat_viking", "VIKING HELMET", 800);
        Sell(pieces, Part.Hat, Duck, "RUBBER DUCK", 0).IsSecret = true;
        Sell(pieces, Part.Eyes, "eye_round", "READING GLASSES", 0);
        Sell(pieces, Part.Eyes, "eye_clown", "CLOWN NOSE", 200);
        Sell(pieces, Part.Eyes, "eye_patch", "EYE PATCH", 250);
        Sell(pieces, Part.Eyes, "eye_pilot", "PILOT SHADES", 300);
        Sell(pieces, Part.Eyes, "eye_cinema", "CINEMA GLASSES", 300);
        Sell(pieces, Part.Eyes, "eye_heart", "HEART GLASSES", 350);
        Sell(pieces, Part.Eyes, "eye_goggles", "GOGGLES", 400);
        Sell(pieces, Part.Eyes, "eye_monocle", "MONOCLE", 450);
        Sell(pieces, Part.Eyes, "eye_star", "STAR GLASSES", 500);
        Sell(pieces, Part.Beard, "beard_stubble", "THREE DAYS", 0);
        Sell(pieces, Part.Beard, "beard_moustache", "MOUSTACHE", 200);
        Sell(pieces, Part.Beard, "beard_goatee", "GOATEE", 250);
        Sell(pieces, Part.Beard, "beard_full", "FULL BEARD", 350);
        Sell(pieces, Part.Beard, "beard_chops", "MUTTON CHOPS", 400);
        Sell(pieces, Part.Beard, "beard_dynamite", "THE TICKLER", 400);
        Sell(pieces, Part.Beard, "beard_ginger", "GINGER BEARD", 450);
        Sell(pieces, Part.Beard, "beard_wizard", "WIZARD BEARD", 900);

        for (int i = 1; i < Outfits.All.Length; ++i)
        {
            foreach (Piece piece in Cut(i))
            {
                // Bare heads and naked eyes are there already.
                if (piece.Model != null || piece.Colors != null)
                    pieces.Add(piece);
            }
        }

        return pieces;
    }

    private static void Add(List<Piece> pieces, Part part, params string[] names)
    {
        for (int i = 0; i < names.Length; ++i)
            pieces.Add(new Piece { Id = part.ToString() + i, Name = names[i], Part = part, Index = i });
    }

    private static Piece Sell(List<Piece> pieces, Part part, string model, string name, int price)
    {
        Piece piece = new Piece { Id = model, Name = name, Part = part, Model = model, Price = price };
        pieces.Add(piece);
        return piece;
    }

    // An outfit in its six pieces, in the order of the parts.
    private static Piece[] Cut(int number)
    {
        Outfits.Outfit outfit = Outfits.All[number];
        Piece[] pieces =
        {
            new Piece { Index = outfit.HatModel == null ? outfit.Hat : 0, Colors = outfit.HatColors, Model = outfit.HatModel },
            new Piece { Index = outfit.Glasses, Model = outfit.Eyes },
            new Piece { Model = outfit.Beard },
            new Piece { Index = outfit.Suit, Colors = outfit.SuitColors },
            new Piece { Index = outfit.Pants, Colors = outfit.PantsColors },
            new Piece { Index = outfit.Shoes, Colors = outfit.ShoesColors }
        };

        for (int i = 0; i < pieces.Length; ++i)
        {
            pieces[i].Id = "outfit" + number + (Part)i;
            pieces[i].Name = outfit.Name;
            pieces[i].Part = (Part)i;
            pieces[i].Outfit = number;
        }

        return pieces;
    }

    /// <summary>What Jimmy wears, in the order of the parts. 0 is his own mix.</summary>
    public static Piece[] Of(int outfit)
    {
        return outfit == 0 ? Mix : Cut(outfit);
    }

    public static bool Owns(Piece piece)
    {
        if (piece.Outfit > 0)
            return Outfits.Owns(piece.Outfit);

        return piece.Price == 0 && !piece.IsSecret || System.Array.IndexOf(Data.Pieces, piece.Id) >= 0;
    }

    /// <summary>The pieces for one part that he has or could buy.</summary>
    public static List<Piece> For(Part part)
    {
        List<Piece> pieces = all.FindAll(a => a.Part == part && Owns(a));
        pieces.AddRange(all.FindAll(a => a.Part == part && !Owns(a) && a.Outfit == 0 && !a.IsSecret));
        return pieces;
    }

    /// <summary>The first piece of a part: no hat, no glasses, no beard.</summary>
    public static Piece Plain(Part part)
    {
        return all.Find(a => a.Part == part);
    }

    /// <summary>His own mix, one piece for every part.</summary>
    public static Piece[] Mix
    {
        get
        {
            Piece[] mix = new Piece[Parts];

            for (int i = 0; i < Parts; ++i)
            {
                string id = i < Data.Mix.Length ? Data.Mix[i] : null;
                mix[i] = all.Find(a => a.Id == id && (int)a.Part == i && Owns(a)) ?? First((Part)i);
            }

            return mix;
        }
    }

    // What he picked in the shop of the original game.
    private static Piece First(Part part)
    {
        int[] clothes = Data.PlayerClothesData;
        int index = part == Part.Hat ? clothes[0] : part == Part.Eyes ? clothes[1] : part == Part.Top ? clothes[2] : part == Part.Pants ? clothes[3] : part == Part.Shoes ? clothes[4] : 0;
        return all.Find(a => a.Id == part.ToString() + index) ?? all.Find(a => a.Part == part);
    }

    /// <summary>Puts a piece into his mix, or a whole outfit.</summary>
    public static void Pick(params Piece[] pieces)
    {
        string[] mix = new string[Parts];
        Piece[] now = Mix;

        for (int i = 0; i < Parts; ++i)
            mix[i] = now[i].Id;

        foreach (Piece piece in pieces)
        {
            Piece known = all.Find(a => a.Id == piece.Id);
            mix[(int)piece.Part] = known != null ? known.Id : piece.Part.ToString() + piece.Index;
        }

        Data.Mix = mix;
    }

    public static bool Buy(Piece piece)
    {
        if (Owns(piece) || piece.IsSecret || !DataManager.Instance.Pay(piece.Price))
            return false;

        Give(piece.Id);
        return true;
    }

    public const string Duck = "hat_duck";

    /// <summary>True when he did not have it yet.</summary>
    public static bool Give(string id)
    {
        List<string> pieces = new List<string>(Data.Pieces);

        if (pieces.Contains(id))
            return false;

        pieces.Add(id);
        Data.Pieces = pieces.ToArray();
        DataManager.Instance.SaveGlobalData();
        return true;
    }
}
