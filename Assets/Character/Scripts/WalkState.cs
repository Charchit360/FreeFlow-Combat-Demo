using System.Net.Http.Headers;
using UnityEngine;
using UnityEngine.InputSystem;

public class WalkState : State
{
    private CharacterMoveComponent characterMoveComponent;

    public WalkState(CharacterEntity character, PlayerControls playerControls) : base(character, playerControls)
    {
        characterMoveComponent = character.characterMoveComponent;
    }


    public override void Action()
    {
        //Debug.Log("Performing walk action");
        characterMoveComponent.CharacterWalking();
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
        else if (playerControls.Player.Walk.ReadValue<Vector2>() != Vector2.zero && playerControls.Player.Sprint.IsPressed())
        {
            return character.sprintState;
        }
        else if (playerControls.Player.Walk.ReadValue<Vector2>() == Vector2.zero)
        {
            return character.idleState;
        }

        
         return character.walkState;
    }


    public override void OnEnter()
    {
        //Debug.Log("Entered Walk State");
        character.animator.SetBool(character.isWalking, true);
    }

    public override void OnExit()
    {
        //Debug.Log("Exit Walk State");
        character.animator.SetBool(character.isWalking, false);

    }


}


