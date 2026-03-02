using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Pathfinder
{

    private float[,] heightMap;
    private Biome biome;
    private int width;
    private int height;

    public Pathfinder(float[,] heightMap, Biome biome)
    {
        this.heightMap = heightMap;
        this.biome = biome;
        width = heightMap.GetLength(0);
        height = heightMap.GetLength(1);
    }

    public List<Vector2Int> FindPath(Vector2Int start, Vector2Int end)
    {
        Dictionary<Vector2Int, Node> allNodes = new Dictionary<Vector2Int, Node>(); //All possible nodes.
        List<Node> openSet = new List<Node>(); //Nodes being considered for path.
        HashSet<Vector2Int> closedSet = new HashSet<Vector2Int>(); //Nodes disregarded, not for path.

        Node startNode = new Node(start);
        startNode.gCost = 0;
        startNode.hCost = Heuristic(start, end);

        openSet.Add(startNode);
        allNodes[start] = startNode;

        while (openSet.Count > 0) //Continue until there are no nodes left in openSet to query.
        {
            Node current = GetLowestFCostNode(openSet);

            if (current.position == end) //If the end node has been reached
                return RetracePath(current);

            openSet.Remove(current);
            closedSet.Add(current.position); //Node is removed from openSet and added to closedSet.

            foreach (Vector2Int neighbourPos in GetNeighbours(current.position)) //Each neighbour of the current node is looked at.
            {
                if (closedSet.Contains(neighbourPos)) //Ignores neighbours in the closedSet
                    continue;

                if (!IsWalkable(neighbourPos)) //Ignores impassable neighbours.
                    continue;

                Vector2Int dir = neighbourPos - current.position;

                bool diagonal = dir.x != 0 && dir.y != 0;
                float moveCost = diagonal ? 1.41421356f : 1f;

                float newGCost =
                    current.gCost +
                    moveCost +
                    GetTraversalCost(neighbourPos); //Find new gCost relative to neighbours.

                if (!allNodes.TryGetValue(neighbourPos, out Node neighbour))
                {
                    neighbour = new Node(neighbourPos);
                    allNodes[neighbourPos] = neighbour;
                }

                if (newGCost < neighbour.gCost || !openSet.Contains(neighbour)) //For the neighbour who fits the path
                {
                    neighbour.gCost = newGCost;
                    neighbour.hCost = Heuristic(neighbourPos, end);
                    neighbour.parent = current;

                    if (!openSet.Contains(neighbour)) //Neighbour is added to openSet.
                        openSet.Add(neighbour);
                }
            }
        }

        return null; //No path.
    }

    private TerrainType GetRegionAt(Vector2Int pos)
    {
        float h = heightMap[pos.x, pos.y];

        foreach (TerrainType region in biome.regions)
        {
            if (h <= region.height)
                return region;
        }

        return biome.regions[biome.regions.Length - 1];
    }

    private bool IsWalkable(Vector2Int pos)
    {
        return GetRegionAt(pos).walkable;
    }

    private float GetTraversalCost(Vector2Int pos)
    {
        return GetRegionAt(pos).traversalCost;
    }

    private IEnumerable<Vector2Int> GetNeighbours(Vector2Int pos)
    {
        Vector2Int[] dirs = new Vector2Int[]
    {
        new Vector2Int(0, 1),   // up
        new Vector2Int(1, 0),   // right
        new Vector2Int(0, -1),  // down
        new Vector2Int(-1, 0),  // left

        new Vector2Int(-1, 1),  // up-left
        new Vector2Int(1, 1),   // up-right
        new Vector2Int(-1, -1), // down-left
        new Vector2Int(1, -1)   // down-right
    };


        foreach (var d in dirs)
        {
            Vector2Int n = pos + d;
            if (n.x >= 0 && n.x < width && n.y >= 0 && n.y < height)
                yield return n;
        }
    }

    private float Heuristic(Vector2Int a, Vector2Int b)
    {
        float dx = Mathf.Abs(a.x - b.x);
        float dy = Mathf.Abs(a.y - b.y);

        return (dx + dy) + (1.41421356f - 2f) * Mathf.Min(dx, dy);
    }

    private Node GetLowestFCostNode(List<Node> nodes)
    {
        Node best = nodes[0];
        for (int i = 0; i < nodes.Count; i++)
        {
            if (nodes[i].fCost < best.fCost)
            {
                best = nodes[i];
            }
        }
        return best;
    }

    private List<Vector2Int> RetracePath(Node endNode)
    {
        List<Vector2Int> path = new List<Vector2Int>();
        Node current = endNode;

        while (current != null)
        {
            path.Add(current.position);
            current = current.parent;
        }

        path.Reverse();
        return path;
    }

    class Node
    {
        public Vector2Int position;
        public float gCost;
        public float hCost;
        public Node parent;

        public float fCost => gCost + hCost;

        public Node(Vector2Int pos)
        {
            position = pos;
        }
    }
}
