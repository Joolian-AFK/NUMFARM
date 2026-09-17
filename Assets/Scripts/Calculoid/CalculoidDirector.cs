using UnityEngine;

public class CalculoidDirector : MonoBehaviour
{
    [Header("DEPENDENCIES")]
    public PlayerMovement player;               // aware of where player is
    public NumballGenerator[] allGenerators;    // aware of all generators in the map
    public Transform numballParent;             
}
