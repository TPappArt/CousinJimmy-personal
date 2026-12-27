using System;
using System.Collections.Generic;
using UnityEngine;
using Random = UnityEngine.Random;

public class HumanItemsManagementHolder : MonoBehaviour
{
    [Serializable]
    private class HumanClothesClass
    {
        [SerializeField] private string clothTypeName;
        public GameObject[] allClothesObj;
    }

    [Serializable]
    private class WeaponsProperties
    {
        [SerializeField] private string WeaponName;
        public Vector3 BulletSpawnOffset;
        public int BulletBurstCount = 1;
        public int WeaponState = 0;
    }

    [SerializeField] private bool isPlayer = false;
    [Header("Clothes")]
    [SerializeField] private HumanClothesClass[] allClothes;
    [Header("Guns")]
    [SerializeField] private HumanScript humanScriptToAssign;
    [SerializeField] private GameObject[] allGunModels;
    [SerializeField] private WeaponsProperties[] weaponsProps;

    private readonly Dictionary<Renderer, Material[]> unpainted = new Dictionary<Renderer, Material[]>();
    private readonly List<GameObject> extras = new List<GameObject>(); // hats, glasses and beards that are models

    //for npc
    int randomItemIndex;

    private void Start()
    {
        if(isPlayer)
        {
            ShowOutfit(Outfits.Current);

            int savedGun = DataManager.Instance.ReturnPlayerDataIndexOfItems(0, 0);
            OnGiveWeaponToHuman(savedGun < Arsenal.All.Length ? savedGun : 0);
        }
        else
        {
            for (int i = 0; i < allClothes.Length; ++i)
            {
                randomItemIndex = Random.Range(0, allClothes[i].allClothesObj.Length);
                OnChangeClothes(i, randomItemIndex);
            }

            randomItemIndex = Random.Range(0, allGunModels.Length);
            OnGiveWeaponToHuman(randomItemIndex);
        }
    }

    public void OnChangePlayerItem(int itemTypeIndex, int categoryType, int itemIndex)
    {
        switch(itemTypeIndex)
        {
            case 0:
                OnGiveWeaponToHuman(itemIndex);
                break;
            case 1:
                WearOutfit(0); // back to his own mix
                OnChangeClothes(categoryType, itemIndex);
                DataManager.Instance.UpdatePlayerDataOfItems(1, categoryType, itemIndex);
                break;
        }
    }

    private void OnChangeClothes(int typeIndex, int itemIndex)
    {
        for (int i = 0; i < allClothes[typeIndex].allClothesObj.Length; ++i)
        {
            allClothes[typeIndex].allClothesObj[i].SetActive(false);
        }

        allClothes[typeIndex].allClothesObj[itemIndex].SetActive(true);
    }

    /// <summary>Puts on an outfit and keeps it on.</summary>
    public void WearOutfit(int index)
    {
        DataManager.Instance.CurrentGlobalData.Outfit = index;
        ShowOutfit(index);
    }

    /// <summary>Only tries it on. 0 is his own mix.</summary>
    public void ShowOutfit(int index)
    {
        ShowPieces(Wardrobe.Of(index));
    }

    /// <summary>Tries on one piece for every part of him, see Wardrobe.</summary>
    public void ShowPieces(Wardrobe.Piece[] pieces)
    {
        // The paint of the last one comes off first.
        foreach (KeyValuePair<Renderer, Material[]> piece in unpainted)
            piece.Key.sharedMaterials = piece.Value;

        unpainted.Clear();

        foreach (GameObject extra in extras)
            Destroy(extra);

        extras.Clear();

        // The original clothes know no beards, so the parts have other numbers there.
        int[] categories = { 0, 1, -1, 2, 3, 4 };

        for (int i = 0; i < pieces.Length; ++i)
        {
            if (categories[i] >= 0)
                WearPiece(categories[i], pieces[i].Model == null ? pieces[i].Index : 0, pieces[i].Colors);
        }

        // Everything that is a model hangs on his head.
        foreach (Wardrobe.Piece piece in pieces)
        {
            GameObject extra = piece.Model == null ? null : EnemyLook.Wear(transform, piece.Model, EnemyLook.Head, piece.Part == Wardrobe.Part.Hat);

            if (extra != null)
                extras.Add(extra);
        }
    }

