using System;
using UnityEngine;

/// <summary>Somebody whom Jimmy sees through the scope: stands, walks and runs from point to point.</summary>
public class SniperActor : MonoBehaviour
{
    private const int stands = 0, aims = 1, runs = 2; // HumanState of the animator
    private const float turn = 9f, runStride = 6.5f;  // metres a second that the running animation covers
    private const float slowestStride = 0.5f;

    private Animator animator;
    private HumanScript human;
    private RuntimeAnimatorController scared, moving;
    private Vector3 goal;
    private Transform prey;
    private float speed;
    private bool isGoing;
    private Action arrived;
    private Vector3? looksAt;

    public bool IsAlive { get { return human != null && !human.IsDead; } }
    public HumanScript Human { get { return human; } }
    public bool IsGoing { get { return isGoing; } }

    public static SniperActor Add(GameObject person)
    {
        SniperActor actor = person.AddComponent<SniperActor>();
        actor.human = person.GetComponent<HumanScript>();
        actor.animator = person.GetComponentInChildren<Animator>();
        actor.scared = actor.moving = actor.animator.runtimeAnimatorController;

        // Bystanders only know how to stand and to be afraid, so they learn to walk from the others.
        if (actor.human is FriendlyScript)
        {
            actor.moving = Resources.Load<GameObject>("Pieces/Enemy").GetComponentInChildren<Animator>().runtimeAnimatorController;
            actor.animator.runtimeAnimatorController = actor.moving;
        }

        return actor;
    }

    /// <summary>All points are in the space of the yard.</summary>
    public void Go(Vector3 to, float metresPerSecond, Action whenThere = null)
    {
        goal = to;
        prey = null;
        arrived = whenThere;
        SetOff(metresPerSecond);
    }

    public void Chase(Transform whom, float metresPerSecond)
    {
        prey = whom;
        arrived = null;
        SetOff(metresPerSecond);
    }

    private void SetOff(float metresPerSecond)
    {
        speed = metresPerSecond;
        isGoing = true;
        looksAt = null;
        animator.runtimeAnimatorController = moving;
        animator.speed = Mathf.Max(slowestStride, speed / runStride);
        animator.SetInteger("HumanState", runs);
    }

    public void Stand(bool withGun, Vector3 towards)
    {
        isGoing = false;
        looksAt = towards;
        animator.speed = 1f;
        animator.SetInteger("HumanState", withGun ? aims : stands);

        // The animator has no way back from running to doing nothing.
        if (!withGun)
            animator.CrossFade("Idle", 0.12f);
    }

    public void Cower()
    {
        isGoing = false;
        looksAt = null;
        animator.speed = 1f;
        animator.runtimeAnimatorController = scared;
        animator.SetInteger("HumanState", UnityEngine.Random.Range(1, 4));
    }

    private void Update()
    {
        if (!IsAlive)
        {
            enabled = false;
            return;
        }

        Vector3 to = prey != null ? prey.localPosition : goal;
        Vector3 way = (isGoing ? to : looksAt ?? transform.localPosition) - transform.localPosition;
        way.y = 0f;

        if (way.sqrMagnitude > 0.01f)
            transform.localRotation = Quaternion.Slerp(transform.localRotation, Quaternion.LookRotation(way), Time.deltaTime * turn);

        if (!isGoing)
            return;

        transform.localPosition = Vector3.MoveTowards(transform.localPosition, new Vector3(to.x, transform.localPosition.y, to.z), speed * Time.deltaTime);

        if (prey != null || way.magnitude > 0.05f)
            return;

        isGoing = false;
        Action then = arrived;
        arrived = null;
        then?.Invoke();
    }
}
