using KevinIglesias;
using UnityEngine;

public class CharacterDodgeComponent : MonoBehaviour
{
    public bool isDodgeCompleted = false;
    private PlayerControls playerControls;
    private Vector2 input;
    [SerializeField] private float rotationSpeed;
    [SerializeField] private CharacterEntity characterEntity;
    [SerializeField] private Camera mainCamera;


    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        playerControls = characterEntity.playerControls;
    }

    // Update is called once per frame
    void Update()
    {

    }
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

    private void RotateTowardMovement(Vector3 moveDirection)
    {
        if (moveDirection.sqrMagnitude < 0.001f) return;

        Quaternion targetRot = Quaternion.LookRotation(moveDirection);
        transform.rotation = Quaternion.Slerp(transform.rotation, targetRot, rotationSpeed * Time.deltaTime);
    }
    public void DodgeCompleted()
    {
        isDodgeCompleted = true;
    }
    public void Dodging()
    {
        input = playerControls.Player.Walk.ReadValue<Vector2>();
        Vector3 move = GetCameraRelativeMove(input);
        RotateTowardMovement(move);

    }
}
