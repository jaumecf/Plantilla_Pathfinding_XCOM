using UnityEngine;

public class Node
{
    public int gridX;
    public int gridY;
    public bool isWalkable;
    public GameObject visualTile;

    // --- TASCA 2: Afegeix aquí la penalització de terreny ---
    public int terrainPenalty = 0; 

    // Costos de l'algoritme A*
    public int gCost; // Cost des de l'inici fins a aquest node
    public int hCost; // Cost heurístic estimat fins al destí
    public Node parent; // Node anterior per reconstruir el camí

    public int fCost => gCost + hCost;

    public Node(bool _walkable, int _gridX, int _gridY, GameObject _tile)
    {
        isWalkable = _walkable;
        gridX = _gridX;
        gridY = _gridY;
        visualTile = _tile;
    }

    public void SetColor(Color color)
    {
        if (visualTile != null)
        {
            visualTile.GetComponent<Renderer>().material.color = color;
        }
    }
}