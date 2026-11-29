using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class NumballDetector : MonoBehaviour
{
    public HashSet<Numball> Numballs { get; private set; } = new();

    void OnTriggerEnter(Collider other)
    {
        Numball numball = other.GetComponent<Numball>();
        if (numball != null)
        {
            Numballs.Add(numball);
        }
    }

    void OnTriggerExit(Collider other)
    {
        Numball numball = other.GetComponent<Numball>();
        if (numball != null)
        {
            Numballs.Remove(numball);
        }
    }

    void CleanInvalidNumballs()
    {
        List<Numball> invalidNumballs = new();

        foreach (Numball numball in Numballs)
        {
            if (numball == null || !numball.isActiveAndEnabled)
            {
                invalidNumballs.Add(numball);
            }
        }

        if (invalidNumballs == null) return;

        foreach (Numball numball in invalidNumballs)
        {
            Numballs.Remove(numball);
        }
    }

    public Numball GetClosestNumball(Vector3 originPosition)
    {
        CleanInvalidNumballs();

        float closestDistance = Mathf.Infinity;
        Numball closestNumball = null;

        foreach (Numball numball in Numballs)
        {
            float distance = (numball.transform.position - originPosition).sqrMagnitude;
            if (distance < closestDistance)
            {
                closestDistance = distance;
                closestNumball = numball;
            }
        }

        return closestNumball;
    }

    public Numball GetRandomNumball()
    {
        CleanInvalidNumballs();

        if (Numballs.Count == 0) return null;

        int randomIndex = Random.Range(0, Numballs.Count);
        return Numballs.ElementAt(randomIndex);
    }

    public void RemoveNumball(Numball numball)
    {
        Numballs.Remove(numball);
    }
}
