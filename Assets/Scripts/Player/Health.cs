using System.Collections;
using System;
using UnityEngine;

public class Health : MonoBehaviour
{
    [Header("Health")]
    [SerializeField] private int maxHealth = 4;

    [Header("Health Options")]
    [SerializeField] private float invincibilityTime = 0f;
    [SerializeField] private bool destroyOnDeath = false;

    private bool isInvincible;
    public int CurrentHealth { get; private set; }
    public int MaxHealth => maxHealth;
    public bool IsDead { get; private set; }

    public event Action<int, int> OnHealthChanged;
    public event Action OnDeath;


    private void Awake()
    {
        CurrentHealth = maxHealth;
    }

    public void TakeDamage(int damage)
    {
      if (IsDead || isInvincible || damage <= 0) return;

        CurrentHealth = Mathf.Max(CurrentHealth - damage, 0);
        if (OnHealthChanged != null) OnHealthChanged.Invoke(CurrentHealth, maxHealth);

        if (CurrentHealth == 0)
        {
            Die();
            return;
        }
        if (invincibilityTime > 0f)
            StartCoroutine(InvincibilityRoutine());
    }

    public bool Heal(int amount)
    {
        if (IsDead || amount <= 0 || CurrentHealth >= maxHealth)
            return false;

        CurrentHealth = Mathf.Min(CurrentHealth + amount, maxHealth);
        if (OnHealthChanged != null) OnHealthChanged.Invoke(CurrentHealth, maxHealth);
        
        return true;
    }

    private void Die()
    {
        IsDead = true;
        if (OnDeath != null) OnDeath.Invoke();

        if (destroyOnDeath)
            Destroy(gameObject);
    }

    private IEnumerator InvincibilityRoutine()
    {
        isInvincible = true;
        yield return new WaitForSeconds(invincibilityTime);
        isInvincible = false;
    }
}