using UnityEngine;

public class ChaseState : IState
{
    private readonly Enemy enemy;

    public ChaseState(Enemy enemy)
    {
        this.enemy = enemy;
    }
    public void Enter()
    {
        //enemy.spriteRenderer.color = Color.yellow;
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

        if (enemy.healthManager.GetHealth() <= 0)
        {
            enemy.stateMachine.ChangeState(new DeathState(enemy));
        }

        if (enemy.DistanceToTarget() <= 5f)
        {
            enemy.stateMachine.ChangeState(new AttackState(enemy));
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
        //enemy.spriteRenderer.color = Color.red;
    }
    
    public void Update()
    {
        enemy.FaceTarget();
        enemy.Shoot();

        if (enemy.healthManager.GetHealth() <= 0)
        {
            enemy.stateMachine.ChangeState(new DeathState(enemy));
        }
        
        if (enemy.DistanceToTarget() > 5f)
        {
            enemy.stateMachine.ChangeState(new ChaseState(enemy));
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
    }

    public void Update()
    {
        enemy.Dies();
    }
}

