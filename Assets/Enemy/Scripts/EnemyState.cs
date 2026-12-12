using UnityEngine;

public abstract class EnemyState 
{
    protected EnemyEntity enemy;
    public EnemyState(EnemyEntity enemy)
    {
        this.enemy = enemy;
    }
    public abstract void Action();
    public abstract EnemyState Transition();
    public abstract void OnEnter();
    public abstract void OnExit();

}
