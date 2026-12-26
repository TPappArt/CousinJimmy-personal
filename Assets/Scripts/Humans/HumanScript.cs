using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using DG.Tweening;

public class HumanScript : MonoBehaviour
{
    public enum HumanType {Enemy, Player, Friendly}
    public System.Action OnPathEndedAction;

    [SerializeField] private HumanType humanType;
    [SerializeField] private HumanBodyPartScript[] allBodyPartScripts;
    [SerializeField] private Rigidbody[] allRigidBodies;
    [SerializeField] protected Animator humanAnimator;
    [SerializeField] protected GameObject bulletPrefabObj;
    [SerializeField] protected Transform bulletSpawnTransfrom;

    [HideInInspector] public bool IsDead = false, HitInTheHead;
    protected Sequence moveSequence;
    private int bulletBurstSize;
    private int bulletBurstCount;
    protected Vector3 bulletSpawnOffset;


    private void Awake()
    {
        //allRigidBodies = GetComponentsInChildren<Rigidbody>();
        //allBodyPartScripts = GetComponentsInChildren<HumanBodyPartScript>();

        foreach (HumanBodyPartScript bodyScript in allBodyPartScripts)
        {
            bodyScript.HumanParentScript = this;
        }
    }

    public void OnFollowPath(Vector3[] path, float moveDuration, int animStateIndex, float lookAhead = 0.1f)
    {
        UpdateHumanState(animStateIndex);

        var pathAnim = GetComponent<Rigidbody>().DOPath(path, moveDuration, PathType.CatmullRom, PathMode.Full3D, 5, Color.red);
        pathAnim.SetEase(Ease.Linear);
        pathAnim.SetOptions(false, AxisConstraint.None, AxisConstraint.X | AxisConstraint.Z);
        pathAnim.SetLookAt(lookAhead);

        moveSequence = DOTween.Sequence().SetUpdate(UpdateType.Fixed, false);
        moveSequence.Append(pathAnim);
        moveSequence.AppendCallback(() =>
        {
            OnHumanStopFollow();
            OnPathEndedAction?.Invoke();
        });
    }

    protected void OnShoot(Vector3 targetPos)
    {
        if (IsDead)
            return;

        StartCoroutine(OnShootingBurst(targetPos));
    }

    private IEnumerator OnShootingBurst(Vector3 targetPos)
    {
        bulletBurstCount = 0;

        while (bulletBurstCount < bulletBurstSize)
        {
            SoundManager.Instance.PlaySound(SoundManager.SoundType.PistolSound);

            GameObject bulletObj = Instantiate(bulletPrefabObj, bulletSpawnTransfrom.position + bulletSpawnOffset, Quaternion.identity);
            bulletObj.GetComponent<BulletScript>().OnMoveBullet(targetPos);
            ++bulletBurstCount;
            yield return new WaitForSecondsRealtime(0.12f);
        }

        yield return null;
    }

    protected void OnShoot(Transform targetTransform)
    {
        if (IsDead)
            return;

        StartCoroutine(OnShootingBurst(targetTransform));
    }

    private IEnumerator OnShootingBurst(Transform targetTransform)
    {
        bulletBurstCount = 0;

        while (bulletBurstCount < bulletBurstSize)
        {
            SoundManager.Instance.PlaySound(SoundManager.SoundType.PistolSound);

            GameObject bulletObj = Instantiate(bulletPrefabObj, bulletSpawnTransfrom.position + bulletSpawnOffset, Quaternion.identity);
            bulletObj.GetComponent<BulletScript>().OnMoveBullet(targetTransform);
            ++bulletBurstCount;
            yield return new WaitForSecondsRealtime(0.12f);
        }

        yield return null;
    }

    public virtual void OnHumanStopFollow()
    {
        moveSequence?.Kill();

        UpdateHumanState(0);
    }

    protected void UpdateHumanState(int stateIndex)
    {
        humanAnimator.SetInteger("HumanState", stateIndex);
    }

    /// <summary>Returns true when the hit is deadly.</summary>
    public virtual bool TakeHit(int damage)
    {
        return true;
    }

    public void OnDeath()
    {
        if (IsDead)
            return;

        IsDead = true;
        humanAnimator.enabled = false;

        foreach (Rigidbody rb in allRigidBodies)
        {
            rb.isKinematic = false;
        }

        foreach (HumanBodyPartScript bodyScript in allBodyPartScripts)
        {
            bodyScript.enabled = false;
            bodyScript.gameObject.layer = LayerMask.NameToLayer("IgnoreShootAim");
        }

        switch(humanType)
        {
            case HumanType.Player:
                GameUiManager.Instance.BloodScreen.SetActive(true);
                CameraManager.Instance.OnDeathCamera();
                GameManager.Instance.OnGameEnded(false);
                break;
            case HumanType.Enemy:
                GameManager.Instance.OnEnemyKill(this as EnemyScript);
                break;
            case HumanType.Friendly:
                GameManager.Instance.FailJob("You hit a bystander!");
                break;
        }

        Destroy(this);
    }

    public Rigidbody ReturnHumanBodyPart(int index)
    {
        return allRigidBodies[index];
    }

    public void ObtainWeaponsPrefs(int bulletCount, Vector3 bulletSpnOffset, int weaponState)
    {
        bulletBurstSize = bulletCount;
        bulletSpawnOffset = bulletSpnOffset;

        humanAnimator.SetInteger("WeaponState", weaponState);
    }
}
