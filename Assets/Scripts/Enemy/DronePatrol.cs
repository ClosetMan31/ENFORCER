using UnityEngine;
[RequireComponent(typeof(Rigidbody2D))]
public class DronePatrol : MonoBehaviour
{
    [Header("Patrol")]
    [SerializeField] private float speed = 2f;
    [SerializeField] private float patrolDistance = 10f;  
    [SerializeField] private LayerMask obstacleLayer;     
    [SerializeField] private float wallCheckDistance = 0.6f;

    private Rigidbody2D rb2d;
    private float startX;
    private int direction = 1;

    private void Awake()
    {
        rb2d = GetComponent<Rigidbody2D>();
        startX = transform.position.x;
    }

    private void FixedUpdate()
    {
        float offset = transform.position.x - startX;

        if (direction == 1 && offset >= patrolDistance)
            direction = -1;
        else if (direction == -1 && offset <= -patrolDistance)
            direction = 1;
        else if (Physics2D.Raycast(transform.position, Vector2.right * direction, wallCheckDistance, obstacleLayer))
            direction = -direction;

        rb2d.linearVelocity = new Vector2(direction * speed, 0f);

        Vector3 scale = transform.localScale;
        scale.x = Mathf.Abs(scale.x) * direction;
        transform.localScale = scale;
    }

    private void OnDrawGizmosSelected()
    {
        float center = Application.isPlaying ? startX : transform.position.x;
        Gizmos.color = Color.cyan;
        Gizmos.DrawLine(new Vector3(center - patrolDistance, transform.position.y, 0), new Vector3(center + patrolDistance, transform.position.y, 0));
    }
}
