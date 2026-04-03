using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using UnityEngine;

public class RoadManager : MonoBehaviour
{
    public List<GameObject> roads = new List<GameObject>();
    public List<List<Vector2Int>> allRoadPaths = new List<List<Vector2Int>>();
    public MeshFilter roadMeshFilter;
    public GameObject roadMesh;
    public float roadWidth = 0.5f; 
    public float yOffset = 1.1f; //Small lift above terrain

    public void SpawnRoad(
    Vector2Int start,
    Vector2Int end,
    float[,] heightMap,
    AnimationCurve heightCurve,
    float heightMultiplier,
    float topLeftX,
    float topLeftZ,
    Biome currentBiome)
    {
        Pathfinder pathfinder = new Pathfinder(heightMap, currentBiome);

        List<Vector2Int> path = pathfinder.FindPath(start, end);

        if (path == null)
        {
            return; // If no path
        }

        allRoadPaths.Add(path);

        RoadMeshData roadData = RoadMeshGenerator.GenerateRoadMesh
        (
            path,
            heightMap,
            heightCurve,
            heightMultiplier,
            roadWidth,
            yOffset,
            topLeftX,
            topLeftZ
        );

        if (roadData != null)
        {
            roadMeshFilter.mesh = roadData.CreateRoadMesh();
            Vector3 pos = new Vector3(0, 0, 0);
            GameObject obj = Instantiate(roadMesh, pos, Quaternion.identity);
            //newRoad so = obj.AddComponent<newRoad>();
            obj.tag = "Road";
            roads.Add(obj);
        }
    }


    public void ClearRoads()
    {
        foreach (GameObject obj in roads)
        {
            if (obj != null) DestroyImmediate(obj); // DestroyImmediate works in edit mode too
        }
        roads.Clear();
    }
}
