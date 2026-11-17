using UnityEngine;
using UnityEngine.Pool;

public class IdleState : IState
{
    private readonly Enemy enemy;
    public IdleState(Enemy enemy)
    {
        this.enemy = enemy;
    }

    public void Enter()
    {
        Debug.Log("Idle");
        enemy.spriteRenderer.color = Color.green;
    }
    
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

        if (enemy.HealthManager.health <= 0)
        {
            enemy.stateMachine.ChangeState(new DeathState(enemy));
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
}


public class AttackState : IState
{
    private readonly Enemy enemy;

    public AttackState(Enemy enemy)
    {
        this.enemy = enemy;
    }
    public void Enter()
    {
        Debug.Log("Attack");
        enemy.spriteRenderer.color = Color.red;
    }
    
    public void Update()
    {
        enemy.FaceTarget();
        enemy.Shoot();

        if (enemy.HealthManager.health <= 0)
        {
            enemy.stateMachine.ChangeState(new DeathState(enemy));
        }
        
        if (enemy.DistanceToTarget() > 5f && enemy.DistanceToTarget() < 10f)
        {
            enemy.stateMachine.ChangeState(new ChaseState(enemy));
        }
        else if (enemy.DistanceToTarget() >= 10f)
        {
            enemy.stateMachine.ChangeState(new IdleState(enemy));
        }
    }
}

public class DeathState : IState 
{
    private readonly Enemy enemy;

    public DeathState(Enemy enemy)
    {
        this.enemy = enemy;
    }

    public void Enter()
    {
        Debug.Log("Death");
    }

    public void Update()
    {
        enemy.Dies();
    }

}

