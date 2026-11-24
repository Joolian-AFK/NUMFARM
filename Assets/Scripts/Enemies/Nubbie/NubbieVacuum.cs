using System;
using System.Collections;
using UnityEngine;

public class NubbieVacuum : MonoBehaviour
{
    public Transform nubbieCenter;
    public NumballDetector nearbyDetector;
    public EnemyInventory inventory;

    Coroutine vacuumRoutine;

    WaitForSeconds vacuumWait = new(0.25f);

    public LayerMask obstructionLayer;

    public event Action VacuumStarted;
    public event Action VacuumStopped;

    bool vacuumActive = false;

    public void Activate()
    {
        if (vacuumActive) return;
        vacuumActive = true;

        if (vacuumRoutine != null) StopCoroutine(vacuumRoutine);
        vacuumRoutine = StartCoroutine(VacuumRoutine());

        VacuumStarted?.Invoke();
    }

    public void Deactivate()
    {
        if (!vacuumActive) return;
        vacuumActive = false;

        if (vacuumRoutine != null) StopCoroutine(vacuumRoutine);

        VacuumStopped?.Invoke();
    }

    bool IsObstructed(Transform something)
    {
        Vector3 direction = something.position - nubbieCenter.position;
        float distance = direction.magnitude;
        direction.Normalize();

        return Physics.Raycast(nubbieCenter.position, direction, distance, obstructionLayer);
    }

    IEnumerator VacuumRoutine()
    {
        while(true)
        {
            yield return vacuumWait;

            Numball numball = nearbyDetector.GetRandomNumball();
            
            if (numball != null && !IsObstructed(numball.transform) && numball.Absorbable)
            {
                nearbyDetector.RemoveNumball(numball);
                numball.Absorb(nubbieCenter);
                inventory.Gain(numball);
            }
        }
    }
}
