using UnityEngine;

[CreateAssetMenu(fileName = "Sound Data", menuName = "Scriptable Objects/Sound Data")]
public class SoundData : ScriptableObject
{
    public AudioClip[] clips;

    [Space(5)]

    [Range(0f, 1f)]
    public float[] volumes = { 1f };

    [Range(-3f, 3f)]
    public float[] pitches = { 1f };
}
