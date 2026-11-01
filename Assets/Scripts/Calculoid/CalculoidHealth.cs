using TMPro;
using UnityEngine;

public class CalculoidHealth : MonoBehaviour
{
    [Header("DEPENDENCIES")]
    public CalculoidAgent calculoid;
    public TextMeshPro healthText;

    [Header("ATTRIBUTES")]
    public int maxHealth = 100;
    int health;

    void Start()
    {
        health = maxHealth;
        UpdateText();
    }

    public void LoseHealth(int amount)
    {
        health -= amount;
        if (health <= 0)
        {
            health = 0;
            calculoid.Crash();
        }

        UpdateText();
    }

    public void SetHealth(int amount)
    {
        health = Mathf.Clamp(amount, 0, maxHealth);
        UpdateText();
    }

    public void UpgradeMaxHealth()
    {
        maxHealth += maxHealth / 2;
        UpdateText();
    }

    void UpdateText()
    {
        healthText.text = $"Health: {health}";
    }
}
