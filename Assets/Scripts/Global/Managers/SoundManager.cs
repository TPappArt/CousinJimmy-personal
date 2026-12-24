using System.Collections;
using System.Collections.Generic;
using UnityEngine;
#if UNITY_EDITOR
using UnityEditor;
#endif

public class SoundManager : MonoBehaviour
{
    public enum SoundType {ClickSound, PistolSound, PopupSoundClose}
    public enum MusicType { MainMenuMusic, GameplayMusic}

    public static SoundManager Instance;

    [System.Serializable]
    public class SoundManagementClass
    {
        public SoundType SoundType;
        public AudioClip SoundClip;
        public AudioSource SoundSource;

    }
#if UNITY_EDITOR
    [ArrayElementTitle("SoundType")]
#endif
    [SerializeField] private SoundManagementClass[] soundManagement;

    [System.Serializable]
    public class MusicManagementClass
    {
        public MusicType MusicType;
        public AudioClip[] MusicClips;
        public AudioSource MusicSource;
        public int MusicLoops; // Leave it 0 if you want to loop only once, also a single music clip will loop forever even if you set 0
        public bool RandomMusicStart = false; //If true and music clips is higher than 1, when played it starts a random clip from AudioClip[] array, if false it will always start with the first clip from array
    }

#if UNITY_EDITOR
    [ArrayElementTitle("MusicType")]
#endif
    [SerializeField] private MusicManagementClass[] musicManagement;

    // For music loop, play next, etc...
    private int musicLoopCount = 0;
    private float musicDurationCounter = 0f;
    private float musicDuration = 0f;
    private int musicIndex = 0;
    private float currentMusicVolume = 0f;
    private bool musicIsPlaying = false;
    private MusicManagementClass currentMusicClass;

    private void Awake()
    {
        if (SoundManager.Instance == null)
            SoundManager.Instance = this;
        else
            Destroy(gameObject);

        DontDestroyOnLoad(gameObject);
    }

    private void Start()
    {
        if(DataManager.Instance.CurrentGlobalData.MusicValue == 1)
            PlayMusic(MusicType.GameplayMusic);
    }

    public void PlaySound(SoundType soundType)
    {
        if (DataManager.Instance.CurrentGlobalData.SoundValue == 0)
            return;

        SoundManagementClass returnedSoundClass = ReturnSoundClass(soundType);

        returnedSoundClass.SoundSource.PlayOneShot(returnedSoundClass.SoundClip);
    }

    private SoundManagementClass ReturnSoundClass(SoundType soundType)
    {
        for(int i = 0; i < soundManagement.Length; i++)
        {
            if (soundManagement[i].SoundType == soundType)
                return soundManagement[i];
        }

        Debug.LogError("Sound class you requested was null, something is wrong...");
        return null;
    }

    public void PlayMusic(MusicType musicType)
    {
        musicDurationCounter = 0f;
        musicLoopCount = 0;
        musicIndex = 0;

        //Reset the last music class volume and mute first to avoid one frame max volume (1f), in case is not the first played
        if(currentMusicClass != null)
        {
            currentMusicClass.MusicSource.mute = true;
            currentMusicClass.MusicSource.volume = 1f;
        }

        //Get the new music class
        currentMusicClass = ReturnMusicClass(musicType);

        //Unmute the source of the class just to make sure it wasn't muted earlier if you called other class after this
        currentMusicClass.MusicSource.mute = false;

        if(currentMusicClass.RandomMusicStart == true)
        {
            musicIndex = Random.Range(0, currentMusicClass.MusicClips.Length);
        }

        UpdateMusicInfo();
    }

    private MusicManagementClass ReturnMusicClass(MusicType musicType)
    {
        for (int i = 0; i < musicManagement.Length; i++)
        {
            if (musicManagement[i].MusicType == musicType)
                return musicManagement[i];
        }

        Debug.LogError("Music class you requested was null, something is wrong...");
        return null;
    }

    private void Update()
    {
        //if(DataManager.Instance.CurrentGlobalData.SoundValue == 0)
        //    return;

        if(musicIsPlaying)
        {
            musicDurationCounter += Time.unscaledDeltaTime;

            if(musicDurationCounter > musicDuration)
            {
                musicLoopCount++;

                if(musicLoopCount > currentMusicClass.MusicLoops)
                {
                    musicLoopCount = 0;

                    musicIndex++;

                    if (musicIndex >= currentMusicClass.MusicClips.Length)
                        musicIndex = 0;

                    UpdateMusicInfo();
                }

                musicDurationCounter = 0;
            }
        }
    }

