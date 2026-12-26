using System;
using System.Collections.Generic;
using System.IO;
using System.Runtime.InteropServices;
using UnityEngine;

public class DataManager : MonoBehaviour
{
    private const string SavegameFileName = "GameData_0001.txt";
    public static DataManager Instance;

#if UNITY_WEBGL && !UNITY_EDITOR
    // Defined in Assets/Plugins/WebGL/WebGLFileSync.jslib. Copies the in-memory
    // file system to the browser's IndexedDB so the save survives a page reload.
    [DllImport("__Internal")]
    private static extern void WebGLSyncFiles();
#endif

    private static void FlushSaveToBrowserStorage()
    {
#if UNITY_WEBGL && !UNITY_EDITOR
        WebGLSyncFiles();
#endif
    }

    [Serializable]
    public class GlobalData
    {
        [Header("Game Settings")]
        public int SoundValue = 1; // 0 = OFF; 1 = ON ;
        public int MusicValue = 1; // 0 = OFF; 1 = ON ;
        public int HapticsValue = 1; // 0 = OFF; 1 = ON ;
        public int BloodValue = 1; // 0 = OFF; 1 = ON ;
        public int PlayedTutorial = 0;
        public int LegalTermsAccepted = 0;
        public int NoAds = 0;
        public int InterstitialShowCount = 0;
        public int PurchasesRestored = 0;
        [Header("Game Data")]
        public int LevelIndex = 0;
        public int[] PlayerGunData = new int[5];
        public int[] PlayerLockedGunsData = new int[5];
        public float[] PlayerUnlockedGunsProgress = new float[5];
        public int NextGunToUnlockIndex = 1;
        public int[] PlayerClothesData = new int[5];
        public int Currency = 0;
        public int[] JobStars = new int[0];
        public int Drink = 0;
        public int[] Blueprints = new int[0];       // 1: found
        public int[] BlueprintPoints = new int[0];
        public int[] Collecting = new int[0];       // the guns that points count for now
        public int NextBlueprint = 2;               // wins until there is one, 1: in the next job
        public int[] Outfits = new int[0];          // 1: he has it
        public int Outfit = 0;                      // the one he wears, 0: his own mix
        public int NextSuitcase = 2;                // like NextBlueprint
        public string[] Mix = new string[0];        // the pieces of his own mix, see Wardrobe
        public string[] Pieces = new string[0];     // what he bought for it
        public int[] Decor = new int[0];            // 1: his, 2: and in the bar
        public int[] Skins = new int[0];            // 1: his
        public int[] GunSkins = new int[0];         // which skin a gun has, 0: none
        public int[] SniperStars = new int[0];      // of the contracts in SniperCatalog, 0: not done
        public int IntroSeen = 0;
        public int StoryRead = 0;                   // jobs whose story card was read
    }

    public GlobalData CurrentGlobalData;

    [HideInInspector] public bool DeletingData = false;

    private void Awake()
    {
        if (Instance == null)
            Instance = this;
        else
            Destroy(gameObject);

        DontDestroyOnLoad(gameObject);

        InitDataManager();
    }

    public void InitDataManager()
    {
        DeletingData = false;

        LoadGlobalData();

        CurrentGlobalData.PlayerLockedGunsData[0] = 1;
    }

    #region Save/Load/Delete Data

    public void SaveGlobalData()
    {
        if (Preview.IsOn)
            return;

        string jsonData = JsonUtility.ToJson(CurrentGlobalData);
        string jsonEncryptedAndSerialized = DataEncrypter.Encrypt(DataEncrypter.Serialize(jsonData));
        WriteToFile(jsonEncryptedAndSerialized);
    }

    private void LoadGlobalData()
    {
        string jsonData = ReadFromFile();
        CurrentGlobalData = new GlobalData();
        JsonUtility.FromJsonOverwrite(jsonData, CurrentGlobalData);

        MakeRoom();
        Preview.Prepare(CurrentGlobalData);
    }

    // Older saves know fewer guns and no stars.
    private void MakeRoom()
    {
        Array.Resize(ref CurrentGlobalData.PlayerLockedGunsData, Arsenal.All.Length);
        Array.Resize(ref CurrentGlobalData.JobStars, JobCatalog.Count);
        Array.Resize(ref CurrentGlobalData.Outfits, Outfits.All.Length);
        Array.Resize(ref CurrentGlobalData.Decor, Decor.All.Length);
        Array.Resize(ref CurrentGlobalData.Skins, Skins.All.Length);
        Array.Resize(ref CurrentGlobalData.GunSkins, Arsenal.All.Length);
        Array.Resize(ref CurrentGlobalData.SniperStars, SniperCatalog.All.Length);
        Outfits.HandOut(CurrentGlobalData, null);
        Blueprints.Upgrade(CurrentGlobalData);
    }

