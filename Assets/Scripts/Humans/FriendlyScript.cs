using System.Collections;
using UnityEngine;
using DG.Tweening;

public class FriendlyScript : HumanScript
{
    [Header("Friendly Specific Props")]
    [SerializeField] private GameObject friendlySkin;
    [SerializeField] private GameObject helpParticle;

    private Transform playerTransform;
    private int randomAnimIndex;

    private void Start()
    {
        playerTransform = GameManager.Instance.RequestPlayerScript().transform;
    }

    public void OnGetScared()
    {
        friendlySkin.layer = LayerMask.NameToLayer("Friendly");

        transform.DOLookAt(playerTransform.transform.position, 0.2f, AxisConstraint.Y);

        randomAnimIndex = Random.Range(1, 4);
        UpdateHumanState(randomAnimIndex);

        helpParticle.gameObject.SetActive(true);
    }

    private void OnDestroy()
    {
        if (helpParticle != null)
            helpParticle.SetActive(false);
    }
}
