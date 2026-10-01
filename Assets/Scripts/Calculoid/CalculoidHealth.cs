using UnityEngine;

public class CalculoidHealth : MonoBehaviour
{
    [Header("DEPENDENCIES")]
    public CalculoidAgent calculoid;

    [Header("ATTRIBUTES")]
    public int maxHealth = 100;
    int health;

    void Start()
    {
        health = maxHealth;
    }

    public void LoseHealth(int amount)
    {
        health -= amount;
        if (health <= 0)
        {
            health = 0;
            calculoid.Crash();
        }
    }
}
