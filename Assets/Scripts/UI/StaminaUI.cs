using UnityEngine.UI;
using UnityEngine;
using System.Collections;

public class StaminaUI : MonoBehaviour
{
    [Header("DEPENDENCIES")]
    public PlayerStamina stamina;   // where stamina values come from
    public Image gauge;             // stamina gauge

    [Header("ATTRIBUTES")]
    public Color normalColor = Color.cyan;
    public Color fatigueColor = Color.red;
    public float colorChangeDuration = 0.5f;

    Coroutine colorRoutine;

    void Start()
    {
        // automatically get references
        if (stamina == null) stamina = FindAnyObjectByType<PlayerStamina>();
    }

    void Update()
    {
        // gauge automatically updates every frame
        gauge.fillAmount = stamina.Stamina / stamina.maxStamina;
    }

    void SetFatigueColor() 
    {
        SetColor(fatigueColor, colorChangeDuration);
    }

    void SetNormalColor()
    {
        SetColor(Color.cyan, colorChangeDuration);
    }

    void SetColor(Color newColor, float duration)
    {
        if (colorRoutine != null) StopCoroutine(colorRoutine);
        colorRoutine = StartCoroutine(ColorRoutine(newColor, duration));
    }

    IEnumerator ColorRoutine(Color targetColor, float duration)
    {
        Color startColor = gauge.color;
        float time = 0f;
        
        while(time < duration)
        {
            time += Time.deltaTime;
            gauge.color = Color.Lerp(startColor, targetColor, time / duration);
            yield return null;
        }

        // end routine
        gauge.color = targetColor;
        colorRoutine = null;
    }

    // UI updates based on fatigue
    void OnEnable() { stamina.StaminaDepleted += SetFatigueColor; stamina.FatigueHealed += SetNormalColor; }
    void OnDisable() { stamina.StaminaDepleted -= SetFatigueColor; stamina.FatigueHealed -= SetNormalColor; }
}
