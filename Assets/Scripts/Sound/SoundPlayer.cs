using UnityEngine;

public class SoundPlayer : MonoBehaviour
{
    public static SoundPlayer Global;

    [Header("DEPENDENCIES")]
    public GameObject sourcePrefab;

    [Header("ATTRIBUTES")]
    public int poolSize = 25;
    int poolIndex = 0;

    // pool of audio sources
    AudioSource[] sources;

    void Awake()
    {
        Global = this;
    }

    void Start()
    {
        // create sources
        sources = new AudioSource[poolSize];

        for (int i = 0; i < poolSize; i++)
        {
            // store all sources
            GameObject sourceObject = Instantiate(sourcePrefab, transform);
            sources[i] = sourceObject.GetComponent<AudioSource>();
        }
    }

    // 3D sound
    public void Play(SoundData sound, Vector3 soundPosition)
    {
        // apply sound on an audiosource
        AudioSource freeSource = GetFreeSource();
        ApplyAttributes(freeSource, sound);

        // make the sound fully 3D
        freeSource.spatialBlend = 1.0f;
        freeSource.panStereo = 0.0f;
        freeSource.transform.position = soundPosition;

        // finally, play the damn sound
        freeSource.Play();
    }

    // global sound
    public void Play(SoundData sound, float panning = 0.0f)
    {
        // apply sound on an audiosource
        AudioSource freeSource = GetFreeSource();
        ApplyAttributes(freeSource, sound);

        // make the sound global and pan it if needed
        freeSource.spatialBlend = 0.0f;
        freeSource.panStereo = panning;

        // finally, play the damn sound
        freeSource.Play();
    }

    void ApplyAttributes(AudioSource source, SoundData sound)
    {
        // assign audio clip
        if (sound.clips.Length == 1) source.clip = sound.clips[0];
        else source.clip = sound.clips[Random.Range(0, sound.clips.Length)];

        // assign volume
        if (sound.volumes.Length == 1) source.volume = sound.volumes[0];
        else source.volume = sound.volumes[Random.Range(0, sound.volumes.Length)];

        // assign pitch
        if (sound.pitches.Length == 1) source.pitch = sound.pitches[0];
        else source.pitch = sound.pitches[Random.Range(0, sound.pitches.Length)];
    }

    // gets free audio source within pool
    AudioSource GetFreeSource()
    {
        AudioSource freeSource = sources[poolIndex];
        int tries = 0;

        // find a source that isn't playing sound
        while (freeSource.isPlaying && tries < poolSize)
        {
            tries++;

            poolIndex++;
            if (poolIndex == poolSize) poolIndex = 0;    // wrap-around to start

            freeSource = sources[poolIndex];
        }

        // prepare next source
        poolIndex++;
        if (poolIndex == poolSize) poolIndex = 0;        // wrap-around to start

        return freeSource;
    }


}
