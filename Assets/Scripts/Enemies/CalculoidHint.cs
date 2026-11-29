using UnityEngine;

public enum CalculoidHintType
{
    PlayerWhereabouts,          // lead Calculoid towards the player
    // PlayerNearArea,             // lead Calculoid to an area near the player
    CollectNumballsNearby,      // lead Calculoid to a nearby generator
    CollectNumballsNearPlayer   // lead Calculoid to a generator near the player
}

[System.Serializable]
public class CalculoidHint
{
    public CalculoidHintType type;
    [Range(1, 100)] public int chance;
}
