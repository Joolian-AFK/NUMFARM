using System;
using UnityEngine;

public class PlayerHealth : MonoBehaviour
{
    [Header("ATTRIBUTES")]
    public int maxHealth = 100;
    public int Health { get; private set; }
    public bool healthUpgradeHeals = false;

    // to update UI
    public event Action<int, int> HealthChanged;

    void Start()
    {
        Health = maxHealth;
        HealthChanged?.Invoke(Health, maxHealth);
    }

    public void LoseHealth(int damage)
    {
        Health -= damage;
        if (Health <= 0)
        {
            Health = 0;

            // TODO: DIE IN THE FUTURE
        }

        HealthChanged?.Invoke(Health, maxHealth);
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
