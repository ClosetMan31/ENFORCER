using UnityEngine;
public class Bullet : MonoBehaviour
{
   [SerializeField] private float speed = 15f;
   [SerializeField] private float lifeTime = 3f;
   [SerializeField] private int damage = 1;
   [SerializeField] private LayerMask hitLayer;

    private Vector2 direction;

    public void SetDirection(Vector2 dir)
    {
        direction = dir;
    }

    private void Start()
    {
        Destroy(gameObject, lifeTime);
    }

    private void Update()
    {
        transform.Translate(direction * speed * Time.deltaTime);
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        // sprawdzanie bitowe hit layera (enemy - 8)
        if ((hitLayer.value & (1 << collision.gameObject.layer)) == 0) return;
        Health health = collision.GetComponentInParent<Health>();
        if (health != null)
            health.TakeDamage(damage);

        Destroy(gameObject);
    }
}