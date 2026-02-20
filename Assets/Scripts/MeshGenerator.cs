using UnityEngine;
using System.Collections;

public static class MeshGenerator {
    public static MeshData GenerateTerrainMesh(float[,] heightMap, float heightMultiplier, AnimationCurve heightCurve) { 
        int width = heightMap.GetLength(0);
        int height = heightMap.GetLength(1);
        float topLeftX = (width - 1) / -2f;
        float topLeftZ = (height - 1) / 2f; //Everything needed to make mesh

        MeshData meshData = new MeshData(width, height); //meshData is a container for vertices (points), triangles and UVs (texture coords)
        int vertexIndex = 0;

        for (int y = 0; y < height; y++) { 
            for (int x = 0; x < width; x++) { //For every square on map
                
                meshData.vertices [vertexIndex] = new Vector3(
                    topLeftX + x, 
                    heightCurve.Evaluate(heightMap[x, y]) * heightMultiplier, 
                    topLeftZ - y
                    ); //Vertex created at this x, y, z

                meshData.uvs[vertexIndex] = new Vector2(
                    x / (float)width, 
                    y / (float)height
                    ); //UV created at this x, y (2D)

                if (x < width - 1 && y < height - 1) { //Connects with other vertices to form triangles, if neighbours are there.
                    meshData.AddTriangle(vertexIndex, vertexIndex + width + 1, vertexIndex + width);
                    meshData.AddTriangle(vertexIndex + width + 1, vertexIndex, vertexIndex + 1);
                }

                vertexIndex++;
            }
        }

        return meshData;
    } 
}

public class MeshData {
    public Vector3[] vertices;
    public int[] triangles;
    public Vector2[] uvs;

    int triangleIndex;

    public MeshData(int meshWidth, int meshHeight) {
        vertices = new Vector3[meshWidth * meshHeight];
        uvs = new Vector2[meshWidth * meshHeight];
        triangles = new int[(meshWidth - 1) * (meshHeight - 1) * 6];
    }

    public void AddTriangle(int a, int b, int c) {
        triangles[triangleIndex] = a;
        triangles[triangleIndex + 1] = b;
        triangles[triangleIndex + 2] = c;
        triangleIndex += 3;
    }

    public Mesh CreateMesh() {
        Mesh mesh = new Mesh();
        mesh.vertices = vertices;
        mesh.triangles = triangles;
        mesh.uv = uvs;
        mesh.RecalculateNormals();
        return mesh;
    }
}
