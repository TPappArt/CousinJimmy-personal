using System.Collections;
using DG.Tweening;
using UnityEngine;

public class PlayerScript : HumanScript
{
    [Header("Player Specific Props")]
    [SerializeField] private Transform torsoToRotate;

    private bool torsoRotated = false;
    private bool getTorsoRotation = false;
    private Vector3 posForTorsoToLook;
    private Quaternion torsoRotation;

    private void LateUpdate()
    {
        if (getTorsoRotation)
        {
            torsoToRotate.LookAt(posForTorsoToLook);
            torsoRotation = torsoToRotate.localRotation;
            getTorsoRotation = false;
            torsoRotated = true;
        }

        if (torsoRotated)
        {
            torsoToRotate.localRotation = torsoRotation;
        }
    }

    private const float paceChange = 2.5f; // a second
    private float pace = 1f, wantedPace = 1f;

    /// <summary>How quickly he goes along his path, on top of the slow motion.</summary>
    public void SetPace(float newPace)
    {
        wantedPace = newPace;
    }

    // His legs keep the same pace, so that he does not slide.
    private void Update()
    {
        if (IsDead)
            return;

        pace = Mathf.MoveTowards(pace, wantedPace, Mathf.Min(Time.unscaledDeltaTime, 0.1f) * paceChange);
        humanAnimator.speed = pace;

        if (moveSequence != null && moveSequence.IsActive())
            moveSequence.timeScale = pace;
    }

    private float safeUntil;
    private bool flaskUsed;

    /// <summary>The iron flask takes one bullet, and the rest of that burst.</summary>
    public override bool TakeHit(int damage)
    {
        if (Time.unscaledTime < safeUntil)
            return false;

        if (flaskUsed || !Drinks.Has(Drinks.IronFlask))
            return true;

        flaskUsed = true;
        safeUntil = Time.unscaledTime + 1f;
        GameManager.Instance.Hud.ShowGoal("The flask took it!");
        return false;
    }

    private IEnumerator Fire(Arsenal.Gun gun, Vector3 target)
    {
        for (int shot = 0; shot < gun.Burst && !IsDead; ++shot)
        {
            SoundManager.Instance.PlaySound(SoundManager.SoundType.PistolSound);
            Vector3 muzzle = bulletSpawnTransfrom.position + bulletSpawnOffset;

            for (int pellet = 0; pellet < gun.Pellets; ++pellet)
            {
                // The first bullet always goes where the crosshair is.
                Vector2 off = shot + pellet == 0 ? Vector2.zero : Random.insideUnitCircle * gun.Spread;
                Vector3 direction = Quaternion.LookRotation(target - muzzle) * Quaternion.Euler(off.y, off.x, 0f) * Vector3.forward;
                BulletScript bullet = Instantiate(bulletPrefabObj, muzzle, Quaternion.identity).GetComponent<BulletScript>();
                bullet.Load(gun);
                bullet.OnMoveBullet(muzzle + direction * Vector3.Distance(target, muzzle), pellet == 0);
            }

            yield return new WaitForSecondsRealtime(0.1f);
        }
    }

    public void ShootAtTarget(Vector3 posTarget)
    {
        posForTorsoToLook = posTarget;
        getTorsoRotation = true;

        StartCoroutine(Fire(Arsenal.Current, posTarget));
    }

    public override void OnHumanStopFollow()
    {
        torsoRotated = false;
        torsoToRotate.localRotation = Quaternion.Euler(90f, 0f, 0f);

        base.OnHumanStopFollow();
    }
}
