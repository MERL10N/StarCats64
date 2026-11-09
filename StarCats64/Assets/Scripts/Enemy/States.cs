using UnityEngine;

public class IdleState : IState
{
    private readonly Enemy enemy;
    public IdleState(Enemy enemy)
    {
        this.enemy = enemy;
    }
    // ReSharper disable Unity.PerformanceAnalysis
    public void Enter()
    {
        Debug.Log("Idle");
        enemy.spriteRenderer.color = Color.green;
    }

    // ReSharper disable Unity.PerformanceAnalysis
    public void Update()
    {
        if (enemy.DistanceToTarget() > 5f && enemy.DistanceToTarget() < 10f)
        {
            enemy.stateMachine.ChangeState(new ChaseState(enemy));
        }
        else if (enemy.DistanceToTarget() < 5f)
        {
            enemy.stateMachine.ChangeState(new AttackState(enemy));
        }
    }
    public void Exit()
    {
    
    }
}

public class ChaseState : IState
{
    private readonly Enemy enemy;

    public ChaseState(Enemy enemy)
    {
        this.enemy = enemy;
    }
    public void Enter()
    {
        Debug.Log("Chase");
        enemy.spriteRenderer.color = Color.yellow;
    }

    // ReSharper disable Unity.PerformanceAnalysis
    public void Update()
    {
        enemy.FaceTarget();
        if (enemy.target)
        {
            enemy.transform.position = Vector3.MoveTowards(
                enemy.transform.position,
                       enemy.target.position, 
                enemy.moveSpeed * Time.deltaTime);
            
        }

        if (enemy.DistanceToTarget() <= 5f)
        {
            enemy.stateMachine.ChangeState(new AttackState(enemy));
        }
        else if (enemy.DistanceToTarget() >= 10f)
        {
            enemy.stateMachine.ChangeState(new IdleState(enemy));
        }
    }
    public void Exit()
    {
    
    }
}


public class AttackState : IState
{
    private readonly Enemy enemy;

    public AttackState(Enemy enemy)
    {
        this.enemy = enemy;
    }
    // ReSharper disable Unity.PerformanceAnalysis
    public void Enter()
    {
        Debug.Log("Attack");
        enemy.spriteRenderer.color = Color.red;
    }

    // ReSharper disable Unity.PerformanceAnalysis
    public void Update()
    {
        enemy.FaceTarget();
        enemy.Shoot();
        if (enemy.DistanceToTarget() > 5f && enemy.DistanceToTarget() < 10f)
        {
            enemy.stateMachine.ChangeState(new ChaseState(enemy));
        }
        else if (enemy.DistanceToTarget() >= 10f)
        {
            enemy.stateMachine.ChangeState(new IdleState(enemy));
        }
    }
    public void Exit()
    {
    
    }
}

