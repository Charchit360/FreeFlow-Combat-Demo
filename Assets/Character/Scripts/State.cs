
public abstract class State
{
    protected CharacterEntity character;
    protected PlayerControls playerControls;

    public State(CharacterEntity character, PlayerControls playerControls)
    {
        this.character = character;
        this.playerControls = playerControls;
    }

    public abstract void Action();
    public abstract State Transition();
    public abstract void OnEnter();
    public abstract void OnExit();

}
