using UnityEngine;

// This class allows me to generate perfect terrain via pure MATH.
// This class is NOT used in the final game!!!! It is editor-only despite being a MonoBehaviour.
// (there are pointless methods everywhere for learning purposes. I never generated terrain like this before!)

public class TerrainGenerator : MonoBehaviour
{
    [Header("DEPENDENCIES")]
    public Terrain terrain;
    public TerrainData terrainData;

    // quick getters
    int MapResolution => terrainData.heightmapResolution;   // integer x and y grid map resolution
    Vector3 MapScale => terrainData.heightmapScale;         // world-space distance between each x and y within grid map
    Vector3 Size => terrainData.size;                       // total size of terrain in world-space

    [Header("TERRAIN CONTROLS")]
    [Range(0.0f, 1.0f)]
    public float heightMultiplier = 0.0f;

    [ContextMenu("Log Terrain")]
    void LogTerrain()
    {
        Debug.Log(MapResolution);
        Debug.Log(MapScale);
        Debug.Log(Size);
    }

    [ContextMenu("Set Terrain Height")]
    void SetTerrainHeight()
    {
        // get data
        float[,] heights = new float[MapResolution, MapResolution];

        // set all points of the map
        for (int y = 0; y < MapResolution; y++)
        {
            for(int x = 0; x < MapResolution; x++)
            {
                // set height
                heights[y, x] = heightMultiplier;
            }
        }

        // finally, update terrain
        terrainData.SetHeights(0, 0, heights);
    }

    [ContextMenu("Create Ramp Terrain")]
    void CreateRampTerrain()
    {
        // get data
        float[,] heights = new float[MapResolution, MapResolution];

        // set all points of the map
        for (int y = 0; y < MapResolution; y++)
        {
            for (int x = 0; x < MapResolution; x++)
            {
                // calculate where the hell we are in world space
                float terrainX = x * MapScale.x;
                float terrainZ = y * MapScale.z;

                // set height
                heights[y, x] = terrainX / Size.x * heightMultiplier;
            }
        }

        // finally, update terrain
        terrainData.SetHeights(0, 0, heights);
    }

    [ContextMenu("Create Horizontal Wave Terrain")]
    void CreateHorizontalWaveTerrain()
    {
        // get data
        float[,] heights = new float[MapResolution, MapResolution];

        // set all points of the map
        for (int y = 0; y < MapResolution; y++)
        {
            for (int x = 0; x < MapResolution; x++)
            {
                // calculate where the hell we are in world space
                float terrainX = x * MapScale.x;
                float terrainZ = y * MapScale.z;

                // height of wave
                float angle = Mathf.Lerp(0f, Mathf.PI, terrainX / Size.x);

                // set height
                heights[y, x] = Mathf.Sin(angle) * heightMultiplier;
            }
        }

        // finally, update terrain
        terrainData.SetHeights(0, 0, heights);
    }

    [ContextMenu("Create Global Wave Terrain")]
    void CreateGlobalWaveTerrain()
    {
        // get data
        float[,] heights = new float[MapResolution, MapResolution];

        // set all points of the map
        for (int y = 0; y < MapResolution; y++)
        {
            for (int x = 0; x < MapResolution; x++)
            {
                // calculate where the hell we are in world space
                float terrainX = x * MapScale.x;
                float terrainZ = y * MapScale.z;

                // calculate height of wave
                float angleX = Mathf.Lerp(0f, Mathf.PI, terrainX / Size.x);
                float angleZ = Mathf.Lerp(0f, Mathf.PI, terrainZ / Size.z);

                // set height
                heights[y, x] = Mathf.Sin(angleX) * Mathf.Sin(angleZ) * heightMultiplier;
            }
        }

        // finally, update terrain
        terrainData.SetHeights(0, 0, heights);
    }
}
