using UnityEngine;

public class Spike : MonoBehaviour
{
    [SerializeField] private int damageAmount = 1;
    [SerializeField] private AudioClip hitSound; // audio source do dodania

    private void OnTriggerEnter2D(Collider2D other)
    {
        Debug.Log("Trigger: " + other.name);
        PlayerHealth health = other.GetComponentInParent<PlayerHealth>();
        if (health == null) return;

        health.TakeDamage(damageAmount);
            if (hitSound != null)
        {
                // AudioSource.PlayClipAtPoint(pickupSound, transform.position);
        }
        Destroy(gameObject);
       
    }
}