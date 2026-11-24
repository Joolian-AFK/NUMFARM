using UnityEngine;

public class NumballManager : MonoBehaviour
{
    [Header("REFERENCES")]
    public GameObject numballPrefab;
    public NumballParticlesManager particlesManager;

    [Header("ATTRIBUTES")]
    public int maxNumballs = 100;                   // number of maximum allowed balls
    public Vector2Int numberRange = new(1, 100);   // range from minimum to maximum numball value

    // minimum and maximum Numball attributes based on value
    public Vector2 scaleRange = new(1.0f, 5.0f);
    public Vector2 weightRange = new(0f, 1f);

    // pooling
    Numball[] numballPool;
    int poolIndex = -1;

    void Start()
    {
        numballPool = new Numball[maxNumballs];

        // spawn pool of inactive Numballs
        for (int i = 0; i < maxNumballs; i++)
        {
            GameObject numballObject = Instantiate(numballPrefab, transform.position, Quaternion.identity, transform);
            Numball numball = numballObject.GetComponent<Numball>();
            numball.SetManager(this, particlesManager);
            numballPool[i] = numball;
            numball.Despawn();
        }
    }

    public Numball SpawnNumball(int value, Vector3 position, Vector3 direction, float force, Rigidbody parent = null)
    {
        // advance index and wrap-around
        poolIndex += 1;
        if (poolIndex >= maxNumballs) poolIndex = 0;

        // spawn numball
        numballPool[poolIndex].Spawn(position, value, direction, force, parent);
        return numballPool[poolIndex];
    }

    // CONVERTING NUMBER INTO VISUAL PROPERTIES OF NUMBALL
    public Vector3 NumberToScale(int number)
    {
        float scale = Mathf.InverseLerp(numberRange.x, numberRange.y, number);
        float scaleValue = Mathf.Lerp(scaleRange.x, scaleRange.y, scale);
        return new(scaleValue, scaleValue, scaleValue);
    }

    public Color NumberToColor(int number)
    {
        float hue = Mathf.InverseLerp(numberRange.x, numberRange.y, number);
        return Color.HSVToRGB(hue, 0.5f, 0.5f);
    }

    public float NumberToWeight(int number)
    {
        float weight = Mathf.InverseLerp(numberRange.x, numberRange.y, number);
        float weightValue = Mathf.Lerp(weightRange.x, weightRange.y, weight);
        return weightValue;
    }
}
