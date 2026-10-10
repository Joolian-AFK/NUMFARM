using System.Collections.Generic;
using UnityEngine;

// to save the scene after instantiating vegetation
#if UNITY_EDITOR
using UnityEditor.SceneManagement;
#endif

public class TerrainGenerator : MonoBehaviour
{
    [Header("DEPENDENCIES")]
    public Terrain terrain;
    public TerrainData terrainData;
    [Header("")]
    public Transform treeParent;
    public GameObject[] treePrefabs;
    [Header("")]
    public Transform grassParent;
    public GameObject[] grassPrefabs;

    [Header("TERRAIN")]
    public List<TerrainFeature> features;                   // all parts of the terrain, defined from inspector

    [Header("RANDOMIZATION")]
    public Vector2Int numberOfRandomFeatures = new(5, 10);
    public Vector2 radiusRange = new(50f, 250f);
    public Vector2 heightRange = new(0.1f, 0.5f);
    public bool excludeHills = false;
    public bool excludeMountains = false;
    public bool excludeDepressions = false;
    public bool excludeCraters = true;

    [Header("TREES")]
    public int numberOfTrees;

    [Header("GRASS")]
    public int numberOfGrass;

    // quick getters
    int MapResolution => terrainData.heightmapResolution;   // integer x and y grid map resolution
    Vector3 MapScale => terrainData.heightmapScale;         // world-space distance between each x and y within grid map

    [ContextMenu("Generate Terrain")]
    public void GenerateTerrain()
    {
        // get data
        float[,] heights = new float[MapResolution, MapResolution];

        // set all points of the map
        for (int y = 0; y < MapResolution; y++)
        {
            for (int x = 0; x < MapResolution; x++)
            {
                heights[y, x] = 0.5f;                                   // flatten what's already there first
                Vector2 point = new(x * MapScale.x, y * MapScale.z);    // calculate where we are
                
                foreach (TerrainFeature feature in features)            // now all features contribute to height of this point
                {
                    heights[y, x] += feature.GetHeightAt(point);
                }

                heights[y, x] = Mathf.Clamp(heights[y, x], 0f, 1f);     // and clamp height to avoid errors
            }
        }

        // finally, apply generation to terrain
        terrainData.SetHeights(0, 0, heights);
    }

    [ContextMenu("Randomize Current Features")]
    public void RandomizeCurrentFeatures()
    {
        foreach (TerrainFeature feature in features)
        {
            Vector2 randomLocation = GetRandomXZ();

            feature.x = randomLocation.x;
            feature.z = randomLocation.y;

            feature.height = Random.Range(feature.heightRange.x, feature.heightRange.y);
            feature.radius = Random.Range(feature.radiusRange.x, feature.radiusRange.y);
        }

        GenerateTerrain();
        PromptToSave();
    }

    [ContextMenu("Generate New Features")]
    public void GenerateNewFeatures()
    {
        features.Clear();
        int numFeatures = Random.Range(numberOfRandomFeatures.x, numberOfRandomFeatures.y);

        for(int i = 0; i < numFeatures; i++)
        {
            // create a new random feature
            TerrainFeature newFeature = new();

            // set random type
            int numberOfTypes = System.Enum.GetValues(typeof(TerrainFeature.TerrainType)).Length;
            newFeature.type = (TerrainFeature.TerrainType) Random.Range(0, numberOfTypes);

            // set random location
            Vector2 randomLocation = GetRandomXZ();
            newFeature.x = randomLocation.x;
            newFeature.z = randomLocation.y;

            // set random attributes
            newFeature.height = Random.Range(heightRange.x, heightRange.y);
            newFeature.radius = Random.Range(radiusRange.x, radiusRange.y);

            // exclude terrain types
            if (excludeCraters)
            {
                while (newFeature.type == TerrainFeature.TerrainType.crater)
                {
                    newFeature.type = (TerrainFeature.TerrainType)Random.Range(0, numberOfTypes);
                }
            }

            if (excludeDepressions)
            {
                while (newFeature.type == TerrainFeature.TerrainType.depression)
                {
                    newFeature.type = (TerrainFeature.TerrainType)Random.Range(0, numberOfTypes);
                }
            }

            if (excludeHills)
            {
                while (newFeature.type == TerrainFeature.TerrainType.hill)
                {
                    newFeature.type = (TerrainFeature.TerrainType)Random.Range(0, numberOfTypes);
                }
            }

            if (excludeMountains)
            {
                while (newFeature.type == TerrainFeature.TerrainType.mountain)
                {
                    newFeature.type = (TerrainFeature.TerrainType)Random.Range(0, numberOfTypes);
                }
            }

            // add it to list of features
            features.Add(newFeature);
        }

        GenerateTerrain();
        PromptToSave();
    }

    [ContextMenu("Generate Trees")]
    public void GenerateTrees()
    {
        RemoveTrees();

        for (int i = 0; i < numberOfTrees; i++)
        {
            // get random position on terrain
            Vector3 randomPosition = GetRandomPositionOnTerrain();

            // randomize rotation
            Quaternion randomRotation = Quaternion.Euler(0f, Random.Range(0f, 360f), 0f);

            // create tree
            Instantiate(treePrefabs[Random.Range(0, treePrefabs.Length)], randomPosition, randomRotation, treeParent);
        }

        PromptToSave();
    }

    [ContextMenu("Generate Grass")]
    public void GenerateGrass()
    {
        RemoveGrass();

        for (int i = 0; i < numberOfGrass; i++)
        {
            // get random position in world space
            Vector3 randomPosition = GetRandomPositionOnTerrain();

            // randomize rotation
            Quaternion randomRotation = Quaternion.Euler(0f, Random.Range(0f, 360f), 0f);

            // create tree
            Instantiate(grassPrefabs[Random.Range(0, grassPrefabs.Length)], randomPosition, randomRotation, grassParent);
        }

        PromptToSave();
    }

    float GetHeightAt(Vector2 point)
    {
        float height = 0.5f;

        foreach (TerrainFeature feature in features)            // now all features contribute to height of this point
        {
            height += feature.GetHeightAt(point);
        }

        height = Mathf.Clamp(height, 0f, 1f);     // and clamp height to avoid errors

        return height;
    }

    Vector3 GetRandomPositionOnTerrain()
    {
        // randomize position on terrain
        float randomX = Random.Range(0f, terrainData.size.x);
        float randomZ = Random.Range(0f, terrainData.size.z);
        float terrainY = GetHeightAt(new(randomX, randomZ)) * terrainData.size.y;

        // get random position in world space
        Vector3 randomPosition = new Vector3(randomX, terrainY, randomZ) + terrain.transform.position;
        return randomPosition;
    }

    Vector2 GetRandomXZ()
    {
        // randomize position on terrain
        float randomX = Random.Range(0f, terrainData.size.x);
        float randomZ = Random.Range(0f, terrainData.size.z);

        return new(randomX, randomZ);
    }

    [ContextMenu("Remove Grass")]
    public void RemoveGrass()
    {
        for (int i = grassParent.childCount - 1; i >= 0; i--)
        {
            DestroyImmediate(grassParent.GetChild(i).gameObject);
        }

        PromptToSave();
    }

    [ContextMenu("Remove Trees")]
    public void RemoveTrees()
    {
        for (int i = treeParent.childCount - 1; i >= 0; i--)
        {
            DestroyImmediate(treeParent.GetChild(i).gameObject);
        }

        PromptToSave();
    }

    void PromptToSave()
    {
        #if UNITY_EDITOR
        EditorSceneManager.MarkSceneDirty(gameObject.scene);
        #endif
    }
}
