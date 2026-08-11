using System.Collections.Generic;
using UnityEngine;
public class StateController : MonoBehaviour
{
    public State currentState;
    public State remainState;
    public int patrolDirection = 1;
    public Dictionary<StateDecision, float> decisionTimers = new Dictionary<StateDecision, float>();
    public SpriteRenderer sprite;
    public Vector3 hoverTarget;
    public float lastHoverTargetTime;
    public Vector3 spawnPosition;
    public Vector3 currentPatrolTarget;

    void Start()
    {
        spawnPosition = transform.position;

        if (currentState == null)
        {
            Debug.LogError($"{gameObject.name}: StateController has no currentState assigned.");
            return;
        }
        currentState.Initialize(this);
    }
    void Update()
    {
        sprite.flipX = patrolDirection < 0 ? true : false;
        currentState.Execute(this);
        currentState.CheckTransitions(this);
    }
    public void TransitionToState(State nextState)
    {
        if (nextState != remainState)
        {
            currentState.End(this);
            currentState = nextState;
            currentState.Initialize(this);
        }
    }
}