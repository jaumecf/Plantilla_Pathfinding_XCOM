using System.Collections.Generic;
using UnityEngine;

public class Pathfinder : MonoBehaviour
{
    private GridManager gridManager;

    void Awake()
    {
        gridManager = GetComponent<GridManager>();
    }

    public void FindPath(Node startNode, Node targetNode)
    {
        List<Node> openSet = new List<Node>();
        HashSet<Node> closedSet = new HashSet<Node>();

        startNode.gCost = 0;
        startNode.hCost = GetManhattanDistance(startNode, targetNode);
        openSet.Add(startNode);

        while (openSet.Count > 0)
        {
            // 1. Buscar el node amb menor fCost dins de openSet
            Node currentNode = openSet[0];
            for (int i = 1; i < openSet.Count; i++)
            {
                if (openSet[i].fCost < currentNode.fCost || 
                   (openSet[i].fCost == currentNode.fCost && openSet[i].hCost < currentNode.hCost))
                {
                    currentNode = openSet[i];
                }
            }

            openSet.Remove(currentNode);
            closedSet.Add(currentNode);

            // Pintem de VERMELL els nodes ja avaluats (només si no són inici, destí ni fang)
            if (currentNode != startNode && currentNode != targetNode && currentNode.terrainPenalty == 0)
                currentNode.SetColor(Color.red);

            // Hem arribat al destí?
            if (currentNode == targetNode)
            {
                RetracePath(startNode, targetNode);
                return;
            }

            // 2. Avaluar tots els veïns del node actual
            foreach (Node neighbor in gridManager.GetNeighbors(currentNode))
            {
                if (!neighbor.isWalkable || closedSet.Contains(neighbor))
                    continue;

                EvaluateNeighbor(currentNode, neighbor, targetNode, openSet);
            }
        }
    }

    // =========================================================================
    // ZONA DE TREBALL DE L'ALUMNE (TASCA 1 I TASCA 2)
    // =========================================================================
    void EvaluateNeighbor(Node currentNode, Node neighbor, Node targetNode, List<Node> openSet)
    {
        // TODO TASCA 1:
        // 1. Calcula el nou cost fins al veí: 
        //    int newMovementCostToNeighbor = currentNode.gCost + 10; (on 10 és el cost base de moure's 1 casella)
        //    (En la TASCA 2 hauràs de sumar aquí el neighbor.terrainPenalty!)
        
        // 2. Comprova si aquest nou camí cap al veí és millor (newMovementCostToNeighbor < neighbor.gCost)
        //    O si el veí encara no està dins de la llista openSet (!openSet.Contains(neighbor)):
        //      - Actualitza neighbor.gCost
        //      - Calcula neighbor.hCost fent servir GetManhattanDistance(neighbor, targetNode)
        //      - Assigna neighbor.parent = currentNode
        //      - Si no estava a openSet, afegeix-lo (openSet.Add(neighbor)) i pinta'l de VERD:
        //        if (neighbor != targetNode) neighbor.SetColor(Color.green);
    }
    // =========================================================================

    void RetracePath(Node startNode, Node targetNode)
    {
        List<Node> path = new List<Node>();
        Node currentNode = targetNode;

        while (currentNode != startNode)
        {
            path.Add(currentNode);
            currentNode = currentNode.parent;
        }
        path.Reverse();

        // Pintem de BLAU el camí final trobat
        foreach (Node n in path)
        {
            n.SetColor(Color.blue);
        }
        startNode.SetColor(Color.cyan);
        targetNode.SetColor(Color.yellow);
    }

    // Distància Manhattan multiplicada per 10 (cada pas base costa 10)
    int GetManhattanDistance(Node nodeA, Node nodeB)
    {
        int dstX = Mathf.Abs(nodeA.gridX - nodeB.gridX);
        int dstY = Mathf.Abs(nodeA.gridY - nodeB.gridY);
        return 10 * (dstX + dstY);
    }
}