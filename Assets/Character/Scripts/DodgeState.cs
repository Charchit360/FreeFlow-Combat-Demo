using UnityEngine;

public class DodgeState : State
{
    private CharacterDodgeComponent characterDodgeComponent;
    public DodgeState(CharacterEntity character, PlayerControls playerControls)
        : base(character, playerControls)
    {
        characterDodgeComponent = character.characterDodgeComponent;
    }



    public override void Action()
    {
        characterDodgeComponent.Dodging();
    }

    public override State Transition()
    {
        if (characterDodgeComponent.isDodgeCompleted && (playerControls.Player.Walk.ReadValue<Vector2>() != Vector2.zero && playerControls.Player.Sprint.IsPressed()))
        {
            return character.sprintState;
        }
        else if (characterDodgeComponent.isDodgeCompleted && playerControls.Player.Walk.ReadValue<Vector2>() != Vector2.zero)
        {
            return character.walkState;
        }
        else if (characterDodgeComponent.isDodgeCompleted && playerControls.Player.Walk.ReadValue<Vector2>() == Vector2.zero)
        {
            return character.idleState;
        }

        // return the next state (or null if no transition)
        return character.dodgeState;
    }

    public override void OnEnter()
    {
        characterDodgeComponent.isDodgeCompleted = false;
        character.animator.SetTrigger(character.isDodging);
        // initialization when entering dodge state
    }

    public override void OnExit()
    {
        // cleanup when exiting dodge state
    }
}
