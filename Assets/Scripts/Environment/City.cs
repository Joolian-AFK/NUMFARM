#if UNITY_EDITOR

using UnityEditor;
using UnityEngine;
using static CityBlock;

public class City : MonoBehaviour
{
    [Header("DEPENDENCIES")]
    public Transform cityParent;
    public GameObject roadPrefab;
    public GameObject housePrefab;
    public GameObject skyscraperPrefab;

    [Header("GRID")]
    public CityBlock[,] cityGrid;                     // the city grid itself

    [Header("RANDOMIZATION")]
    public Vector2Int[] citySizes = {                 // how big the city grid can be through randomization
        new(20, 20), new(40, 20), new(60, 20), 
        new(40, 40), new(40, 60), 
        new(60, 60)
    };                                      
    public int blockDistance = 50;                    // size of each block in the grid

    [ContextMenu("Generate City")]
    void GenerateCity()
    {
        RemoveCity();

        // generate grid with random size
        Vector2Int size = citySizes[Random.Range(0, citySizes.Length)];
        cityGrid = new CityBlock[size.y, size.x];

        // now fill the grid with randomized city blocks
        for (int y = 0; y < size.y; y++)
        {
            for (int x = 0; x < size.x; x++)
            {
                Type[] types = (Type[])System.Enum.GetValues(typeof(Type));
                Type randomType = types[Random.Range(0, types.Length)];

                CityBlock cityBlock = new() { type = randomType };
                cityGrid[y, x] = cityBlock;
            }
        }

        // we have the grid, so spawn everything inside of it
        for (int y = 0; y < size.y; y++)
        {
            for (int x = 0; x < size.x; x++)
            {
                Vector3 worldSpaceLocation = GridToWorldSpace(size, y, x);
                GameObject cityBlockObject;

                switch(cityGrid[y, x].type)
                {
                    case Type.Empty:
                        cityBlockObject = (GameObject)PrefabUtility.InstantiatePrefab(roadPrefab, cityParent);
                        cityBlockObject.transform.position = worldSpaceLocation;
                        cityBlockObject.GetComponent<CityRoad>().Initialize();
                        break;

                    case Type.Road:
                        cityBlockObject = (GameObject) PrefabUtility.InstantiatePrefab(roadPrefab, cityParent);
                        cityBlockObject.transform.position = worldSpaceLocation;
                        cityBlockObject.GetComponent<CityRoad>().Initialize();
                        break;

                    case Type.House:
                        cityBlockObject = (GameObject)PrefabUtility.InstantiatePrefab(housePrefab, cityParent);
                        cityBlockObject.transform.position = worldSpaceLocation;
                        cityBlockObject.GetComponent<CityHouse>().Initialize();
                        break;

                    case Type.Skyscraper:
                        cityBlockObject = (GameObject)PrefabUtility.InstantiatePrefab(skyscraperPrefab, cityParent);
                        cityBlockObject.transform.position = worldSpaceLocation;
                        cityBlockObject.GetComponent<CitySkyscraper>().Initialize();
                        break;
                }
            }
        }
    }

    Vector3 GridToWorldSpace(Vector2Int size, int x, int y)
    {
        // get coordinates on the grid
        Vector3Int gridCoordinates = new(x - size.x / 2, 0, y - size.y / 2);

        // now calculate position in world space
        return transform.position + blockDistance * gridCoordinates;
    }

    [ContextMenu("Remove City")]
    void RemoveCity()
    {
        while (cityParent.childCount > 0)
        {
            DestroyImmediate(cityParent.GetChild(0).gameObject);
        }
    }
}

#endif