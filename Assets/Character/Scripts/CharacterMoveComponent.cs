using Unity.Cinemachine;
using UnityEngine;
using UnityEngine.Splines.Interpolators;

public class CharacterMoveComponent : MonoBehaviour
{

    [SerializeField] private float walkSpeed;
    [SerializeField] private float sprintSpeed;
    [SerializeField] private float rotationSpeed;

    [SerializeField] private CharacterController controller;
    [SerializeField] private CharacterEntity characterEntity;
    [SerializeField] private Camera mainCamera;
   

    private PlayerControls playerControls;

    private Vector2 input;

    void Start()
    {
        playerControls = characterEntity.playerControls;
    }


    // Returns a world-space movement vector derived from raw 2D input,
    // projected onto the camera's horizontal forward and right axes

    private Vector3 GetCameraRelativeMove(Vector2 rawInput)
    {
        Vector3 camForward = mainCamera.transform.forward;
        camForward.y = 0f;
        camForward.Normalize();

        Vector3 camRight = mainCamera.transform.right;
        camRight.y = 0f;
        camRight.Normalize();

        return camForward * rawInput.y + camRight * rawInput.x;
    }
    private void FaceCameraForward()
    {
        Vector3 camForward = mainCamera.transform.forward;
        camForward.y = 0f;
        if (camForward.sqrMagnitude < 0.001f) return;

        Quaternion targetRot = Quaternion.LookRotation(camForward);
        transform.rotation = Quaternion.Slerp(transform.rotation, targetRot, rotationSpeed * Time.deltaTime);
    }

    // Smoothly rotates the character to face the given movement direction.

    private void RotateTowardMovement(Vector3 moveDirection)
    {
        if (moveDirection.sqrMagnitude < 0.001f) return;

        Quaternion targetRot = Quaternion.LookRotation(moveDirection);
        transform.rotation = Quaternion.Slerp(transform.rotation, targetRot, rotationSpeed * Time.deltaTime);
    }

    // Called from Action inside WalkState
    public void CharacterWalking()
    {
        input = playerControls.Player.Walk.ReadValue<Vector2>();
        Vector3 move = GetCameraRelativeMove(input);
        FaceCameraForward();
        //controller.Move(move * walkSpeed * Time.deltaTime);
        UpdateAnimatorMovement(move);
        
    }

    // Called from Action inside SprintState
    public void CharacterSprinting()
    {
        input = playerControls.Player.Walk.ReadValue<Vector2>();
        Vector3 move = GetCameraRelativeMove(input);
        //controller.Move(move * sprintSpeed * Time.deltaTime);
        RotateTowardMovement(move);
    }
    
    private void UpdateAnimatorMovement(Vector3 worldMove)
    {
        // Project world-space move into the character's own local space
        Vector3 local = transform.InverseTransformDirection(worldMove);
        characterEntity.animator.SetFloat(characterEntity.moveX, local.x, 0.1f, Time.deltaTime);
        characterEntity.animator.SetFloat(characterEntity.moveY, local.z, 0.1f, Time.deltaTime);
    }
    private void OnAnimatorMove()
    {
        if (Time.deltaTime <= 0f) return;

        controller.SimpleMove(characterEntity.animator.deltaPosition / Time.deltaTime);
    }
}
