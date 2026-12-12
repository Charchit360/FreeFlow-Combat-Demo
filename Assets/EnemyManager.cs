using UnityEngine;

public class EnemyManager : MonoBehaviour
{
    [SerializeField] private Transform playerTransform;
    [SerializeField] private Transform[] enemyTransforms;

    [Header("Circle")]
    [SerializeField] private float radius = 4f;
    [SerializeField] private float minRadius = 1.5f;              // never closer than this

    [Header("Noise")]
    [SerializeField, Range(0f, 0.8f)] private float angleNoise = 0.4f;  // fraction of the gap between enemies
    [SerializeField] private float radiusNoise = 0.75f;                // metres closer / further

    private Vector3[] slotOffsets;   // each enemy's position relative to the player

    void Start()
    {
        BuildSlots();
        PlaceEnemies();
    }

    private void BuildSlots()
    {
        int count = enemyTransforms.Length;
        slotOffsets = new Vector3[count];

        float step = 360f / count;                    // even gap between enemies
        float startAngle = Random.Range(0f, 360f);    // rotate the whole ring randomly each play

        for (int i = 0; i < count; i++)
        {
            // Even angle + a random nudge that stays inside this enemy's slice
            float angle = startAngle + i * step;
            angle += Random.Range(-0.5f, 0.5f) * step * angleNoise;

            // Random distance in / out
            float r = Mathf.Max(radius + Random.Range(-radiusNoise, radiusNoise), minRadius);

            // Angle → direction on the ground (0° = +Z, going clockwise seen from above)
            float rad = angle * Mathf.Deg2Rad;
            slotOffsets[i] = new Vector3(Mathf.Sin(rad), 0f, Mathf.Cos(rad)) * r;
        }
    }

    private void PlaceEnemies()
    {
        Vector3 center = playerTransform.position;

        for (int i = 0; i < enemyTransforms.Length; i++)
        {
            Transform enemy = enemyTransforms[i];

            Vector3 pos = center + slotOffsets[i];
            pos.y = enemy.position.y;                 // keep each enemy's own ground height
            enemy.position = pos;

            // Face the player (yaw only)
            Vector3 lookDir = center - pos;
            lookDir.y = 0f;
            if (lookDir.sqrMagnitude > 0.001f)
                enemy.rotation = Quaternion.LookRotation(lookDir);
        }
    }

    private void OnDrawGizmosSelected()
    {
        if (playerTransform == null) return;

        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(playerTransform.position, radius);

        if (slotOffsets == null) return;
        Gizmos.color = Color.cyan;
        foreach (Vector3 offset in slotOffsets)
            Gizmos.DrawSphere(playerTransform.position + offset, 0.2f);
    }
}
