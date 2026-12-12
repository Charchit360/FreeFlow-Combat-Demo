using System;
using UnityEngine;
using UnityEngine.InputSystem;

public class CharacterEntity : MonoBehaviour
{
    [Header("State")]
    [SerializeField] private State currentState;
    [SerializeField] private string currentStateName;
    private State initialState;
    private State nextState;

    [Header("States")]
    public IdleState idleState;
    public AttackState attackState;
    public WalkState walkState;
    public SprintState sprintState;
    public DodgeState dodgeState;



    [Header("Components")]
    public CharacterAttackComponent characterAttackComponent;
    
    public CharacterMoveComponent characterMoveComponent;

    public CharacterDodgeComponent characterDodgeComponent;


    [SerializeField] public Animator animator;

    #region Animation Parameters
    [HideInInspector]
    public int isWalking = Animator.StringToHash("isWalking");
    [HideInInspector]
    public int isAttacking = Animator.StringToHash("isAttacking");
    
    [HideInInspector]
    public int isSprinting = Animator.StringToHash("isSprinting");

    [HideInInspector]
    public int moveX = Animator.StringToHash("MoveX");
    [HideInInspector]
    public int moveY = Animator.StringToHash("MoveY");

    [HideInInspector]
    public int isDodging = Animator.StringToHash("isDodging");


    #endregion




    [Header("Input")]
    public PlayerControls playerControls;



    private void Awake()
    {
        //Set input
        playerControls = new PlayerControls();

        // Initialize states
        idleState = new IdleState(this, playerControls);

        attackState = new AttackState(this, playerControls);


        walkState = new WalkState(this, playerControls);


        sprintState = new SprintState(this, playerControls);

        dodgeState = new DodgeState(this, playerControls);




        // Set initial state
        initialState = idleState;
        currentState = initialState;
        currentStateName = currentState.GetType().Name;





    }


    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {

    }

    // Update is called once per frame
    void Update()
    {
        InputUpdate();
        
    }

    private void InputUpdate()
    {
        currentState.Action();
        //Transition Logic must reside inside each states Transition()
        nextState = currentState.Transition();


        if (nextState != currentState)
        {
            ChangeState(nextState);
        }

    }

       
    

    public void ChangeState(State state)
    {
        currentState.OnExit();
        currentState = state;
        currentStateName = currentState.GetType().Name;
        currentState.OnEnter();
    }






    private void OnEnable()
    {
        playerControls.Enable();

    }



    private void OnDisable()
    {
        playerControls.Disable();

    }
}
