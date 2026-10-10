using System;
using UnityEngine;

public class Quota : MonoBehaviour
{
    [Header("DEPENDENCIES")]
    public QuotaOrb quotaVoid;

    [Header("ATTRIBUTES")]
    public int filledQuota = 0;
    public int targetQuota = 100;

    bool won = false;
    public event Action<int, int> QuotaUpdate;

    void Start()
    {
        // initial quota update so UI can sync
        QuotaUpdate?.Invoke(filledQuota, targetQuota);
    }

    public void Fill(int number)
    {
        // fill quota
        filledQuota += number;

        if (filledQuota >= targetQuota)
        {
            // do not exceed max quota
            filledQuota = targetQuota;

            // win game
            if (!won)
            {
                won = true;
                Win();
            }
        }

        // quota updated for anyone listening (like the UI)
        QuotaUpdate.Invoke(filledQuota, targetQuota);
    }

    public void Win()
    {
        quotaVoid.Satisfy();
        Debug.Log("Wow! You won!!!!!");
    }
}
