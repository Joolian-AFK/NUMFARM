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

    [ContextMenu("Randomize Terrain")]
    public void RandomizeTerrain()
    {
        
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
