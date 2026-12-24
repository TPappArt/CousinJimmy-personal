using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

public class AndroidBackButtonSubscriptionHolder : MonoBehaviour
{
    public static AndroidBackButtonSubscriptionHolder Instance;

    private UnityAction currentSubscribedAction = null;
    private UnityAction pendingSubscribedAction = null;

    private void Awake()
    {
        if (Instance == null)
            Instance = this;
        else
            Destroy(gameObject);

        DontDestroyOnLoad(gameObject);
    }

    public void SubscribeOnBackButton(UnityAction eventSubscribing)
    {
        currentSubscribedAction = null;
        currentSubscribedAction = eventSubscribing;
    }

    public void UnsubscribeOnBackButton()
    {
        currentSubscribedAction = null;

        if (pendingSubscribedAction != null)
        {
            currentSubscribedAction = pendingSubscribedAction;
            pendingSubscribedAction = null;
        }
    }

    public void PendingOnBackButton(UnityAction eventSubscribing)
    {
        pendingSubscribedAction = null;
        pendingSubscribedAction = eventSubscribing;
    }

    private void ExecuteBackAction()
    {
        if(currentSubscribedAction != null)
        {
            currentSubscribedAction.Invoke();
            SoundManager.Instance.PlaySound(SoundManager.SoundType.ClickSound);
            currentSubscribedAction = null;

            if(pendingSubscribedAction != null)
            {
                currentSubscribedAction = pendingSubscribedAction;
                pendingSubscribedAction = null;
            }
        }
    }

    private void Update()
    {
        if (Application.platform == RuntimePlatform.IPhonePlayer)
            return;

        if(Input.GetKeyDown(KeyCode.Escape))
        {
            ExecuteBackAction();
        }
    }
}
