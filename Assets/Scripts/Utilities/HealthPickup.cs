using UnityEngine;

public class HealthPickup : MonoBehaviour
{
    [SerializeField] private int healAmount = 1;
    [SerializeField] private AudioClip pickupSound; // audio source do dodania

    private void OnTriggerEnter2D(Collider2D other)
    {
        Debug.Log("Trigger: " + other.name);
        PlayerHealth health = other.GetComponentInParent<PlayerHealth>();
        if (health == null) return;

        if (health.Heal(healAmount))
        {
            //if (pickupSound != null)
               // AudioSource.PlayClipAtPoint(pickupSound, transform.position);

        }
       Destroy(gameObject);
    }
}