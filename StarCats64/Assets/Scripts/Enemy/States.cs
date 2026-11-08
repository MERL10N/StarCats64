using UnityEngine;

public class IdleState : IState
{
    private readonly Enemy enemy;
    public override void Enter()
    {
        Debug.Log("Idle");
    }

    public override void Update()
    {
        if (enemy.CanSeeTarget())
        {
            enemy.stateMachine.ChangeState(new ChaseState());
        }
    }
    public override void Exit()
    {
    
    }
}

public class ChaseState : IState
{
    private readonly Enemy enemy;
    public override void Enter()
    {
        Debug.Log("Attack");
    }

    public override void Update()
    {
        if (enemy.DistanceToTarget() < 5f)
        {
            enemy.stateMachine.ChangeState(new AttackState());
        }
    }
    public override void Exit()
    {
    
    }
}


public class AttackState : IState
{
    public override void Enter()
    {
        Debug.Log("Attack");
    }

    public override void Update()
    {
    
    }
    public override void Exit()
    {
    
    }
}

