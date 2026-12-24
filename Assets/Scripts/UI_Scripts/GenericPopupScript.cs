using System.Collections;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;
using DG.Tweening;

public class GenericPopupScript : MonoBehaviour
{
    [SerializeField] private float timeToCloseWindow;
    public Button CloseButton;

    private DOTweenAnimation[] allWindowAnim;
    private CanvasGroup windowCanvasGroup;

    protected UnityAction OnCloseWindowAction;

    protected virtual void Awake()
    {
        allWindowAnim = GetComponentsInChildren<DOTweenAnimation>();
        windowCanvasGroup = GetComponent<CanvasGroup>();

        if (CloseButton != null)
        {
            CloseButton.onClick.AddListener(() => {

                CloseWindow();
                SoundManager.Instance.PlaySound(SoundManager.SoundType.ClickSound);
            });
        }
    }

    protected virtual void Start()
    {

    }

    public void CloseWindow()
    {
        //SoundManager.Instance.PlaySound(SoundManager.SoundType.PopupSoundClose);
        StartCoroutine(CloseWindowCo());
    }

    private IEnumerator CloseWindowCo()
    {
        foreach (DOTweenAnimation anim in allWindowAnim)
        {
            //SetAutoKill(false)
            anim.DOPlayBackwards();
        }

        if (CloseButton != null)
            CloseButton.gameObject.SetActive(false);

        yield return new WaitForSecondsRealtime(timeToCloseWindow);

        windowCanvasGroup.alpha = 0f;

        windowCanvasGroup.interactable = false;
        windowCanvasGroup.blocksRaycasts = false;

        if (OnCloseWindowAction != null)
            OnCloseWindowAction.Invoke();

        yield return null;
    }

    public void OpenWindow()
    {
        windowCanvasGroup.alpha = 1f;

        windowCanvasGroup.interactable = true;
        windowCanvasGroup.blocksRaycasts = true;

        foreach (DOTweenAnimation anim in allWindowAnim)
        {
            //SetAutoKill(false)
            anim.DORestart();
        }

        if (CloseButton != null)
            CloseButton.gameObject.SetActive(true);
    }
}
