using TMPro;
using UnityEngine;

public class QuotaUI : MonoBehaviour
{
    [Header("DEPENDENCIES")]
    public Quota quota;
    public TextMeshProUGUI quotaMesh;

    // subscription to quota updates
    void OnEnable() { quota.QuotaUpdate += OnQuotaUpdate; }
    void OnDisable() { quota.QuotaUpdate -= OnQuotaUpdate; }

    // update text based on quota updates
    void OnQuotaUpdate(int filledQuota, int targetQuota)
    {
        quotaMesh.text = $"QUOTA\n{filledQuota} / {targetQuota}";
    }
}
