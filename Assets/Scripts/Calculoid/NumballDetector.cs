using System.Collections.Generic;
using UnityEngine;

public class NumballDetector : MonoBehaviour
{
    HashSet<Numball> numballs = new();

    void OnTriggerEnter(Collider other)
    {
        Numball numball = other.GetComponent<Numball>();
        if (numball != null)
        {
            Debug.Log("Numball Detected");
            numballs.Add(numball);
        }
    }

    void OnTriggerExit(Collider other)
    {
        Numball numball = other.GetComponent<Numball>();
        if (numball != null)
        {
            Debug.Log("Numball Exited");
            numballs.Remove(numball);
        }
    }

    public Numball GetClosestNumball(Vector3 originPosition)
    {
        float closestDistance = Mathf.Infinity;
        Numball closestNumball = null;

        foreach (Numball numball in numballs)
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

    public void RemoveNumball(Numball numball)
    {
        numballs.Remove(numball);
    }
}
