using System.Collections.Generic;
using UnityEngine;

public class GridManager : MonoBehaviour
{
    [Header("Configuració de la Graella")]
    public int width = 15;
    public int height = 10;
    public GameObject tilePrefab;

    [Header("Punts d'Inici i Destí")]
    public Vector2Int startPos = new Vector2Int(1, 5);
    public Vector2Int targetPos = new Vector2Int(13, 5);

    private Node[,] grid;
    private Pathfinder pathfinder;

    void Start()
    {
        pathfinder = GetComponent<Pathfinder>();
        CreateGrid();
        UpdatePath();
    }

    void Update()
    {
        // Permet als alumnes provar canvis en temps real prement Espai
        if (Input.GetKeyDown(KeyCode.Space))
        {
            UpdatePath();
        }

        // Clic esquerre: Alternar Mur / Carretera
        if (Input.GetMouseButtonDown(0))
        {
            HandleMouseClick(isMudClick: false);
        }
        // Clic dret: Alternar Fang (per a la Tasca 2)
        if (Input.GetMouseButtonDown(1))
        {
            HandleMouseClick(isMudClick: true);
        }
    }

    void CreateGrid()
    {
        grid = new Node[width, height];
        for (int x = 0; x < width; x++)
        {
            for (int y = 0; y < height; y++)
            {
                Vector3 worldPos = new Vector3(x, 0, y);
                GameObject tile = Instantiate(tilePrefab, worldPos, Quaternion.Euler(90, 0, 0), transform);
                tile.name = $"Node_{x}_{y}";
                grid[x, y] = new Node(true, x, y, tile);
            }
        }
    }

    void HandleMouseClick(bool isMudClick)
    {
        Ray ray = Camera.main.ScreenPointToRay(Input.mousePosition);
        if (Physics.Raycast(ray, out RaycastHit hit))
        {
            int x = Mathf.RoundToInt(hit.transform.position.x);
            int y = Mathf.RoundToInt(hit.transform.position.z);

            if (x >= 0 && x < width && y >= 0 && y < height)
            {
                Node clickedNode = grid[x, y];
                if (!isMudClick)
                {
                    clickedNode.isWalkable = !clickedNode.isWalkable;
                }
                else
                {
                    // TASCA 2: Aquí pots alternar terrainPenalty entre 0 (carretera) i 25 (fang)
                    // Exemple: clickedNode.terrainPenalty = (clickedNode.terrainPenalty == 0) ? 25 : 0;
                }
                UpdatePath();
            }
        }
    }

    public void UpdatePath()
    {
        ResetVisuals();
        Node startNode = grid[startPos.x, startPos.y];
        Node targetNode = grid[targetPos.x, targetPos.y];
        pathfinder.FindPath(startNode, targetNode);
    }

    public void ResetVisuals()
    {
        for (int x = 0; x < width; x++)
        {
            for (int y = 0; y < height; y++)
            {
                Node n = grid[x, y];
                if (!n.isWalkable)
                    n.SetColor(Color.black); // Mur
                // else if (n.terrainPenalty > 0)
                //     n.SetColor(new Color(0.55f, 0.35f, 0.15f)); // Marró (Fang)
                else
                    n.SetColor(Color.white); // Carretera normal
            }
        }

        // Destaquem sempre l'inici i el destí
        grid[startPos.x, startPos.y].SetColor(Color.cyan);
        grid[targetPos.x, targetPos.y].SetColor(Color.yellow);
    }

    public List<Node> GetNeighbors(Node node)
    {
        List<Node> neighbors = new List<Node>();
        // Moviment en 4 direccions (estil graella tàctica bàsica)
        int[] dx = { 0, 0, -1, 1 };
        int[] dy = { 1, -1, 0, 0 };

        for (int i = 0; i < 4; i++)
        {
            int checkX = node.gridX + dx[i];
            int checkY = node.gridY + dy[i];

            if (checkX >= 0 && checkX < width && checkY >= 0 && checkY < height)
            {
                neighbors.Add(grid[checkX, checkY]);
            }
        }
        return neighbors;
    }
}