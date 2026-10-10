using System;
using UnityEngine;

[Serializable]
public class TerrainFeature
{
    // type of feature
    public enum TerrainType
    {
        hill,           // terrain curved upward
        mountain,       // terrain with a steep curve upward
        depression,     // terrain curved downward
        crater          // terrain with a steep curve downward
    }

    // feature data to fill out in the inspector
    [Header("ATTRIBUTES")]
    public TerrainType type;

    [Range(0f, 1000f)]
    public float x;

    [Range(0f, 1000f)]
    public float z;

    [Range(0f, 1000f)]
    public float radius;

    [Range(0f, 0.5f)]
    public float height;

    [Header("RANDOMIZATION")]
    public Vector2 radiusRange = new(50f, 500f);
    public Vector2 heightRange = new(0.1f, 0.5f);

    // used by terrain generator to get contribution of feature to a point's height
    public float GetHeightAt(Vector2 point)
    {
        // distance pf point from center of feature lets us determine the shape of the feature
        Vector2 center = new(x, z);
        float distance = Vector2.Distance(point, center);

        // prepare for terrain calculation
        float angle;
        float pointHeight;

        switch(type)
        {
            case TerrainType.hill:

                // do nothing if we are outside of range
                if (distance > radius) return 0f;

                // create SMOOTH terrain using cosine
                angle = Mathf.InverseLerp(0f, radius, distance) * Mathf.PI;
                pointHeight = Mathf.InverseLerp(-1f, 1f, Mathf.Cos(angle)) * height;

                // return height
                return pointHeight;

            
            case TerrainType.mountain:

                // do nothing if we are outside of range
                if (distance > radius) return 0f;

                // create STEEP terrain using cosine
                angle = Mathf.InverseLerp(0f, radius, distance) * Mathf.PI / 2;
                pointHeight = Mathf.InverseLerp(0f, 1f, Mathf.Cos(angle)) * height;

                // return height
                return pointHeight;


            case TerrainType.depression:

                // do nothing if we are outside of range
                if (distance > radius) return 0f;

                // create SMOOTH terrain using cosine
                angle = Mathf.InverseLerp(0f, radius, distance) * Mathf.PI;
                pointHeight = Mathf.InverseLerp(-1f, 1f, Mathf.Cos(angle)) * height;

                // return NEGATIVE height
                return -pointHeight;


            case TerrainType.crater:

                // do nothing if we are outside of range
                if (distance > radius) return 0f;

                // create STEEP terrain using cosine
                angle = Mathf.InverseLerp(0f, radius, distance) * Mathf.PI / 2;
                pointHeight = Mathf.InverseLerp(0f, 1f, Mathf.Cos(angle)) * height;

                // return NEGATIVE height
                return -pointHeight;

            default:
                Debug.LogError("TERRAIN TYPE NOT RECOGNIZED!");
                return 0.0f;
        }
    }
}
