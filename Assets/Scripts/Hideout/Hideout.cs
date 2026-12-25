using System.Globalization;
using TMPro;
using UnityEngine;

/// <summary>
/// Jimmy's speakeasy, the home screen. It is built around the spot where he already stood in
/// the scene, from Resources/Hideout, which Tools/Models/bar_props.py writes.
/// </summary>
public class Hideout : MonoBehaviour
{
    private static readonly Vector2 bottom = new Vector2(0.5f, 0f), top = new Vector2(0.5f, 1f);

    private RectTransform home;
    private BarPanels panels;
    private GameObject newBlueprint;
    private TextMeshProUGUI jobTitle, jobNote, drinkNote;
    private Light sun;
    private Color sunColor;
    private float sunIntensity;

    public static Hideout Create(TextMeshProUGUI fontSample)
    {
        BarUi.Init(fontSample);
        Hideout hideout = new GameObject("Hideout").AddComponent<Hideout>();
        hideout.Build();
        return hideout;
    }

    private void Build()
    {
        HideOldScenery();
        Transform player = GameManager.Instance.RequestPlayerScript().transform;
        transform.position = new Vector3(player.position.x, 0.5f, player.position.z);

        foreach (string line in Resources.Load<TextAsset>("Hideout").text.Split('\n'))
        {
            string[] word = line.Trim().Split(' ');

            if (word.Length < 5)
                continue;

            GameObject prop = ModelLibrary.Prop(word[0], transform);
            prop.transform.localPosition = new Vector3(Number(word[1]), Number(word[2]), Number(word[3]));
            prop.transform.localRotation = Quaternion.Euler(0f, Number(word[4]), 0f);

            // The walls and the ceiling would keep the light of the scene out.
            if (word[0] == "bar_room")
                prop.GetComponent<MeshRenderer>().shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
        }

        foreach (Light light in FindObjectsOfType<Light>())
        {
            if (light.type == LightType.Directional)
                sun = light;
        }

        if (sun != null)
        {
            sunColor = sun.color;
            sunIntensity = sun.intensity;
            sun.color = new Color(1f, 0.93f, 0.8f);
        }

        BuildHome();
        panels = BarPanels.Create(this);
        Refresh();
    }

    private void BuildHome()
    {
        home = BarUi.Canvas("HomeCanvas", 1);

        RectTransform card = BarUi.Box(home, bottom, new Vector2(0f, 262f), new Vector2(440f, 104f), BarUi.Dark).rectTransform;
        jobTitle = BarUi.Text(card, top, new Vector2(0f, -30f), new Vector2(410f, 38f), 27f, BarUi.White, "");
        jobNote = BarUi.Text(card, top, new Vector2(0f, -60f), new Vector2(410f, 26f), 17f, BarUi.White, "");
        drinkNote = BarUi.Text(card, top, new Vector2(0f, -84f), new Vector2(410f, 22f), 15f, BarUi.White, "");

        BarUi.Button(home, bottom, new Vector2(0f, 166f), new Vector2(300f, 70f), BarUi.Red, "START THE JOB", 30f, AskForJob);

        BarUi.Button(home, new Vector2(0f, 1f), new Vector2(84f, -62f), new Vector2(136f, 54f), BarUi.Wood, "OPTIONS", 20f, () => GameUiManager.Instance.OpenOptions());

        string[] labels = { "JOBS", "GUNS", "DRINKS", "CLOTHES" };
        Color[] colors = { BarUi.Wood, BarUi.Wood, BarUi.Wood, BarUi.Wood };

        for (int i = 0; i < labels.Length; ++i)
        {
            int index = i;
            BarUi.Button(home, bottom, new Vector2((i - 1.5f) * 128f, 72f), new Vector2(118f, 72f), colors[i], labels[i], 21f, () => Open(index));
        }

        // Shines over GUNS while a blueprint waits for somebody to work on it.
        newBlueprint = BarUi.Box(home, bottom, new Vector2(-64f, 116f), new Vector2(112f, 26f), new Color(0.16f, 0.33f, 0.56f)).gameObject;
        BarUi.Text(newBlueprint.transform, new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(104f, 22f), 14f, BarUi.White, "BLUEPRINT!");
    }

    private void Open(int index)
    {
        if (index == 3)
            GameUiManager.Instance.OpenClothes();
        else
            panels.Open((BarPanels.Kind)index);
    }

    // The first time, somebody says what it is about.
    private void AskForJob()
    {
        DataManager.GlobalData data = DataManager.Instance.CurrentGlobalData;
        int job = GameManager.Instance.JobIndex;

        if (job < data.StoryRead)
        {
            StartJob();
            return;
        }

        data.StoryRead = job + 1;
        StoryCard.Show(StoryCatalog.Before(job), StartJob);
    }

    public void StartJob()
    {
        panels.Close();
        Show(false);

        if (sun != null)
        {
            sun.color = sunColor;
            sun.intensity = sunIntensity;
        }

        GameUiManager.Instance.OnStartJob();
    }

    public void Show(bool visible)
    {
        home.gameObject.SetActive(visible);
    }

    /// <summary>Writes what is up next. Called whenever something was picked or bought.</summary>
    public void Refresh()
    {
        int index = GameManager.Instance.JobIndex;
        JobCatalog.Job job = JobCatalog.All[index];
        jobTitle.text = "JOB " + (index + 1) + ": " + job.Name.ToUpperInvariant();
        jobNote.text = JobCatalog.Title(job.Type) + "  -  " + JobCatalog.Goal(job.Type);
        drinkNote.text = Arsenal.Current.Name + (Drinks.Current == Drinks.None ? "" : " and one " + Drinks.All[Drinks.Current].Name);
        newBlueprint.SetActive(Blueprints.IsOneWaiting);
        GameUiManager.Instance.ShowSavedCurrency();
    }

    private static void HideOldScenery()
    {
        GameObject platform = GameObject.Find("StartPlatform");

        if (platform == null)
            return;

        // The floor keeps its collider.
        foreach (MeshRenderer part in platform.GetComponentsInChildren<MeshRenderer>())
            part.enabled = false;
    }

    private static float Number(string text)
    {
        return float.Parse(text, CultureInfo.InvariantCulture);
    }
}