    private void WriteToFile(string json)
    {
        string path = Application.persistentDataPath + "/" + SavegameFileName;
        FileStream fileStream = new FileStream(path, FileMode.Create);

        using (StreamWriter writer = new StreamWriter(fileStream))
        {
            writer.Write(json);
        }

        FlushSaveToBrowserStorage();
    }

    private string ReadFromFile()
    {
        string path = Application.persistentDataPath + "/" + SavegameFileName;
        if (File.Exists(path))
        {
            using (StreamReader reader = new StreamReader(path))
            {
                string json = reader.ReadToEnd();
                string jsonDecryptedAndDeserialized = DataEncrypter.Deserialize<string>(DataEncrypter.Decrypt(json));
                return jsonDecryptedAndDeserialized;
            }
        }
        else
        {
            Debug.LogWarning("Savegame file not found !");
            return string.Empty;
        }
    }

    /// <summary>Back to the first job with empty pockets. Only the settings stay.</summary>
    public void ResetGame()
    {
        GlobalData old = CurrentGlobalData;

        CurrentGlobalData = new GlobalData
        {
            SoundValue = old.SoundValue,
            MusicValue = old.MusicValue,
            HapticsValue = old.HapticsValue,
            BloodValue = old.BloodValue,
            LegalTermsAccepted = old.LegalTermsAccepted,
            NoAds = old.NoAds,
            PurchasesRestored = old.PurchasesRestored
        };

        MakeRoom();
        CurrentGlobalData.PlayerLockedGunsData[0] = 1;
        JobCatalog.Picked = -1;
        SaveGlobalData();
    }

    public void DeleteAllData()
    {
        DeletingData = true;

        //DELETE GLOBAL DATA
        File.Delete(Application.persistentDataPath + "/" + SavegameFileName);
        FlushSaveToBrowserStorage();

#if UNITY_EDITOR
        UnityEditor.AssetDatabase.Refresh();
#endif

        Destroy(gameObject);
    }

    #endregion

    /// <summary>Takes the money if there is enough of it.</summary>
    public bool Pay(int price)
    {
        if (CurrentGlobalData.Currency < price)
            return false;

        CurrentGlobalData.Currency -= price;
        return true;
    }

    public int StarsOf(int job)
    {
        return CurrentGlobalData.JobStars[job];
    }

    /// <summary>Keeps the best result of every job, and opens the next one after the first win.</summary>
    public void FinishJob(int job, int stars)
    {
        CurrentGlobalData.JobStars[job] = Mathf.Max(CurrentGlobalData.JobStars[job], stars);

        if (job == CurrentGlobalData.LevelIndex)
            ++CurrentGlobalData.LevelIndex;
    }

    public int ReturnGunLockState(int index)
    {
        return CurrentGlobalData.PlayerLockedGunsData[index];
    }

    public int ReturnNextGunToUnlockIndex()
    {
        return CurrentGlobalData.NextGunToUnlockIndex;
    }

    public float ReturnAndUpdateUnlockGunProgress(float value)
    {
        CurrentGlobalData.PlayerUnlockedGunsProgress[CurrentGlobalData.NextGunToUnlockIndex] += value;

        if (CurrentGlobalData.PlayerUnlockedGunsProgress[CurrentGlobalData.NextGunToUnlockIndex] >= 100f)
        {
            ++CurrentGlobalData.NextGunToUnlockIndex;
            CurrentGlobalData.PlayerLockedGunsData[CurrentGlobalData.NextGunToUnlockIndex - 1] = 1;
            return CurrentGlobalData.PlayerUnlockedGunsProgress[CurrentGlobalData.NextGunToUnlockIndex - 1];
        }

        return CurrentGlobalData.PlayerUnlockedGunsProgress[CurrentGlobalData.NextGunToUnlockIndex];
    }

    public void UpdatePlayerDataOfItems(int itemType, int categoryType, int index)
    {
        switch (itemType)
        {
            case 0:
                CurrentGlobalData.PlayerGunData[categoryType] = index;
                break;
            case 1:
                CurrentGlobalData.PlayerClothesData[categoryType] = index;
                break;
        }
    }

    public int ReturnPlayerDataIndexOfItems(int itemType, int categoryType)
    {
        switch (itemType)
        {
            case 0:
                return CurrentGlobalData.PlayerGunData[categoryType];
            case 1:
                return CurrentGlobalData.PlayerClothesData[categoryType];
        }

        return -1;
    }

    public int ReturnRealLevelIndex()
    {
        return CurrentGlobalData.LevelIndex + 1;
    }

    private void OnApplicationQuit()
    {
        if (DeletingData == true)
            return;

        SaveGlobalData();
    }

    private void OnApplicationFocus(bool focus)
    {
        if (DeletingData == true)
            return;

        if (!focus)
        {
            SaveGlobalData();
        }
    }

    private void OnApplicationPause(bool pause)
    {
        if (DeletingData == true)
            return;

        if (pause)
        {
            SaveGlobalData();
        }
    }
}
