using UnityEngine;

[CreateAssetMenu(menuName = "Procedural Generation/Biome")] //This allows biomes to be created from Unity instead of manually in the code
public class Biome : ScriptableObject
{
    public string biomeName;
    public TerrainType[] regions;
    public float meshHeightMultiplier;
}
