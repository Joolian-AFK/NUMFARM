#if UNITY_EDITOR

using UnityEngine;
using UnityEditor;

public class Forest : MonoBehaviour
{
    [Header("DEPENDENCIES")]
    public GameObject treePrefab;
    public Transform treeParent;

    [Header("ATTRIBUTES")]
    public int numberOfTrees = 100;
    public float forestSize = 200f;

    [ContextMenu("Generate Trees")]
    void GenerateTrees()
    {
        RemoveTrees();

        int currentNumber = 0;
        while(currentNumber < numberOfTrees)
        {
            currentNumber++;

            // randomize location of tree
            Vector3 treeLocation = transform.position + Random.insideUnitSphere * forestSize;
            treeLocation.y = transform.position.y;

            // instantiate tree
            GameObject treeObject = (GameObject) PrefabUtility.InstantiatePrefab(treePrefab, treeParent);
            treeObject.transform.position = treeLocation;

            treeObject.GetComponent<ForestTree>().RandomizeParameters();
        }
    }

    [ContextMenu("Remove Trees")]
    void RemoveTrees()
    {
        while(treeParent.childCount > 0)
        {
            DestroyImmediate(treeParent.GetChild(0).gameObject);
        }
    }
}

#endif