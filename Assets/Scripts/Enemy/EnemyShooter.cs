using UnityEngine;

public class EnemyShooter : MonoBehaviour
{
    [Header("Firing")]
    [SerializeField] private PlayerDetector detector;
    [SerializeField] private GameObject bulletPrefab;
    [SerializeField] private Transform firePoint;
    [SerializeField] private float fireCooldown = 1f;

    private float nextFireTime;

    private void Update()
    {
        if (!detector.canSeePlayer || Time.time < nextFireTime) return;

        Vector2 direction = (detector.targetPosition - (Vector2)firePoint.position).normalized;

        GameObject bullet = Instantiate(bulletPrefab, firePoint.position, Quaternion.identity);
        bullet.GetComponent<Bullet>().SetDirection(direction);

        nextFireTime = Time.time + fireCooldown;
    }
}
