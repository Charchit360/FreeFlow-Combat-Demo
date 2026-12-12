using UnityEngine;
using UnityEngine.InputSystem;

public class SprintState : State
{
    private CharacterMoveComponent characterMoveComponent;

    public SprintState(CharacterEntity character, PlayerControls playerControls) : base(character, playerControls)
    {
        characterMoveComponent = character.characterMoveComponent;
    }

    public override void Action()
    {
        //Debug.Log("Performing sprint action");
        characterMoveComponent.CharacterSprinting();

    }

    public override State Transition()
    {
        if (playerControls.Player.Attack.IsPressed())
        {
            return character.attackState;
        }
        else if (playerControls.Player.Dodge.IsPressed())
        {
            return character.dodgeState;
        }

        else if (playerControls.Player.Walk.ReadValue<Vector2>() != Vector2.zero && !playerControls.Player.Sprint.IsPressed())
        {
            return character.walkState;
        }

        else if ((playerControls.Player.Walk.ReadValue<Vector2>() == Vector2.zero && !playerControls.Player.Sprint.IsPressed()) || (playerControls.Player.Walk.ReadValue<Vector2>() == Vector2.zero && playerControls.Player.Sprint.IsPressed()))
        {
            return character.idleState;
        }

        return character.sprintState;
    }
    public override void OnEnter()
    {
        //Debug.Log("Entered Sprint State");
        character.animator.SetBool(character.isSprinting, true);
        

    }

    public override void OnExit()
    {
        //Debug.Log("Exit Sprint State");
        character.animator.SetBool(character.isSprinting, false);
      

    }
}
