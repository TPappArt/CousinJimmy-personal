using System.Collections;
using UnityEngine;

/// <summary>
/// The secret of the bar: whoever knocks on Nonna's still five times gets a tarantella, and a hat
/// that is not in any shop. The music is worked out here, there is no file for it.
/// </summary>
public class StillParty : MonoBehaviour
{
    private const int knocks = 5, rate = 22050;
    private const float forget = 2.5f;                  // seconds between two knocks, at most
    private const float eighth = 0.128f;                // seconds
    private const float beat = eighth * 3f;

    // Eighths, six in a bar. Half tones over the A in the middle, x holds the note, . is quiet.
    private const string tune =
        "0 2 3 7 x 7 8 7 5 3 x x 2 3 5 8 x 8 7 5 3 2 x x " +
        "0 2 3 7 x 7 12 11 12 15 x x 14 12 11 8 7 5 3 2 -1 0 x x " +
        "3 5 7 10 x 10 12 10 8 7 x x 5 7 8 12 x 8 7 x 3 3 x x " +
        "2 3 5 8 7 5 3 2 0 -1 2 5 7 x 3 2 x -1 0 x x 0 . .";

    private static readonly int[] bass = { 0, 0, -5, 0, 0, 0, -5, 0, -9, -9, -4, -9, -5, -5, -5, 0 };

    private Renderer still;
    private Light sun;
    private Color sunColor;
    private AudioSource speaker;
    private AudioClip music;
    private Transform jimmy, leftArm, rightArm;
    private Quaternion facing;
    private Vector3 place;
    private RectTransform sign;
    private int knocked;
    private float lastKnock, danceFrom;
    private bool dances;

    public static StillParty Create(Hideout hideout, Renderer still, Light sun)
    {
        StillParty party = hideout.gameObject.AddComponent<StillParty>();
        party.still = still;
        party.sun = sun;
        party.speaker = hideout.gameObject.AddComponent<AudioSource>();
        party.speaker.playOnAwake = false;
        return party;
    }

    /// <summary>Somebody tapped the bar here, and no button.</summary>
    public void Tap(Vector2 screenPoint)
    {
        if (dances || !still.bounds.IntersectRay(CameraManager.Instance.MainCamera.ScreenPointToRay(screenPoint)))
            return;

        knocked = Time.unscaledTime - lastKnock > forget ? 1 : knocked + 1;
        lastKnock = Time.unscaledTime;
        StartCoroutine(WobbleCo());

        if (IsLoud)
        {
            speaker.pitch = 1f;
            speaker.PlayOneShot(Knock(knocked));
        }

        if (knocked < knocks)
            return;

        knocked = 0;
        StartCoroutine(PartyCo());
    }

    private static bool IsLoud
    {
        get { return DataManager.Instance.CurrentGlobalData.SoundValue == 1; }
    }

    private static void HushMusic(bool hush)
    {
        foreach (AudioSource source in SoundManager.Instance.GetComponentsInChildren<AudioSource>())
            source.mute = hush && source.isPlaying;
    }

    private IEnumerator WobbleCo()
    {
        for (float t = 0f; t < 0.4f; t += Time.unscaledDeltaTime)
        {
            float squeeze = Mathf.Sin(t * 45f) * 0.08f * (1f - t / 0.4f);
            still.transform.localScale = new Vector3(1f + squeeze, 1f - squeeze, 1f + squeeze);
            yield return null;
        }

        still.transform.localScale = Vector3.one;
    }

    private IEnumerator PartyCo()
    {
        yield return new WaitForSecondsRealtime(0.35f);

        jimmy = GameManager.Instance.RequestPlayerScript().transform;
        leftArm = ModelLibrary.FindDeep(jimmy, "mixamorig:LeftArm");
        rightArm = ModelLibrary.FindDeep(jimmy, "mixamorig:RightArm");
        facing = jimmy.rotation;
        place = jimmy.position;
        danceFrom = Time.unscaledTime;

        if (sun != null)
            sunColor = sun.color;

        dances = true;
        music = music == null ? Tarantella() : music;

        if (IsLoud)
        {
            HushMusic(true);
            speaker.clip = music;
            speaker.Play();
        }

        bool isNew = Wardrobe.Give(Wardrobe.Duck);
        GameManager.Instance.ThrowConfetti();
        sign = BarUi.Canvas("PartySign", 5);
        RectTransform plate = BarUi.Box(sign, new Vector2(0.5f, 1f), new Vector2(0f, -170f), new Vector2(440f, 96f), BarUi.Dark).rectTransform;
        BarUi.Text(plate, Vector2.one * 0.5f, new Vector2(0f, 18f), new Vector2(420f, 44f), 32f, BarUi.White, "NONNA'S SECRET BATCH!");
        BarUi.Text(plate, Vector2.one * 0.5f, new Vector2(0f, -22f), new Vector2(420f, 34f), 19f, BarUi.White, isNew ? "New in your wardrobe: a rubber duck, for the head." : "Again? Fine. Once more!");

        yield return new WaitForSecondsRealtime(music.length);
        Stop();
    }

