using UnityEngine;

public class EnemyEntity : MonoBehaviour
{
    
    private EnemyState currentState;
    [SerializeField] private string currentStateName;

    private EnemyState initState;
    private EnemyState nextState;

    #region States
    public EnemyIdleState IdleState;
    public EnemyMoveState MoveState;

    [SerializeField] private Animator animator;
    public Animator GetAnimator => animator;

    [SerializeField] private EnemyMoveComponent enemyMoveComponent;
    public EnemyMoveComponent GetEnemyMoveComponent => enemyMoveComponent;
    [SerializeField] private CharacterEntity characterEntity;
    public CharacterEntity GetCharacter => characterEntity;


    public bool canMove = false;
 
    [SerializeField] private bool isDead = false;

    #region Animation Parameters
    private int isMoving = Animator.StringToHash("isMoving");
    public int IsMoving => isMoving;
    #endregion
    #endregion
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        IdleState = new EnemyIdleState(this);
        MoveState = new EnemyMoveState(this);
        initState = IdleState;
        currentState = initState;
        currentStateName = currentState.GetType().Name;
    }

    // Update is called once per frame
    void Update()
    {
        if (!isDead)
        {
            currentState.Action();
            nextState = currentState.Transition();
            if(nextState!= currentState)
            {
                ChangeState(nextState);
            }
            LookTowardsPLayer();

            
        }
    }
    private void LookTowardsPLayer()
    {
        Vector3 toPlayer = characterEntity.transform.position - transform.position;
        toPlayer.y = 0f;

        Quaternion targetRot = Quaternion.LookRotation(toPlayer);
        transform.rotation = Quaternion.RotateTowards(
            transform.rotation, targetRot,360f * Time.deltaTime);
        
    }
    private void ChangeState(EnemyState nextState)
    {
        currentState.OnExit();
        currentState = nextState;
        currentStateName = currentState.GetType().Name;
        currentState.OnEnter();
    }

    

}
