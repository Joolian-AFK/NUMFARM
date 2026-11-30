using System;
using UnityEngine;

public class Quota : MonoBehaviour
{
    [Header("ATTRIBUTES")]
    public int filledQuota = 0;
    public int targetQuota = 100;

    bool fulfilled = false;

    public event Action<int, int> QuotaUpdate;
    public event Action Fulfilled;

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
            if (!fulfilled)
            {
                fulfilled = true;
                Fulfilled?.Invoke();
            }
        }

        // quota updated for anyone listening (like the UI)
        QuotaUpdate.Invoke(filledQuota, targetQuota);
    }
}
