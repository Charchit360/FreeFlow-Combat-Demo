using UnityEngine;

public class IdleState : State    // Default State
{
    public IdleState(CharacterEntity character, PlayerControls playerControls) : base(character, playerControls) { }


    public override void Action()
    {
        //Debug.Log("Performing idle action");
    }

    public override State Transition()
    {
        if (playerControls.Player.Attack.WasPressedThisFrame())
        {
            return character.attackState;
        }
        else if (playerControls.Player.Walk.ReadValue<Vector2>() != Vector2.zero && playerControls.Player.Sprint.IsPressed())
        {
            return character.sprintState;
        }
        else if (playerControls.Player.Walk.ReadValue<Vector2>() != Vector2.zero)
        {
            return character.walkState;
        }
        else if (playerControls.Player.Dodge.IsPressed())
        {
            return character.dodgeState;
        }
       

        return character.idleState;
    }

    public override void OnEnter()
    {
        //Debug.Log("Entered Idle State");

    }

    public override void OnExit()
    {

        //Debug.Log("Exit Idle State");

    }
}
