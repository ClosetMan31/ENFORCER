using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerHealth : MonoBehaviour
{
    [Header("Health")]
    [SerializeField] private int maxHealth = 4;
    private int currentHealth;
    [Header("Game Logic")]
    [SerializeField] private bool isDead;
    void Start()
    {
        isDead = false;
        currentHealth = maxHealth; 
    }

    void Update()
    {
        
    }

    public void TakeDamage(int damage)
    {
        if (isDead) return;

        currentHealth -= damage;
        if (currentHealth <= 0)
        {
            currentHealth = 0;
            isDead = true;
        }
    }
    public void Heal(int amount)
    {
        if (isDead)
            return;

    }

}

