using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using DG.Tweening;

public class LevelLoader : MonoBehaviour
{
    public static LevelLoader Instance;

    [SerializeField] private DOTweenAnimation fadeOutAnim;
    [SerializeField] private GameObject startupCanvas;

    private void Awake()
    {
        if (Instance == null)
            Instance = this;
        else
            Destroy(gameObject);

        DontDestroyOnLoad(gameObject);
    }

    public void LoadSceneUnsync(string sceneName)
    {
        SceneManager.LoadScene(sceneName);
    }

    public void LoadSceneUnsync(int sceneIndex)
    {
        SceneManager.LoadScene(sceneIndex);
    }

    public void LoadScene(string sceneName)
    {
        StartCoroutine(LoadSceneAsynchronously(sceneName));
    }

    public void ReloadScene()
    {
        StartCoroutine(LoadSceneAsynchronously(SceneManager.GetActiveScene().name));
    }

    public void ReloadSceneUnsync()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }

    IEnumerator LoadSceneAsynchronously(string sceneName)
    {
        Time.timeScale = 1f;
        yield return new WaitForSeconds(2f);

        AsyncOperation sceneOperation = SceneManager.LoadSceneAsync(sceneName);

        while (!sceneOperation.isDone)
        {
            float progress = Mathf.Clamp01(sceneOperation.progress / 0.9f);
            //loadingPercentageText.text = (progress * 100f).ToString("F0") + "%";

            yield return null;
        }

        if (fadeOutAnim)
            fadeOutAnim.DOPlay();
        
        if(startupCanvas)
            Destroy(startupCanvas, 3.5f);

        yield return null;
    }
}
