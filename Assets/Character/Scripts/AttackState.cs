using Unity.VisualScripting.Antlr3.Runtime.Tree;
using UnityEngine;
using UnityEngine.InputSystem;

public class AttackState : State
{
    private CharacterAttackComponent characterAttackComponent;
    
    // Constructor
    public AttackState(CharacterEntity character, PlayerControls playerControls) : base(character, playerControls)
    {
        characterAttackComponent = character.characterAttackComponent;
        characterAttackComponent.playerControls = playerControls;
    }

    public override void Action()
    {

    }

    public override State Transition()
    {
        if (characterAttackComponent.isComboInitiated && characterAttackComponent.ComboExit)
        {
            ComboTransition();
            return character.attackState;
        }
        else if(characterAttackComponent.isAttackCompleted)
        {
            return character.idleState;
        }

        return character.attackState;
    }

    public override void OnEnter()
    {
        Debug.Log("Entered Attack State");
        characterAttackComponent.ResetAttackFlags();
        character.animator.SetTrigger(character.isAttacking);
        characterAttackComponent.MoveTowardsEnemy();


    }

    public override void OnExit()
    {
        Debug.Log("Exit Attack State");
        character.animator.ResetTrigger(character.isAttacking);

    }

    private void ComboTransition()
    {
        characterAttackComponent.ResetAttackFlags();
        character.animator.SetTrigger(character.isAttacking);
        characterAttackComponent.MoveTowardsEnemy();
    }
}
