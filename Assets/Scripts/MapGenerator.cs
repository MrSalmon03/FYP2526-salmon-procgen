using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using UnityEngine;

public class MapGenerator : MonoBehaviour {

    public enum DrawMode {NoiseMap, colourMap, Mesh};
    public DrawMode drawMode;

    public GameObject capsule;
    public GameObject tree;
    public GameObject boulder;
    public GameObject cactus;
    public int mapWidth;
    public int mapHeight;
    public int seed = 8;
    public float noiseScale;

    public int octaves;
    [Range(0,1)]
    public float persistance;
    public float lacunarity;

    public Vector2 offset;

    public Biome currentBiome;

    public TerrainType[] regions;

    public float meshHeightMultiplier;

    public AnimationCurve meshHeightCurve;

    public ObjectSpawner spawner;

    public bool autoUpdate;
    public bool makeStuff;

    public void GenerateMap()
    {
        if (spawner != null) spawner.ClearObjects();

        //currentBiome = Biomes.Desert;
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
            //Spawn objects: objectToSpawn, minRegion, maxRegion, threshold, cullChance, basePriority

            if (currentBiome.biomeName == "Forest") {
                spawner.SpawnRandomObject(boulder, 5, 7, 0.7f, 0.25f, 2.0f); //Spawn the boulders
                spawner.SpawnRandomObject(tree, 3, 5, 0.7f, 0.25f, 1.0f); //Spawn the trees
            } else if (currentBiome.biomeName == "Desert")
            {
                spawner.SpawnRandomObject(cactus, 2, 3, 0.7f, 0.25f, 1.0f); //Spawn the cacti
            }
            //TODO: More calls for SpawnRandomObject will go here
            spawner.ResolveOverlaps(); //Objects that overlap will have the one of lower priority removed. 
        }
        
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
public struct TerrainType { //TODO: Add another variable "A* weight", which will be used later for roads. 
    public string name;
    public float height;
    public Color colour;

    public TerrainType(string name, float height, Color colour)
    {
        this.name = name;
        this.height = height;
        this.colour = colour;
    }
}