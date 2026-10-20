#if UNITY_EDITOR

using UnityEditor;
using UnityEngine;

public class Maze : MonoBehaviour
{
    [Header("DEPENDENCIES")]
    public GameObject wallPrefab;
    public Transform mazeParent;

    [Header("ATTRIBUTES")]
    public int numberOfPaths = 3;                   // number of pathfinders that will dig through the maze to create it
    public Vector2Int stepDistances = new(2, 4);    // how far the pathfinder can travel each step, leads to longer corridors
    public float tileSize = 2.5f;                   // tile size in world space
    public Vector2Int mazeSize = new(25, 25);       // size of grid
    
    bool[,] pathGrid;
    Vector2Int mazeCenter;
    Vector2Int pathfinderPosition;

    [ContextMenu("Generate Maze")]
    void GenerateMaze()
    {
        // create the maze grid
        pathGrid = new bool[mazeSize.y, mazeSize.x];
        mazeCenter = new(mazeSize.x / 2, mazeSize.y / 2);

        // clear previous maze
        ClearMaze();

        // mark paths versus walls
        MarkPaths();

        // now generate the walls
        GenerateWalls();
    }

    void MarkPaths()
    {
        for (int path = 0; path < numberOfPaths; path++)
        {
            // prepare for pathfinder movement through grid
            pathfinderPosition = mazeCenter;
            pathGrid[mazeCenter.y, mazeCenter.x] = true;
            bool exitFound = false;

            while (!exitFound)
            {
                // pathfinder moves in a random direction for an amount of steps
                int direction = Random.Range(0, 4);                 // direction (up, down, left, right)
                int steps = Chance.RandomInRange(stepDistances);    // distance in tiles

                for (int step = 0; step < steps; step++)
                {
                    switch (direction)
                    {
                        case 0: pathfinderPosition.x++; break;      // right
                        case 1: pathfinderPosition.x--; break;      // left
                        case 2: pathfinderPosition.y++; break;      // up
                        case 3: pathfinderPosition.y--; break;      // down
                    }

                    // mark this tile as a path
                    pathGrid[pathfinderPosition.y, pathfinderPosition.x] = true;

                    // found an exit, so end loop
                    if (HasFoundExit(pathfinderPosition))
                    {
                        exitFound = true;
                        step = steps;
                    }
                }
            }
        }
    }

    [ContextMenu("Generate Walls Only")]
    void GenerateWalls()
    {
        // travel through maze and spawn walls where tiles were not marked
        for (int y = 0; y < mazeSize.y; y++)
        {
            for (int x = 0; x < mazeSize.x; x++)
            {
                if (!pathGrid[y, x])
                {
                    GameObject mazeWall = (GameObject) PrefabUtility.InstantiatePrefab(wallPrefab, mazeParent);
                    mazeWall.transform.position = GridToWorld(x, y);
                }
            }
        }
    }

    [ContextMenu("Clear Maze")]
    void ClearMaze()
    {
        // delete all children
        while (mazeParent.childCount > 0)
            DestroyImmediate(mazeParent.GetChild(0).gameObject);
    }

    Vector3 GridToWorld(int gridX, int gridY)
    {
        // calculate offset from center
        Vector3 gridCoordinates = new(gridX - mazeCenter.x, 0, gridY - mazeCenter.y);

        // return position in the world
        return transform.position + gridCoordinates * tileSize;
    }

    bool HasFoundExit(Vector2Int position)
    {
        return position.x == mazeSize.x - 1 || position.x == 0 || position.y == mazeSize.y - 1 || position.y == 0;
    }
}

#endif