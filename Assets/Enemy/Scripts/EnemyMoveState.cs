using UnityEngine;

public class EnemyMoveState : EnemyState
{
    private EnemyMoveComponent enemyMoveComponent;
    private float stopDistance = 1f;
    private bool stopMoving = false;
    public EnemyMoveState(EnemyEntity enemy) : base(enemy)
    {
        enemyMoveComponent = enemy.GetEnemyMoveComponent;
    }

    public override void Action()
    {
        Vector3 distanceToPlayer = enemy.GetCharacter.transform.position - enemy.transform.position;
        float currentDistanceToPlayer = distanceToPlayer.magnitude;
        if(currentDistanceToPlayer <= stopDistance)
        {
            stopMoving = true;
        }
    }

    public override void OnEnter()
    {
        stopMoving = false;
        enemy.GetAnimator.SetBool(enemy.IsMoving, true);

    }

    public override void OnExit()
    {
        enemy.GetAnimator.SetBool(enemy.IsMoving, false);
        enemy.canMove = false;
    }

    public override EnemyState Transition()
    {
        if (stopMoving)
        {
            return enemy.IdleState;
        }
        return enemy.MoveState;
    }
}
