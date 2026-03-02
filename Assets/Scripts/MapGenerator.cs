using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Security.Cryptography.X509Certificates;
using UnityEngine;
using UnityEngine.UI;

public class MapGenerator : MonoBehaviour {

    public enum DrawMode {NoiseMap, colourMap, Mesh};
    public DrawMode drawMode;

    public GameObject capsule;
    public GameObject tree;
    public GameObject boulder;
    public GameObject cactus;
    public GameObject house;
    public List<Vector2Int> houseCoordinates = new List<Vector2Int>();
    public int mapWidth;
    public int mapHeight;
    public float topLeftX;
    public float topLeftZ;
    public int seed = 8;
    public float noiseScale;

    public int octaves;
    [Range(0,1)]
    public float persistance;
    public float lacunarity;

    public Vector2 offset;

    public Biome currentBiome;

    public Biome[] biomes;

    public TerrainType[] regions;

    public float meshHeightMultiplier;

    public AnimationCurve meshHeightCurve;

    public GameManager gameManager;

    public ObjectSpawner spawner;

    public RoadManager roadManager;

    public bool autoUpdate;

    public Toggle makeStuffToggle;

    public void GenerateMap()
    {
        houseCoordinates.Clear();
        bool makeStuff = makeStuffToggle.isOn;
        if (spawner != null) spawner.ClearObjects();
        if (roadManager != null) roadManager.ClearRoads();

        int biomeIndex = gameManager.currentBiomeIndex;
        currentBiome = biomes[biomeIndex];
        
        regions = currentBiome.regions;
        meshHeightMultiplier = currentBiome.meshHeightMultiplier;

        float[,] noiseMap = Noise.GenerateNoiseMap(mapWidth, mapHeight, seed, noiseScale, octaves, persistance, lacunarity, offset); //Make noise map using Inspector variables

        Color[] colourMap = new Color[mapWidth * mapHeight]; //Create new colour map array
        for (int y = 0; y < mapHeight; y++) {
            for (int x = 0; x < mapWidth; x++) { //For every cell on map
                float currentHeight = noiseMap[x, y];
                for (int i = 0; i < regions.Length; i++) {
                    if (currentHeight <= regions[i].height) {
                        colourMap[y * mapWidth + x] = regions[i].colour; //Colour map cell according to regions in Inspector
                        break;
                    }    
                }
            }
        }

        MapDisplay display = FindObjectOfType<MapDisplay>(); //Draw colour map onto mesh.
        if (drawMode == DrawMode.NoiseMap) {
            display.DrawTexture(TextureGenerator.TextureFromHeightMap(noiseMap));
        } else if (drawMode == DrawMode.colourMap) {
            display.DrawTexture(TextureGenerator.TextureFromColourMap(colourMap, mapWidth, mapHeight));
        } else if (drawMode == DrawMode.Mesh) {
            display.DrawMesh(MeshGenerator.GenerateTerrainMesh(noiseMap, meshHeightMultiplier, meshHeightCurve), TextureGenerator.TextureFromColourMap(colourMap, mapWidth, mapHeight));
        }

        if (makeStuff) {
            spawner.Initialize(noiseMap, meshHeightMultiplier, meshHeightCurve);
            spawner.ClearObjects(); //Objects from previous generation removed
            roadManager.ClearRoads(); //Roads from previous generation removed
            //Spawn objects: objectToSpawn, minRegion, maxRegion, threshold, cullChance, basePriority, coverMap, objectCount

            if (currentBiome.biomeName == "Forest") {
                spawner.SpawnRandomObject(boulder, 5, 7, 0.7f, 0.25f, 2.0f, true, 0); //Spawn the boulders
                spawner.SpawnRandomObject(tree, 3, 5, 0.7f, 0.25f, 1.0f, true, 0); //Spawn the trees
                spawner.SpawnRandomObject(house, 3, 4, 0.7f, 0.25f, 5.0f, false, 10); //Spawn the houses
            } else if (currentBiome.biomeName == "Desert")
            {
                spawner.SpawnRandomObject(cactus, 2, 3, 0.7f, 0.25f, 1.0f, true, 0); //Spawn the cacti
            }

            topLeftX = (mapWidth - 1) / -2f;
            topLeftZ = (mapHeight - 1) / 2f;

            List<Vector2Int> roadPoints = houseCoordinates;

            for (int i = 0; i < (houseCoordinates.Count / 2); i++) {
                Vector2Int start = houseCoordinates[i];
                Vector2Int end = houseCoordinates[i + 1];

                roadManager.SpawnRoad(
                        start,
                        end,
                        noiseMap,
                        meshHeightCurve,
                        meshHeightMultiplier,
                        topLeftX,
                        topLeftZ,
                        currentBiome
                 );
            }

            //TODO: More calls for SpawnRandomObject will go here
            spawner.ResolveOverlaps(); //Objects that overlap will have the one of lower priority removed. 
        }
        
    }

    public void SetSeedFromInput(string input)
    {
        if (int.TryParse(input, out int parsedSeed))
        {
            seed = parsedSeed;
        }
        else
        {
            UnityEngine.Debug.LogWarning("Invalid seed.");
        }
    }

    Vector2Int WorldToMap(Vector3 worldPos) //Code for converting world position to map position, for road.
    {
        int x = Mathf.RoundToInt(worldPos.x - topLeftX);
        int y = Mathf.RoundToInt(topLeftZ - worldPos.z);
        return new Vector2Int(x, y);
    }


    void OnValidate() {
        if (mapWidth < 1) {
            mapWidth = 1;
        }
        if (mapHeight < 1) {
            mapHeight = 1;
        }
        if (lacunarity < 1) {
            lacunarity = 1;
        }
        if (octaves < 0) {
            octaves = 0;
        }
    }
}
[System.Serializable]
public struct TerrainType {
    public string name;
    public float height;
    public Color colour;
    public bool walkable;
    public float traversalCost;

    public TerrainType(string name, float height, Color colour, bool walkable, float traversalCost)
    {
        this.name = name;
        this.height = height;
        this.colour = colour;
        this.walkable = walkable;
        this.traversalCost = traversalCost;
    }
}