    private void UpdateMusicInfo()
    {
        currentMusicClass.MusicSource.clip = currentMusicClass.MusicClips[musicIndex];
        currentMusicClass.MusicSource.Play();

        musicDuration = currentMusicClass.MusicClips[musicIndex].length;

        musicIsPlaying = true;
    }

    public void OnMuteMusic()
    {
        if (currentMusicClass == null)
            return;

        currentMusicClass.MusicSource.Stop();
        currentMusicClass.MusicSource.volume = 0f;

        musicIsPlaying = false;
        musicDurationCounter = 0f;
    }

    public void OnUnMuteMusic()
    {
        UpdateMusicInfo();
        currentMusicClass.MusicSource.volume = currentMusicVolume;
    }

    public void SetMusicVolume(float newVolume)
    {
        currentMusicClass.MusicSource.volume = newVolume;
        currentMusicVolume = newVolume;
    }

    #region ArrayNameWithType
#if UNITY_EDITOR
    public class ArrayElementTitleAttribute : PropertyAttribute
    {
        public string Varname;
        public ArrayElementTitleAttribute(string ElementTitleVar)
        {
            Varname = ElementTitleVar;
        }
    }

    [CustomPropertyDrawer(typeof(ArrayElementTitleAttribute))]
    public class ArrayElementTitleDrawer : PropertyDrawer
    {
        public override float GetPropertyHeight(SerializedProperty property, GUIContent label)
        {
            return EditorGUI.GetPropertyHeight(property, label, true);
        }

        protected virtual ArrayElementTitleAttribute Atribute
        {
            get { return (ArrayElementTitleAttribute)attribute; }
        }

        SerializedProperty TitleNameProp;

        public override void OnGUI(Rect position, SerializedProperty property, GUIContent label)
        {
            string FullPathName = property.propertyPath + "." + Atribute.Varname;
            TitleNameProp = property.serializedObject.FindProperty(FullPathName);
            string newlabel = GetTitle();
            if (string.IsNullOrEmpty(newlabel))
                newlabel = label.text;
            EditorGUI.PropertyField(position, property, new GUIContent(newlabel, label.tooltip), true);
        }

        private string GetTitle()
        {
            switch (TitleNameProp.propertyType)
            {
                //case SerializedPropertyType.Generic:
                //    break;
                //case SerializedPropertyType.Integer:
                //    return TitleNameProp.intValue.ToString();
                //case SerializedPropertyType.Boolean:
                //    return TitleNameProp.boolValue.ToString();
                //case SerializedPropertyType.Float:
                //    return TitleNameProp.floatValue.ToString();
                //case SerializedPropertyType.String:
                //    return TitleNameProp.stringValue;
                //case SerializedPropertyType.Color:
                //    return TitleNameProp.colorValue.ToString();
                //case SerializedPropertyType.ObjectReference:
                //    return TitleNameProp.objectReferenceValue.ToString();
                //case SerializedPropertyType.LayerMask:
                //    break;
                case SerializedPropertyType.Enum:
                    return TitleNameProp.enumNames[TitleNameProp.enumValueIndex];
                    //case SerializedPropertyType.Vector2:
                    //    return TitleNameProp.vector2Value.ToString();
                    //case SerializedPropertyType.Vector3:
                    //    return TitleNameProp.vector3Value.ToString();
                    //case SerializedPropertyType.Vector4:
                    //    return TitleNameProp.vector4Value.ToString();
                    //case SerializedPropertyType.Rect:
                    //    break;
                    //case SerializedPropertyType.ArraySize:
                    //    break;
                    //case SerializedPropertyType.Character:
                    //    break;
                    //case SerializedPropertyType.AnimationCurve:
                    //    break;
                    //case SerializedPropertyType.Bounds:
                    //    break;
                    //case SerializedPropertyType.Gradient:
                    //    break;
                    //case SerializedPropertyType.Quaternion:
                    //    break;
                    //default:
                    //    break;
            }
            return "";
        }
    }
#endif
    #endregion
}
