using System;
using UnityEngine;

public class EnemyDetections : MonoBehaviour
{
    public CustomEnemyTrigger detectionTrigger;
    public CustomEnemyTrigger attackTrigger;
    public CustomEnemyTrigger bodyTrigger;

    public event Action PlayerEnteredBody;

    [SerializeField] private LayerMask playerDetectionLayers;
    [SerializeField] private LayerMask floorDetectionLayers;
    [SerializeField] private LayerMask enemyDetectionLayers;
    [SerializeField] private float seeingRange = 5f;
    [SerializeField] private Vector2 rayOffset = new Vector2(0.25f, 0.25f);

    public bool playerInProximity;
    public bool playerInAttackRange;

    private void Awake()
    {
        detectionTrigger.EnteredTrigger += OnDetectionTriggerEnter;
        detectionTrigger.ExitedTrigger += OnDetectionTriggerExit;

        attackTrigger.EnteredTrigger += OnAttackTriggerEnter;
        attackTrigger.ExitedTrigger += OnAttackTriggerExit;

        bodyTrigger.EnteredTrigger += OnBodyTriggerEnter;
    }

    private void OnDetectionTriggerEnter(Collider2D collider)
    {
        if (collider.CompareTag("Player"))
            playerInProximity = true;
    }

    private void OnDetectionTriggerExit(Collider2D collider)
    {
        if (collider.CompareTag("Player"))
            playerInProximity = false;
    }

    private void OnAttackTriggerEnter(Collider2D collider)
    {
        if (collider.CompareTag("Player"))
            playerInAttackRange = true;
    }

    private void OnAttackTriggerExit(Collider2D collider)
    {
        if (collider.CompareTag("Player"))
            playerInAttackRange = false;
    }

    private void OnBodyTriggerEnter(Collider2D collider)
    {
        if (collider.CompareTag("Player"))
            PlayerEnteredBody?.Invoke();
    }

    // This method checks if the player is within the enemy's line of sight using raycasting.
    public bool IsPlayerSeen() 
    {
        int numberOfRays = 10;
        float angleStep = 15f;
        float startAngle = -angleStep * (numberOfRays - 1) / 2;

        Vector2 rayOrigin = transform.TransformPoint(rayOffset);

        int detectionLayerMask = playerDetectionLayers | floorDetectionLayers;

        for (int i = 0; i < numberOfRays; i++)
        {
            float angle = startAngle + angleStep * i;

            // direction based on the enemy's facing direction
            Vector2 direction = Quaternion.Euler(0, 0, angle) * (transform.localScale.x > 0 ? Vector2.right : Vector2.left);

            RaycastHit2D hit = Physics2D.Raycast(
                rayOrigin,
                direction,
                seeingRange,
                detectionLayerMask
            );

            if (hit.collider != null)
            {
                Debug.DrawRay(rayOrigin, direction * hit.distance, hit.collider.CompareTag("Player") ? Color.red : Color.blue);

                if (hit.collider.CompareTag("Player"))
                {
                    return true;
                }
            }
            else
            {
                Debug.DrawRay(rayOrigin, direction * seeingRange, Color.yellow);
            }
        }

        return false;
    }

    public bool EnemyCollidesWithEnemy()
    {
        Vector2 rayOrigin = transform.TransformPoint(new Vector2(0.25f, 0.5f));

        Vector2 rayDirection = transform.localScale.x > 0
            ? Vector2.right : Vector2.left;

        RaycastHit2D raycast = Physics2D.Raycast(rayOrigin, rayDirection, 0.25f, enemyDetectionLayers);

        Debug.DrawRay(rayOrigin, rayDirection * 0.25f, Color.red);

        // check if raycast does not see itself 
        if (this.gameObject == raycast.collider?.gameObject)
        {
            return false;
        }

        return raycast;
    }

    public bool EnemyCollidesWithWall()
    {
        Vector2 rayOrigin = transform.TransformPoint(new Vector2(0.25f, 0.5f));

        Vector2 rayDirection = transform.localScale.x > 0
            ? Vector2.right : Vector2.left;

        RaycastHit2D raycast = Physics2D.Raycast(rayOrigin, rayDirection, 0.25f, floorDetectionLayers);

        Debug.DrawRay(rayOrigin, rayDirection * 0.25f, Color.red);

        // check if raycast does not see itself 
        if (this.gameObject == raycast.collider?.gameObject)
        {
            return false;
        }
        return raycast;
    }

    public bool IsGroundAhead()
    {
        Vector2 rayOrigin = transform.TransformPoint(new Vector2(0.25f,0.10f));

        Vector2 rayDirection = transform.localScale.x > 0
            ? (Vector2.down + Vector2.right).normalized
            : (Vector2.down + Vector2.left).normalized;

        Debug.DrawRay(rayOrigin, rayDirection, Color.green);

        return Physics2D.Raycast(rayOrigin, rayDirection, 1f, floorDetectionLayers);
    }

    private void OnDestroy()
    {
        detectionTrigger.EnteredTrigger -= OnDetectionTriggerEnter;
        detectionTrigger.ExitedTrigger -= OnDetectionTriggerExit;

        attackTrigger.EnteredTrigger -= OnAttackTriggerEnter;
        attackTrigger.ExitedTrigger -= OnAttackTriggerExit;

        bodyTrigger.EnteredTrigger -= OnBodyTriggerEnter;
    }
}