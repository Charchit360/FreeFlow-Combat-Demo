using DG.Tweening;
using Unity.VisualScripting;
using UnityEngine;

public class EnemyMoveComponent : MonoBehaviour
{
    [SerializeField] private float walkSpeed;
    [SerializeField] private float chargeSpeed;
    [SerializeField] private float retreatSpeed;
    [SerializeField] private float rotationSpeed;
    [SerializeField] private CharacterController controller;
    [SerializeField] private EnemyEntity enemyEntity;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }
    
    private void MoveTowardsCharacter()
    {
      
    }
    private void OnAnimatorMove()
    {
        if (Time.deltaTime <= 0f) return;

        controller.SimpleMove(enemyEntity.GetAnimator.deltaPosition / Time.deltaTime);
    }
}
