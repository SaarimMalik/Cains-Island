using DG.Tweening;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics.Contracts;
using System.Linq;
using UnityEngine;
using UnityEngine.Events;

public enum EnemyType
{
    E1Troll,
    E2Flying,
    E3Boss
}

public class EnemyAction
{
    public MonoBehaviour monoBehaviour;

    public Func<IEnumerator> action;
    public Coroutine actionRoutine;

    public bool playing { get; private set; }

    public EnemyAction(MonoBehaviour mb)
    {
        monoBehaviour = mb;
    }

    public void Play()
    {
        actionRoutine = monoBehaviour.StartCoroutine(Run());
    }

    public void Stop()
    {
        if (actionRoutine == null)
            return;

        monoBehaviour.StopCoroutine(actionRoutine);
        actionRoutine = null;

        playing = false;
    }

    private IEnumerator Run()
    {
        playing = true;

        yield return action();

        Stop();
    }
}

// The generic enemy class you reference in other scripts. Includes almost all generic behavior, with the exception being the custom states logic.
public abstract class Enemy : MonoBehaviour
{
    public int ID;

    [HideInInspector] public Global g;

    [HideInInspector] public Rigidbody rb;
    [HideInInspector] public Collider solidCollider;
    [HideInInspector] public Collider triggerCollider;
    [HideInInspector] public Collider playerBlocker;
    [HideInInspector] public Transform meshObject;
    [HideInInspector] public Transform footPosition;

    public EnemyType enemyType;
    public bool airEnemy;

    public int hp;
    [HideInInspector] public int maxHp;

    public float enemyWidth;
    public float enemyHeight;

    public bool performingAction;
    public EnemyAction currentAction;
    public Coroutine queuedEventAfterAction;
    public int lastQueuedEventPriority;

    public bool pathfinding = false;
    public PathNode currentNode;

    public Vector2 velocityReference;

    public float iFrames = 0f;

    public string actionTweenID;

    private void Awake()
    {
        if (Global.initialized)
        {
            g = Global.Instance;
        }
        else
        {
            this.enabled = false;
            return;
        }

        rb = GetComponent<Rigidbody>();
        solidCollider = transform.GetChild(0).GetComponent<Collider>();
        triggerCollider = GetComponent<Collider>();
        playerBlocker = transform.GetChild(2).GetComponent<Collider>();

        meshObject = transform.GetChild(1).transform;
        footPosition = transform.GetChild(3);

        Physics.IgnoreCollision(solidCollider, g.player_stateManager.playerCollider);

        enemyWidth = solidCollider.bounds.size.x;
        enemyHeight = solidCollider.bounds.size.y;

        ID = g.combat_tracker.enemyIDCounter;
        g.combat_tracker.enemyIDCounter++;

        switch (enemyType)
        {
            case EnemyType.E1Troll:
                {
                    airEnemy = false;
                    break;
                }
            case EnemyType.E2Flying:
                {
                    airEnemy = true;
                    break;
                }
            case EnemyType.E3Boss:
                {
                    airEnemy = false;
                    break;
                }
        }

        maxHp = hp;

        actionTweenID = $"ACTION_TWEEN_{ID}";
    }

    private void Start()
    {
        if (!airEnemy)
            currentNode = g.path_finding.GroundNodeClosestToPoint((Vector2)transform.position + new Vector2(0, -enemyHeight / 2f), 1f);
        else
            currentNode = g.path_finding.AirNodeClosestToPoint((Vector2)transform.position, 1f);

        foreach (Enemy e in g.current_room.enemiesInRoom)
        {
            Physics.IgnoreCollision(solidCollider, e.solidCollider);
            Physics.IgnoreCollision(solidCollider, e.playerBlocker);
            Physics.IgnoreCollision(playerBlocker, e.playerBlocker);
        }

        DefineStatesAndActions();

        OnSpawn();

    }

    void FixedUpdate()
    {
        OnFixedUpdate();
    }

    public abstract void DefineStatesAndActions();

    public abstract void OnSpawn();

    public abstract void OnUpdate();

    public abstract void OnFixedUpdate();

    public abstract void OnHurt(int damage);

    public abstract IEnumerator OnDeath();

    public void Hurt(int damage)
    {
        if (iFrames > 0)
            return;

        hp -= damage;

        if (hp > 0)
        {
            OnHurt(damage);
        }
        else
        {
            StartCoroutine(Death());
        }
    }

    private IEnumerator Death()
    {
        yield return StartCoroutine(OnDeath());

        gameObject.SetActive(false);
        //Destroy(gameObject);
    }

    public void StartAction(EnemyAction action)
    {
        KillActionTweens();

        if (performingAction)
            currentAction.Stop();

        currentAction = action;
        action.Play();
    }

    public void QueueEventAfterAction(UnityAction newEvent, int priority = 0)
    {
        if (lastQueuedEventPriority <= priority)
        {
            if (queuedEventAfterAction != null)
                StopCoroutine(queuedEventAfterAction);
            queuedEventAfterAction = StartCoroutine(IQueueEventAfterAction(newEvent));
        }
    }
    private IEnumerator IQueueEventAfterAction(UnityAction newEvent)
    {
        while (performingAction)
            yield return null;

        newEvent();

        lastQueuedEventPriority = 0;
    }

    public void KillActionTweens()
    {
        DOTween.Kill(actionTweenID);
    }

