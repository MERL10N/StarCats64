using System;
using UnityEngine;
using UnityEngine.AI;

public class Enemy : MonoBehaviour
{
    public StateMachine stateMachine { get; private set; }
    [SerializeField] 
    private Transform target;

    private void Awake()
    {
        stateMachine = new StateMachine();
        stateMachine.ChangeState(new IdleState());
    }

    private void Update()
    {
        stateMachine.Update();
    }

    public bool CanSeeTarget() => DistanceToTarget() < 10f;
    public float DistanceToTarget() => Vector3.Distance(transform.position, target.position);

    public void DealDamage()
    {
        
    }
}