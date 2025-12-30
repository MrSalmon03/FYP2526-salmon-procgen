using UnityEngine;

public class SeedManager : MonoBehaviour
{
    [Header("Random Seed")]
    public int seed = 8; // default value

    // Static property so any script can access it
    public static int Seed { get; private set; }

    private void Awake()
    {
        // Assign the inspector value to the static property
        Seed = seed;
    }
}
