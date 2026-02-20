using System.Collections;
using System.Collections.Generic;
using System.Threading;
using UnityEngine;

public static class RoadMeshGenerator
{
    public static RoadMeshData GenerateRoadMesh(
        List<Vector2Int> path,
        float[,] heightMap,
        AnimationCurve heightCurve,
        float heightMultiplier,
        float roadWidth,
        float yOffset,
        float topLeftX,
        float topLeftZ)
    {
        if (path == null || path.Count < 2) //If no path or less than 2 tiles (capsules) in path (too close, path unnecessary), return.
            return null;

        int count = path.Count; //Number of tiles (capsules) in path.

        RoadMeshData meshData = new RoadMeshData(count);

        for (int i = 0; i < count; i++)
        {
            //For every tile on the path
            Vector2Int p = path[i];

            float h = heightCurve.Evaluate(heightMap[p.x, p.y]) * heightMultiplier;

            Vector3 center = new Vector3( //Center, around which triangles are placed
                topLeftX + p.x,
                h + yOffset,
                topLeftZ - p.y
            );

            Vector3 forward;
            if (i < count - 1)
            {
                Vector2Int next = path[i + 1];
                forward = new Vector3(next.x - p.x, 0, -(next.y - p.y)).normalized;
            }

            else
            {
                Vector2Int prev = path[i - 1];
                forward = new Vector3(p.x - prev.x, 0, -(p.y - prev.y)).normalized;
            }

            Vector3 right = new Vector3(-forward.z, 0, forward.x);

            meshData.vertices[i * 2] = center - right * (roadWidth * 0.5f);
            meshData.vertices[i * 2 + 1] = center + right * (roadWidth * 0.5f);

            float t = i / (float)(count - 1);
            meshData.uvs[i * 2] = new Vector2(0, t);
            meshData.uvs[i * 2 + 1] = new Vector2(1, t);
        }

        int triIndex = 0;
        for (int i = 0; i < count - 1; i++)
        {
            int v = i * 2;

            meshData.triangles[triIndex++] = v;
            meshData.triangles[triIndex++] = v + 1;
            meshData.triangles[triIndex++] = v + 2;

            meshData.triangles[triIndex++] = v + 1;
            meshData.triangles[triIndex++] = v + 3;
            meshData.triangles[triIndex++] = v + 2;
        }

        return meshData;
    }
}

public class RoadMeshData
{
    public Vector3[] vertices;
    public int[] triangles;
    public Vector2[] uvs;

    public RoadMeshData(int count)
    {
        vertices = new Vector3[count * 2];
        triangles = new int[(count - 1) * 6];
        uvs = new Vector2[count * 2];
    }

    public Mesh CreateRoadMesh()
    {
        Mesh mesh = new Mesh();
        mesh.vertices = vertices;
        mesh.triangles = triangles;
        mesh.uv = uvs;
        mesh.RecalculateNormals();
        mesh.RecalculateBounds();
        return mesh;
    }
}