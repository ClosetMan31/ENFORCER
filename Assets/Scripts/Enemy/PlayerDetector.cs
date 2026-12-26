using TMPro;
using UnityEngine;
using static UnityEngine.UI.Image;

public class PlayerDetector : MonoBehaviour
{
    [Header("Detection")]
    [SerializeField] private float detectionRange = 8f;
    [SerializeField] private LayerMask playerLayer;
    [SerializeField] private LayerMask obstacleLayer; 
    [SerializeField] private Transform eyes;

    private Vector2 visionOrigin => eyes != null ? (Vector2)eyes.position : (Vector2)transform.position;
    public bool canSeePlayer { get; private set; }
    public Vector2 targetPosition { get; private set; }

    private void Update()
    {
        canSeePlayer = false;

        Collider2D hit = Physics2D.OverlapCircle(visionOrigin, detectionRange, playerLayer);
        if (hit == null) return;

        Vector2 targetPos = hit.bounds.center;

        // sciany
        if (Physics2D.Linecast(visionOrigin, targetPos, obstacleLayer)) return;

        targetPosition = targetPos;
        canSeePlayer = true;
    }

    //TEST SCENA
    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(visionOrigin, detectionRange);
    }
}