    /// <summary>Everything as it was, also when the job begins in the middle of it.</summary>
    public void Stop()
    {
        if (!dances)
            return;

        StopAllCoroutines();
        dances = false;
        speaker.Stop();
        HushMusic(false);
        jimmy.rotation = facing;
        jimmy.position = place;
        still.transform.localScale = Vector3.one;
        Destroy(sign.gameObject);

        if (sun != null)
            sun.color = sunColor;
    }

    // Two hops to the left, two to the right, a turn at the end of every fourth bar.
    private void LateUpdate()
    {
        if (!dances)
            return;

        float beats = (Time.unscaledTime - danceFrom) / beat, side = beats % 4f < 2f ? -1f : 1f;
        float hop = Mathf.Abs(Mathf.Sin(beats * Mathf.PI)), turn = Mathf.SmoothStep(0f, 1f, Mathf.Clamp01(beats % 8f - 6f) * 0.5f + Mathf.Clamp01(beats % 8f - 7f) * 0.5f);
        jimmy.position = place + Vector3.up * hop * 0.22f;
        jimmy.rotation = facing * Quaternion.Euler(0f, turn * 360f + side * 16f * hop, side * 6f * hop);
        leftArm.rotation = Quaternion.AngleAxis(-65f - 55f * hop, jimmy.forward) * leftArm.rotation;
        rightArm.rotation = Quaternion.AngleAxis(65f + 55f * hop, jimmy.forward) * rightArm.rotation;

        if (sun != null)
            sun.color = Color.HSVToRGB(Mathf.Floor(beats) * 0.19f % 1f, 0.55f, 1f);
    }

    private static AudioClip Clip(string name, float[] samples)
    {
        AudioClip clip = AudioClip.Create(name, samples.Length, 1, rate, false);
        clip.SetData(samples, 0);
        return clip;
    }

    // Copper, a little higher every time.
    private static AudioClip Knock(int number)
    {
        float[] samples = new float[rate / 2];
        Play(samples, 0f, 0.45f, 5 + number * 3, 0.5f, 2.76f, 9f);
        return Clip("Knock", samples);
    }

    private static AudioClip Tarantella()
    {
        string[] notes = tune.Split(' ');
        const int rounds = 2;
        float[] samples = new float[(int)((notes.Length * rounds * eighth + 0.4f) * rate)];

        for (int i = 0; i < notes.Length * rounds; ++i)
        {
            int half;
            int at = i % notes.Length, length = 1;

            if (i % 6 == 0)
                Play(samples, i * eighth, eighth * 1.6f, bass[i / 6 % bass.Length] - 24, 0.3f, 2f, 5f);
            else if (i % 6 == 2 || i % 6 == 3 || i % 6 == 5)
                Play(samples, i * eighth, eighth * 0.7f, bass[i / 6 % bass.Length] - (i % 6 == 3 ? 12 : 5), 0.1f, 3f, 12f);

            if (!int.TryParse(notes[at], out half))
                continue;

            while (at + length < notes.Length && notes[at + length] == "x")
                ++length;

            Play(samples, i * eighth, length * eighth * 0.95f, half + (i < notes.Length ? 0 : 12), i < notes.Length ? 0.24f : 0.17f, 2f, 1.2f);
            Play(samples, i * eighth, length * eighth * 0.95f, half + 0.12f, 0.12f, 3f, 1.2f);
        }

        return Clip("Tarantella", samples);
    }

    // One note with one overtone, which fades as quickly as "damping" says.
    private static void Play(float[] samples, float from, float seconds, float halfTones, float loudness, float overtone, float damping)
    {
        const float attack = 0.012f, release = 0.03f;
        float step = 440f * Mathf.Pow(2f, halfTones / 12f) * Mathf.PI * 2f / rate;
        int first = (int)(from * rate), count = (int)(seconds * rate);

        for (int i = 0; i < count && first + i < samples.Length; ++i)
        {
            float time = i / (float)rate;
            float loud = loudness * Mathf.Min(1f, time / attack) * Mathf.Min(1f, (seconds - time) / release) * Mathf.Exp(-time * damping);
            samples[first + i] += loud * (Mathf.Sin(i * step) + 0.4f * Mathf.Sin(i * step * overtone));
        }
    }
}
