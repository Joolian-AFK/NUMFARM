using System;
using System.Collections;
using UnityEngine;

public class PlayerHealth : MonoBehaviour
{
    [Header("ATTRIBUTES")]
    public int maxHealth = 100;
    public int Health { get; private set; }
    public bool healthUpgradeHeals = false;
    public float invincibilityDuration = 0.25f;

    bool isInvincible = false;

    // to update UI
    public event Action<int, int> HealthChanged;
    public event Action Damaged;
    public event Action Died;

    void Start()
    {
        Health = maxHealth;
        HealthChanged?.Invoke(Health, maxHealth);
    }

    public void LoseHealth(int damage)
    {
        if (isInvincible) return;

        Health -= damage;
        if (Health <= 0)
        {
            Health = 0;
            Died?.Invoke();
        }

        isInvincible = true;
        StartCoroutine(InvincibilityRoutine());

        Damaged?.Invoke();
        HealthChanged?.Invoke(Health, maxHealth);
    }

    IEnumerator InvincibilityRoutine()
    {
        yield return new WaitForSeconds(invincibilityDuration);
        isInvincible = false;
    }

    public void GainHealth(int healing)
    {
        Health += healing;
        if (Health > maxHealth)
        {
            Health = maxHealth;
        }

        HealthChanged?.Invoke(Health, maxHealth);
    }

    public void UpgradeHealth(int upgrade)
    {
        maxHealth += upgrade;
        if (healthUpgradeHeals) GainHealth(upgrade);

        HealthChanged?.Invoke(Health, maxHealth);
    }
}
