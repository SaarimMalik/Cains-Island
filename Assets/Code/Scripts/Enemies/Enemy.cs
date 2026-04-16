using DG.Tweening;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics.Contracts;
using UnityEngine;
using UnityEngine.Events;

public enum EnemyType
{
    E1Troll,
    E2Flying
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
    [HideInInspector] public SpriteRenderer spriteRenderer;
    [HideInInspector] public Transform spriteObject;

    public EnemyType enemyType;
    public bool airEnemy;

    public int hp;

    public float enemyWidth;
    public float enemyHeight;

    public bool performingAction;
    public EnemyAction currentAction;
    public Coroutine queuedEventAfterAction;
    public int lastQueuedEventPriority;

    public bool pathfinding = false;
    public PathNode currentNode;

    public string actionTweenID;

    private void Awake()
    {
        g = Global.Instance;

        rb = GetComponent<Rigidbody>();
        solidCollider = transform.GetChild(0).GetComponent<Collider>();
        triggerCollider = GetComponent<Collider>();

        spriteObject = transform.GetChild(1).transform;
        spriteRenderer = spriteObject.GetComponent<SpriteRenderer>();

        Physics.IgnoreCollision(solidCollider, g.player_movement.solidCollider);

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
        }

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

        if (!enemyAirBorne)
        {
            PathNode startNode = GroundNodeClosestToPoint(transform.position - new Vector3(0, enemyHeight / 2f), 10000f);
            PathNode endNode = GroundNodeClosestToPoint(point, 10000f);

            if (startNode == null || endNode == null)
            {
                return null;
            }

            PathNode currentPathNode = startNode;

            int iterations = 0;
            while (currentPathNode != null && iterations < maxIterations)
            {
                currentPathNode = GroundNodeClosestToPoint(currentPathNode.position + g.math.AToB(currentPathNode.position, endNode.position).normalized, maxNodeDistance, currentPathNode);

                if (currentPathNode == endNode)
                {
                    path.pathNodes.Add(currentPathNode);
                    path.foundTarget = true;

                    break;
                }

                if (currentPathNode == null)
                    break;

                path.pathNodes.Add(currentPathNode);

                iterations++;
            }
        }
        else
        {
            PathNode startNode = AirNodeClosestToPoint(transform.position, 10000f);
            PathNode endNode = AirNodeClosestToPoint(point, 10000f);

            if (startNode == null || endNode == null)
            {
                return null;
            }

            PathNode currentPathNode = startNode;

            int iterations = 0;
            while (currentPathNode != null && iterations < maxIterations)
            {
                currentPathNode = AirNodeClosestToPoint(currentPathNode.position + g.math.AToB(currentPathNode.position, endNode.position).normalized, maxNodeDistance, currentPathNode);

                if (currentPathNode == endNode)
                {
                    path.pathNodes.Add(currentPathNode);
                    path.foundTarget = true;

                    break;
                }

                if (currentPathNode == null)
                    break;

                path.pathNodes.Add(currentPathNode);

                iterations++;
            }
        }

        return path;
    }

    public PathNode GroundNodeClosestToPoint(Vector2 point, float maxDistance, PathNode nodeToExclude = null)
    {
        float closestDistance = maxDistance;
        int closestIndex = -1;
        Vector3 p = (Vector3)point;

        for (int i = 0; i < g.current_room.groundNodes.Length; i++)
        {
            if (nodeToExclude != null)
            {
                if (nodeToExclude == g.current_room.groundNodes[i])
                    continue;
            }

            PathNode node = g.current_room.groundNodes[i];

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

    public PathNode AirNodeClosestToPoint(Vector2 point, float maxDistance, PathNode nodeToExclude = null)
    {
        float closestDistance = maxDistance;
        int closestIndex = -1;

        int firstLayerIndex = -1;
        int secondLayerIndex = -1;

        for (int i = 0; i < g.current_room.airNodesGroupedUp.Length; i++)
        {
            if (g.math.IsPointInRect(point, g.current_room.airNodeFirstLayerRects[i]))
            {
                firstLayerIndex = i;

                for (int j = 0; j < g.current_room.airNodesGroupedUp[i].Length; j++)
                {
                    if (g.math.IsPointInRect(point, g.current_room.airNodeSecondLayerRects[i][j]))
                    {
                        secondLayerIndex = j;

                        for (int k = 0; k < g.current_room.airNodesGroupedUp[i][j].Length; k++)
                        {
                            PathNode node = g.current_room.airNodesGroupedUp[i][j][k];

                            if (node == nodeToExclude)
                                continue;

                            float distance = Vector3.Distance(point, node.position);

                            if (distance < closestDistance)
                            {
                                closestDistance = distance;
                                closestIndex = k;
                            }
                        }

                        break;
                    }
                }

                break;
            }
        }

        if (closestIndex != -1)
            return g.current_room.airNodesGroupedUp[firstLayerIndex][secondLayerIndex][closestIndex];
        else
            return null;
    }

    public IEnumerator WalkToGroundNode(PathNode node, Transform footObject, float speed)
    {
        Vector2 direction = node.position.x < transform.position.x ? Vector2.left : Vector2.right;

        if (direction == Vector2.left)
        {
            spriteRenderer.flipX = false;
        }
        else
        {
            spriteRenderer.flipX = true;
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

    public IEnumerator FlyThroughPath(FoundPath path, float speed)
    {
        if (path == null || path.pathNodes.Count == 0)
            yield break;

        Vector2 velocityReference = Vector2.zero;
        int index = 0;

        while (index < path.pathNodes.Count)
        {
            Vector2 point = path.pathNodes[index].position;

            Vector2 toPoint = g.math.AToB(transform.position, point);

            Vector2 desiredVelocity = toPoint.normalized * speed;

            rb.linearVelocity = Vector2.SmoothDamp(rb.linearVelocity, desiredVelocity, ref velocityReference, 0.4f);

            if (toPoint.normalized.x > 0)
                spriteRenderer.flipX = true;
            else
                spriteRenderer.flipX = false;

            if (toPoint.magnitude < 1.35f)
                index++;

            yield return new WaitForFixedUpdate();
        }

        while (rb.linearVelocity.magnitude > 0.05f)
        {
            rb.linearVelocity *= 0.92f;
            yield return new WaitForFixedUpdate();
        }

        rb.linearVelocity = Vector2.zero;
    }

    public IEnumerator FlyToAirNode(PathNode node,  float speed)
    {
        Vector2 direction = g.math.AToB(transform.position, node.position).normalized;

        if (direction.x < 0)
        {
            spriteRenderer.flipX = false;
        }
        else
        {
            spriteRenderer.flipX = true;
        }

        while (Vector2.Distance(transform.position, node.position) > 0.35f)
        {
            Vector3 vel = rb.linearVelocity;
            Vector2 targetVel = direction * speed;
            vel = Vector2.MoveTowards(vel, targetVel, 80f * Time.fixedDeltaTime);
            rb.linearVelocity = vel;

            yield return new WaitForFixedUpdate();
        }

        rb.linearVelocity = Vector3.zero;

        currentNode = node;
    }
}

// This only handles the custom state logic.
public abstract class Enemy<State> : Enemy where State : Enum
{
    public State state;
    public State lastState;

    public UnityAction[] stateStart;
    public UnityAction[] stateUpdate;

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

        if (!EqualityComparer<State>.Default.Equals(state, lastState))
        {
            stateStart[Convert.ToInt32(state)]();

            lastState = state;
        }

        stateUpdate[Convert.ToInt32(state)]();
    }

    public void ChangeState(State newState)
    {
        state = newState;
    }
}
