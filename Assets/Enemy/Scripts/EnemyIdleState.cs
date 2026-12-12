using UnityEngine;

public class EnemyIdleState : EnemyState
{
    public EnemyIdleState(EnemyEntity enemy) : base(enemy)
    {
    }

    public override void Action()
    {
        
    }

    public override void OnEnter()
    {

    }

    public override void OnExit()
    {
       
    }

    public override EnemyState Transition()
    {
        if (enemy.canMove)
        {
            return enemy.MoveState;
        }
        return enemy.IdleState;
    }
}
