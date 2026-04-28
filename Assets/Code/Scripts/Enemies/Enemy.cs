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

        playing = false;
    }

    private IEnumerator Run()
    {
        playing = true;

        yield return action();

        Stop();
    }
}

public class PathNode
{
    public Vector2 position;
    public bool airNode;

    public bool active = true;
    public PathNode[] airNodeNeighbors;
}

public class FoundPath
{
    public List<PathNode> pathNodes;

    public bool foundTarget = false;
}

// The generic enemy class you reference in other scripts. Includes almost all generic behavior, with the exception being the custom states logic.
public abstract class Enemy : MonoBehaviour
{
    public int ID;

    [HideInInspector] public Global g;

    [HideInInspector] public Rigidbody rb;
    [HideInInspector] public Collider solidCollider;
    [HideInInspector] public Collider triggerCollider;
    [HideInInspector] public Transform meshObject;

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

        meshObject = transform.GetChild(1).transform;

        Physics.IgnoreCollision(solidCollider, g.player_stateManager.playerCollider);

        enemyWidth = solidCollider.bounds.size.x;
        enemyHeight = solidCollider.bounds.size.y;

        ID = g.game_manager.enemyIDCounter;
        g.game_manager.enemyIDCounter++;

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
            currentNode = GroundNodeClosestToPoint((Vector2)transform.position + new Vector2(0, -enemyHeight / 2f), 1f);
        else
            currentNode = AirNodeClosestToPoint((Vector2)transform.position, 1f);

        foreach (Enemy e in g.current_room.enemiesInRoom)
        {
            Physics.IgnoreCollision(solidCollider, e.solidCollider);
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
        hp -= damage;

        if (hp > 0)
        {
            OnHurt(damage);
        }
        else
        {
            Debug.Log("I died");
            StartCoroutine(Death());
        }
    }

    private IEnumerator Death()
    {
        yield return StartCoroutine(OnDeath());

        Destroy(gameObject);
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

    public FoundPath FindPathToPoint(Vector2 point, bool enemyAirBorne, float maxNodeDistance, int maxIterations)
    {
        FoundPath path = new FoundPath();
        path.pathNodes = new List<PathNode>();

        PathNode startNode = null;
        PathNode endNode = null;

        if (enemyAirBorne)
        {
            startNode = AirNodeClosestToPoint(transform.position, 10000f);
            endNode = AirNodeClosestToPoint(point, 10000f);
        }
        else
        {
            startNode = GroundNodeClosestToPoint(transform.position - new Vector3(0, enemyHeight / 2f), 10000f);
            endNode = GroundNodeClosestToPoint(point, 10000f);
        }

        if (startNode == null || endNode == null)
        {
            return null;
        }

        PathNode currentPathNode = startNode;

        path.pathNodes.Add(currentPathNode);

        int iterations = 0;
        while (currentPathNode != null && iterations < maxIterations)
        {
            if (enemyAirBorne)
            {
                float lowestDistance = 1000f;
                int closestIndex = 0;

                Vector2 dir = g.math.AToB(currentPathNode.position, point).normalized;
                Vector2 targetPoint = currentPathNode.position + dir * 100f;

                for (int i = 0; i < currentPathNode.airNodeNeighbors.Length; i++)
                {
                    if (currentPathNode.airNodeNeighbors[i] == endNode)
                    {
                        closestIndex = i;
                        break;
                    }

                    float dist = Vector2.Distance(targetPoint, currentPathNode.airNodeNeighbors[i].position);

                    if (dist < lowestDistance)
                    {
                        lowestDistance = dist;
                        closestIndex = i;
                    }
                }

                currentPathNode = currentPathNode.airNodeNeighbors[closestIndex];
            }
            else
            {
                currentPathNode = GroundNodeClosestToPoint(currentPathNode.position + g.math.AToB(currentPathNode.position, endNode.position).normalized, maxNodeDistance, path.pathNodes.ToArray());
            }

            if (currentPathNode == endNode)
            {
                path.pathNodes.Add(currentPathNode);
                path.foundTarget = true;

                break;
            }

            if (currentPathNode == null)
                break;

            if (currentPathNode != startNode)
                path.pathNodes.Add(currentPathNode);

            iterations++;
        }

        return path;
    }

    public PathNode GroundNodeClosestToPoint(Vector2 point, float maxDistance, PathNode[] nodesToExclude = null)
    {
        float closestDistance = maxDistance;
        int closestIndex = -1;
        Vector3 p = (Vector3)point;

        for (int i = 0; i < g.current_room.groundNodes.Length; i++)
        {
            PathNode node = g.current_room.groundNodes[i];

            if (nodesToExclude != null)
            {
                if (nodesToExclude.Contains(node))
                    continue;
            }

            float distance = Vector3.Distance(p, node.position);

            if (distance < closestDistance)
            {
                closestDistance = distance;
                closestIndex = i;
            }
        }

        if (closestIndex != -1)
            return g.current_room.groundNodes[closestIndex];
        else
            return null;
    }

    public PathNode AirNodeClosestToPoint(Vector2 point, float maxDistance, PathNode[] nodesToExclude = null)
    {
        float closestDistance = maxDistance;
        int closestIndex = -1;
        Vector3 p = (Vector3)point;

        for (int i = 0; i < g.current_room.airNodes.Length; i++)
        {
            PathNode node = g.current_room.airNodes[i];

            if (nodesToExclude != null)
            {
                if (nodesToExclude.Contains(node))
                    continue;
            }

            float distance = Vector3.Distance(p, node.position);

            if (distance < closestDistance)
            {
                closestDistance = distance;
                closestIndex = i;
            }
        }

        if (closestIndex != -1)
            return g.current_room.airNodes[closestIndex];
        else
            return null;
    }

    public IEnumerator WalkToGroundNode(PathNode node, Transform footObject, float speed)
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

        while (Vector2.Distance(footObject.position, node.position) > 0.35f)
        {
            if (node.position.y > footObject.position.y + 0.2f)
            {
                transform.DOJump(node.position + new Vector2(1f * direction.x, enemyHeight / 2f), 1f, 1, 0.5f).SetEase(Ease.Linear);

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
