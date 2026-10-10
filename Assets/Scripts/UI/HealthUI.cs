using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class HealthUI : MonoBehaviour
{
    [Header("DEPENDENCIES")]
    public PlayerHealth health;
    public Image healthbar;
    public TextMeshProUGUI healthNumber;

    void Start()
    {
        // automatically get references
        if (health == null) health = FindAnyObjectByType<PlayerHealth>();
    }

    void UpdateHealth(int health, int maxHealth)
    {
        healthbar.fillAmount = (float) health / maxHealth;
        healthNumber.text = health.ToString();
    }

    // respond to health changes
    void OnEnable() { health.HealthChanged += UpdateHealth; }
    void OnDisable() { health.HealthChanged -= UpdateHealth; }
}
