using UnityEngine;

public enum NubbieHintType
{
    GeneratorNearMe,            // lead Nubbie to generator near itself
    GeneratorNearCalculoid,     // lead Nubbie to generator near calculoid
    GeneratorNearPlayer         // lead Nubbie to generator near the Player
}

[System.Serializable]
public class NubbieHint
{
    public NubbieHintType type;
    [Range(1, 100)] public int chance;
}
