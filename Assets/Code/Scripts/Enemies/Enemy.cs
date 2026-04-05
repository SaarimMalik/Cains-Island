using DG.Tweening;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics.Contracts;
using UnityEngine;
using UnityEngine.Events;

public enum EnemyType
{
    GroundEnemy1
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
    public PathNode[] pathNodes;
    public bool[] jumpRequired;
}

public abstract class Enemy<State> : MonoBehaviour where State : Enum
{
    public int ID;

    [HideInInspector] public Global g;

    [HideInInspector] public Rigidbody rb;
    [HideInInspector] public Collider solidCollider;
    [HideInInspector] public Collider triggerCollider;
    [HideInInspector] public SpriteRenderer spriteRenderer;
    [HideInInspector] public Transform spriteObject;

    [HideInInspector] public MonoBehaviour monoBehaviour;

    public EnemyType enemyType;

    public int hp;

    public State state;
    private State lastState;

    public UnityAction[] stateStart;
    public UnityAction[] stateUpdate;

    public bool performingAction { get; private set; }
    public EnemyAction currentAction;
    private Coroutine queuedEventAfterAction;
    private int lastQueuedEventPriority;

    public string actionTweenID;

    void Awake()
    {
        g = Global.Instance;

        rb = GetComponent<Rigidbody>();
        solidCollider = transform.GetChild(0).GetComponent<Collider>();
        triggerCollider = GetComponent<Collider>();

        spriteObject = transform.GetChild(1).transform;
        spriteRenderer = spriteObject.GetComponent<SpriteRenderer>();

        Physics.IgnoreCollision(solidCollider, g.player_movement.solidCollider);

        ID = g.game_manager.enemyIDCounter;
        g.game_manager.enemyIDCounter++;

        actionTweenID = $"ACTION_TWEEN_{ID}";
    }

    private void Start()
    {
        DefineStatesAndActions();

        OnSpawn();
    }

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
        }

        stateUpdate[Convert.ToInt32(state)]();

        lastState = state;
    }

    public void ChangeState(State newState)
    {
        state = newState;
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

    public FoundPath PathFindToPoint(Vector2 point, bool enemyAirBorne, float maxNodeDistance, Vector2 enemyOriginPoint, float enemyDistanceFromOriginLimit)
    {
        FoundPath path = new FoundPath();

        return path;
    }

    public abstract void DefineStatesAndActions();

    public abstract void OnSpawn();

    public abstract void OnUpdate();

    public abstract void OnHurt(int damage);

    public abstract IEnumerator OnDeath();
}
