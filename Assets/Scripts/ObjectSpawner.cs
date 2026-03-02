using System;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.Diagnostics;
using UnityEngine;

public class ObjectSpawner : MonoBehaviour
{
    public GameObject objectToSpawn;
    public MapGenerator mapGenerator;
    public float heightMultiplier = 15f;
    public AnimationCurve heightCurve;
    public float topLeftX;
    public float topLeftZ;
    public float priority;

    private List<GameObject> spawnedObjects = new List<GameObject>();

    private float[,] heightMap;
    private int mapWidth;
    private int mapHeight;

    private float[,] furnishingMap;
    public float furnishingScale = 20f;
    public int furnishingVariant = 0;

    public void Initialize(float[,] heightMap, float heightMultiplier, AnimationCurve heightCurve)
    {
        this.heightMap = heightMap;
        this.heightMultiplier = heightMultiplier;
        this.heightCurve = heightCurve;
        this.mapWidth = heightMap.GetLength(0);
        this.mapHeight = heightMap.GetLength(1);

        // Calculate top-left world positions for mapping grid to world
        topLeftX = (mapWidth - 1) / -2f;
        topLeftZ = (mapHeight - 1) / 2f;

        furnishingVariant = 0;
        furnishingMap = GenerateFurnishingNoise();
    }

    public void SpawnRandomObject(GameObject objectToSpawn, int minRegion, int maxRegion, float threshold, float cullChance, float basePriority, bool coverMap, int objectCount)
    {
        furnishingMap = GenerateFurnishingNoise(); //New furnishing noise map generated 
        System.Random rng = new System.Random(mapGenerator.seed + 1000);
        if (coverMap)
        {
            for (int y = 0; y < mapHeight; y++)
            {
                for (int x = 0; x < mapWidth; x++)
                {
                    float noiseHeight = heightMap[x, y];
                    float furnishing = furnishingMap[x, y];

                    //justRight is a Boolean between the min and max heights, a Goldilocks zone for spawning objects.
                    bool justRight = noiseHeight >= mapGenerator.regions[minRegion].height && noiseHeight <= mapGenerator.regions[maxRegion].height;

                    if (!justRight)
                        continue;

                    if (rng.NextDouble() < cullChance) //A random number is chosen. If below the cull chance, the object does not spawn.
                        continue;

                    if (furnishing < threshold) //Threshold determines rarity. Low threshold means common objects.
                        continue;

                    SpawnAtTile(objectToSpawn, x, y, basePriority, rng);
                }
            }
        }
        else
        {
            int spawned = 0;
            int attempts = 0;
            int maxAttempts = objectCount * 10; //To prevent infinite loops

            while (spawned < objectCount && attempts < maxAttempts) {
                attempts++;

                int x = rng.Next(0, mapWidth);
                int y = rng.Next(0, mapHeight);

                float noiseHeight = heightMap[x, y];

                bool justRight = noiseHeight >= mapGenerator.regions[minRegion].height && noiseHeight <= mapGenerator.regions[maxRegion].height;

                if (!justRight)
                    continue;

                SpawnAtTile(objectToSpawn, x, y, basePriority, rng);
                spawned++;
                mapGenerator.houseCoordinates.Add(new Vector2Int(x, y));
            }
        }
    }

    public void SpawnAtTile(GameObject objectToSpawn, int x, int z, float basePriority, System.Random rng)
    {
        float xOffset = Mathf.Lerp(-0.4f, 0.4f, (float)rng.NextDouble()); //Object's X, Z, scale and rotation are slightly changed for variety.
        float zOffset = Mathf.Lerp(-0.4f, 0.4f, (float)rng.NextDouble());
        float sizeOffset = Mathf.Lerp(0.85f, 1.15f, (float)rng.NextDouble());
        float rotateOffset = Mathf.Lerp(0f, 180f, (float)rng.NextDouble());

        float priorityModifier = (float)rng.NextDouble();
        priority = basePriority + priorityModifier;

        float noiseHeight = heightMap[x, z];
        float worldY = heightCurve.Evaluate(noiseHeight) * heightMultiplier;
        Vector3 pos = new Vector3(
        topLeftX + x + xOffset,
        worldY + 1,
        topLeftZ - z + zOffset
        );

        GameObject obj = Instantiate(objectToSpawn, pos, Quaternion.identity);
        obj.transform.rotation = Quaternion.Euler(0f, rotateOffset, 0f);
        obj.transform.localScale *= sizeOffset;

        SpawnedObject so = obj.AddComponent<SpawnedObject>();
        so.priority = priority;

        obj.tag = "Spawned Object";
        spawnedObjects.Add(obj);
    }

    public void SpawnSetObject(GameObject objectToSpawn, int x, int z, float basePriority)
    {
        System.Random rng = new System.Random(mapGenerator.seed + 2000);
        float priorityModifier = (float)rng.NextDouble();
        priority = basePriority + priorityModifier;

        float noiseHeight = heightMap[x, z];
        float worldY = heightCurve.Evaluate(noiseHeight) * heightMultiplier;
        Vector3 pos = new Vector3(
                    topLeftX + x,
                    worldY + 1,
                    topLeftZ - z
                );

        GameObject obj = Instantiate(objectToSpawn, pos, Quaternion.identity);
        SpawnedObject so = obj.AddComponent<SpawnedObject>();
        so.priority = priority;
        obj.tag = "Spawned Object";
        spawnedObjects.Add(obj);
    }

    public void ResolveOverlaps()
    {
        for (int i = 0; i < spawnedObjects.Count; i++)
        {
            GameObject objA = spawnedObjects[i];
            if (objA == null) continue;

            Collider colA = objA.GetComponent<Collider>();
            if (colA == null) continue;

            SpawnedObject soA = objA.GetComponent<SpawnedObject>();

            for (int j = i + 1; j < spawnedObjects.Count; j++)
            {
                GameObject objB = spawnedObjects[j];
                if (objB == null) continue;

                Collider colB = objB.GetComponent<Collider>();
                if (colB == null) continue;

                if (!colA.bounds.Intersects(colB.bounds)) continue;

                SpawnedObject soB = objB.GetComponent<SpawnedObject>();

                if (soA.priority >= soB.priority)
                {
                    DestroyImmediate(objB);
                    spawnedObjects[j] = null;
                }
                else
                {
                    DestroyImmediate(objA);
                    spawnedObjects[i] = null;
                    break;
                }
            }
        } 
    }

    public void ClearObjects()
    {
        foreach (GameObject obj in spawnedObjects)
        {
            if (obj != null) DestroyImmediate(obj); // DestroyImmediate works in edit mode too
        }
        spawnedObjects.Clear();
    }

    private float[,] GenerateFurnishingNoise()
    {
        float[,] map = new float[mapWidth, mapHeight];

        System.Random rng = new System.Random(mapGenerator.seed + 1000 + furnishingVariant);
        float offsetX = rng.Next(-100000, 100000);
        float offsetY = rng.Next(-100000, 100000);

        for (int y = 0; y < mapHeight; y++)
        {
            for (int x = 0; x < mapWidth; x++)
            {
                float sampleX = (x + offsetX) / furnishingScale;
                float sampleY = (y + offsetY) / furnishingScale;

                map[x, y] = Mathf.PerlinNoise(sampleX, sampleY);
            }
        }

        furnishingVariant++;
        return map;
    }
}