    public IEnumerator WalkToGroundNode(PathNode node, float speed)
    {
        Vector2 direction = node.position.x < transform.position.x ? Vector2.left : Vector2.right;

        if (direction == Vector2.left)
        {
            FlipX(false);
        }
        else
        {
            FlipX(true);
        }

        while (Vector2.Distance(footPosition.position, node.position) > 0.2f)
        {
            if (node.position.y > footPosition.position.y + 0.5f)
            {
                transform.DOJump(node.position + new Vector2(1f * direction.x, enemyHeight / 2f), 1f, 1, 0.5f).SetEase(Ease.Linear).SetId(actionTweenID);

                yield return new WaitForSeconds(0.5f);

                break;
            }

            if ((transform.position.x > node.position.x && direction == Vector2.left)
                || (transform.position.x < node.position.x && direction == Vector2.right))
            {
                Vector3 vel = rb.linearVelocity;
                float targetVelX = direction.x * speed;
                vel.x = Mathf.MoveTowards(vel.x, targetVelX, 80f * Time.fixedDeltaTime);
                rb.linearVelocity = vel;
            }
            else
            {
                rb.linearVelocity = new Vector3(0, rb.linearVelocity.y, rb.linearVelocity.z);
            }

            yield return new WaitForFixedUpdate();
        }

        currentNode = node;
    }

    public IEnumerator FlyThroughPath(FoundPath path, float speed, bool easing)
    {
        if (path == null || path.pathNodes.Count < 2)
            yield break;

        pathfinding = true;

        List<Vector2> points = new List<Vector2>();

        foreach (PathNode node in path.pathNodes)
            points.Add(node.position);

        int segment = 0;
        float t = 0f;

        FlipX(path.pathNodes[path.pathNodes.Count - 1].position.x > transform.position.x);

        while (segment < points.Count - 1)
        {
            Vector2 p0 = points[Mathf.Max(segment - 1, 0)];
            Vector2 p1 = points[segment];
            Vector2 p2 = points[Mathf.Min(segment + 1, points.Count - 1)];
            Vector2 p3 = points[Mathf.Min(segment + 2, points.Count - 1)];

            t += Time.fixedDeltaTime * speed * 0.5f;

            Vector2 targetPos = g.math.GetCatmullRomPosition(p0, p1, p2, p3, t);

            float lookAheadT = Mathf.Min(t + 0.05f, 1f);
            Vector2 targetAhead = g.math.GetCatmullRomPosition(p0, p1, p2, p3, lookAheadT);

            Vector2 curveDir = (targetAhead - targetPos).normalized;
            Vector2 desiredVelocity = curveDir * speed;

            rb.linearVelocity = Vector2.SmoothDamp(
                rb.linearVelocity,
                desiredVelocity,
                ref velocityReference,
                0.325f
            );

            if (t >= 1f)
            {
                t = 0f;
                segment++;
            }

            yield return new WaitForFixedUpdate();
        }

        if (easing)
        {
            while (rb.linearVelocity.magnitude > 0.05f)
            {
                rb.linearVelocity *= 0.92f;
                yield return new WaitForFixedUpdate();
            }

            rb.linearVelocity = Vector2.zero;
        }

        pathfinding = false;
    }

    public IEnumerator GroundEnemyKnockback(Vector2 knockbackDirection)
    {
        KillActionTweens();

        PathNode node = g.path_finding.GroundNodeClosestToPoint(footPosition.position + (Vector3)(knockbackDirection * 2f), 2f, new PathNode[1] { currentNode });

        bool dontChangeNode = false;

        if (node == null)
            dontChangeNode = true;

        if (dontChangeNode)
        {
            transform.DOJump(transform.position, 1f, 1, 0.25f).SetEase(Ease.Linear).SetId(actionTweenID);
        }
        else
        {
            transform.DOJump(node.position + new Vector2(0, enemyHeight / 2f), 1f, 1, 0.25f).SetEase(Ease.Linear).SetId(actionTweenID);

            currentNode = node;
        }

        yield return new WaitForSeconds(0.25f);
    }

    public void FlipX(bool flipX)
    {
        if (flipX)
        {
            meshObject.transform.localRotation = Quaternion.Euler(0, 180, 0);
        }
        else
        {
            meshObject.transform.localRotation = Quaternion.Euler(0, 0, 0);
        }
    }

    public bool HasFlippedX()
    {
        return meshObject.transform.localRotation == Quaternion.Euler(0, 180, 0);
    }
}

// This only handles the custom state logic.
public abstract class Enemy<State> : Enemy where State : Enum
{
    public State state;
    public State lastState;

    public UnityAction[] stateStart;
    public UnityAction[] stateUpdate;

    private bool firstFrame = true;

    void Update()
    {
        if (currentAction != null)
        {
            if (currentAction.playing)
                performingAction = true;
            else
                performingAction = false;
        }
        else
        {
            performingAction = false;
        }

        if (iFrames > 0)
            iFrames -= Time.deltaTime;

        OnUpdate();

        if (!EqualityComparer<State>.Default.Equals(state, lastState) || firstFrame)
        {
            stateStart[Convert.ToInt32(state)]();

            lastState = state;

            firstFrame = false;
        }

        stateUpdate[Convert.ToInt32(state)]();
    }

    public void ChangeState(State newState)
    {
        state = newState;
    }
}
