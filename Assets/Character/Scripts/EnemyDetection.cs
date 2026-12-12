using Unity.VisualScripting;
using UnityEngine;

public class EnemyDetection : MonoBehaviour
{
    [SerializeField] private Camera cam;
    [SerializeField] private LayerMask enemyLayer;
    [SerializeField] private Transform targetEnemy;
    public Transform TargetEnemy => targetEnemy;

    private Vector3 movementDirection;

    private CharacterEntity characterEntity;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        characterEntity = GetComponentInParent<CharacterEntity>();

    }

    // Update is called once per frame
    void Update()
    {

        Vector3 forward = cam.transform.forward;

        forward.y = 0;

        forward.Normalize();

        movementDirection = forward;
        movementDirection = movementDirection.normalized;

        RaycastHit info;

        if (Physics.SphereCast(transform.position, 1f, movementDirection, out info, 10f, enemyLayer))
        {
            targetEnemy = info.collider.transform;
        }


    }

    private void OnDrawGizmos()
    {
        Gizmos.color = Color.red;
        Gizmos.DrawRay(transform.position, movementDirection * 10f);
        Gizmos.DrawWireSphere(transform.position + movementDirection * 10f, 1f);
        if (targetEnemy != null)
        {
            Gizmos.DrawWireSphere(targetEnemy.transform.position, 1f);
        }
    }
}