    private void WearPiece(int category, int index, string colors)
    {
        OnChangeClothes(category, index);
        Renderer piece = allClothes[category].allClothesObj[index].GetComponent<Renderer>();

        if (piece == null || colors == null)
            return;

        string[] wanted = colors.Split(' ');
        Material[] painted = unpainted[piece] = piece.sharedMaterials;
        painted = (Material[])painted.Clone();

        for (int i = 0; i < painted.Length && i < wanted.Length; ++i)
            painted[i] = ModelLibrary.Paint(ModelLibrary.ParseColor(wanted[i]));

        piece.sharedMaterials = painted;
    }

    /// <summary>A second Jimmy for the photographs, with nothing special on and no gun.</summary>
    public HumanItemsManagementHolder Copy(Transform parent)
    {
        Wardrobe.Piece[] plain = new Wardrobe.Piece[Wardrobe.Parts];

        for (int i = 0; i < plain.Length; ++i)
            plain[i] = Wardrobe.Plain((Wardrobe.Part)i);

        // At once, or the copy would never get rid of them.
        foreach (GameObject extra in extras)
            DestroyImmediate(extra);

        extras.Clear();
        ShowPieces(plain);
        HumanItemsManagementHolder copy = Instantiate(gameObject, parent).GetComponent<HumanItemsManagementHolder>();
        ShowOutfit(Outfits.Current);

        foreach (GameObject model in copy.allGunModels)
            model.SetActive(false);

        Transform second = ModelLibrary.FindDeep(copy.transform, PlayerScript.SecondGun);

        if (second != null)
            second.gameObject.SetActive(false);

        return copy;
    }

    /// <summary>For one job on a roof. His own gun stays in the bar.</summary>
    public void HoldSniper()
    {
        Arsenal.Gun gun = Arsenal.Sniper;

        foreach (GameObject model in allGunModels)
            model.SetActive(false);

        Arsenal.Dress(allGunModels[gun.Hold], gun);
        allGunModels[gun.Hold].SetActive(true);
        ((PlayerScript)humanScriptToAssign).TakeSecondGun(allGunModels[gun.Hold].transform, null);
        humanScriptToAssign.ObtainWeaponsPrefs(1, weaponsProps[gun.Hold].BulletSpawnOffset, weaponsProps[gun.Hold].WeaponState);
    }

    private void OnGiveWeaponToHuman(int index)
    {
        if (allGunModels.Length == 0)
            return;

        for (int i = 0; i < allGunModels.Length; ++i)
        {
            allGunModels[i].SetActive(false);
        }

        int savedIndex = index;

        // Jimmy's guns are in the arsenal, everybody else has one of the original three.
        if (isPlayer)
        {
            Arsenal.Gun gun = Arsenal.All[index];
            index = gun.Hold;
            Arsenal.Dress(allGunModels[index], gun);
            Skins.Paint(allGunModels[index], Skins.Of(savedIndex));
        }

        allGunModels[index].SetActive(true);

        // The copy already has the paint.
        if (isPlayer)
            ((PlayerScript)humanScriptToAssign).TakeSecondGun(allGunModels[index].transform, Arsenal.All[savedIndex].Twin ? Instantiate(allGunModels[index]) : null);

        humanScriptToAssign.ObtainWeaponsPrefs(
            weaponsProps[index].BulletBurstCount,
            weaponsProps[index].BulletSpawnOffset,
            weaponsProps[index].WeaponState
            );

        if (isPlayer)
            DataManager.Instance.UpdatePlayerDataOfItems(0, 0, savedIndex);
    }
}
