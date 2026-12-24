using System;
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

    //for npc
    int randomItemIndex;

    private void Start()
    {
        if(isPlayer)
        {
            for (int i = 0; i < allClothes.Length; ++i)
            {
                OnChangeClothes(i, DataManager.Instance.ReturnPlayerDataIndexOfItems(1, i));
            }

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
                OnChangeClothes(categoryType, itemIndex);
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

        if(isPlayer)
            DataManager.Instance.UpdatePlayerDataOfItems(1, typeIndex, itemIndex);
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
        }

        allGunModels[index].SetActive(true);

        humanScriptToAssign.ObtainWeaponsPrefs(
            weaponsProps[index].BulletBurstCount,
            weaponsProps[index].BulletSpawnOffset,
            weaponsProps[index].WeaponState
            );

        if (isPlayer)
            DataManager.Instance.UpdatePlayerDataOfItems(0, 0, savedIndex);
    }
}
