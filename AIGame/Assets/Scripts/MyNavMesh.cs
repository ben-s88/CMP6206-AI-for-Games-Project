using NUnit.Framework;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net.NetworkInformation;
using System.Runtime.InteropServices;
using Unity.VisualScripting;
using UnityEngine;

public struct Node
{
    public Node(bool passable_, GameObject obj_)
    {
        passable = passable_;
        obj = obj_;
        passed = false;
    }
    public bool passable;
    public GameObject obj;
    public bool passed;
}

public class MyNavMesh : MonoBehaviour
{
    bool moving = false;

    Node[,] GOs = new Node[40,40];
    public List<Node> currentPath = null;

    public bool debugNodes = true;
    public GameObject enemy;
    public GameObject Player;

    public GameObject cube;
    public int gridResolution = 1;

    public bool pathfind = false;
    bool nodesCollision = true;
    bool moveOnPath = false;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        createNavMesh();
    }

    

    // Update is called once per frame
    void Update()
    {
        //GOs[(int)enemy.transform.position.x, (int)enemy.transform.position.z].GetComponent<MeshRenderer>().material.color = new Color(1, 1, 0, 0.17f);

        //Astar(enemy.transform.position.x, enemy.transform.position.z, Player.transform.position.x, Player.transform.position.z);

        if (pathfind)
        {
            Astar(enemy.transform.position.x, enemy.transform.position.z, Player.transform.position.x, Player.transform.position.z);

            
            pathfind = false;
        }

        if (currentPath != null && moveOnPath)
        {
            StartCoroutine(nameof(traversePath), currentPath);
            moveOnPath = false;
        }
    }

    private void LateUpdate()
    {
        if (nodesCollision)
        {
            for (int x = 0; x < 40; x++)
            for (int z = 0;  z < 40;  z++)
            {
                    GOs[x, z].passable = GOs[x, z].obj.GetComponent<GridNodeCollision>().passable;
            }

            nodesCollision = false;
        }
    }

    void createNavMesh()
    {
        for (int x = 0; x < 40; x += gridResolution)
        {
            for (int y = 0; y < 40; y += gridResolution)
            {
                GameObject a = Instantiate(cube, new Vector3(x + 0.5f, 1, y + 0.5f), Quaternion.identity);
                a.transform.localScale = Vector3.one * gridResolution * 0.9f;
                if (debugNodes != true)
                {
                    a.GetComponent<MeshRenderer>().enabled = false;
                }
                    
                Node node = new(false, a);
                GOs[x, y] = node;
            }
        }
    }

    Node[] getAdjacentNodes(int x, int z)
    {
        return new Node[] { GOs[x+ 1, z + 1], GOs[x+ 1, z- 1], GOs[x+ 1, z],
                                  GOs[x, z+ 1], GOs[x, z- 1],
                                  GOs[x- 1, z+ 1], GOs[x- 1, z- 1], GOs[x- 1, z],};
    }

    public void Astar(float xOrigin, float zOrigin, float xDest, float zDest)
    {
        List<Node> path = new List<Node>();
        path.Add(GOs[(int)xOrigin, (int)zOrigin]);

        evaluateAdjacentNodes(path, GOs[(int)xDest, (int)zDest]);

        foreach (Node node in path)
        {
            node.obj.GetComponent<MeshRenderer>().material.color = new Color(0, 0, 0, 1);
        }

        currentPath = path;
    }

    List<Node> evaluateAdjacentNodes(List<Node> pathSoFar, Node dest) // return node with lowest heuristic
    {
        if (pathSoFar.Count == 0)
        {
            pathSoFar.Add(GOs[(int)enemy.transform.position.x, (int)enemy.transform.position.z]);
        }
        Node startNode = pathSoFar[pathSoFar.Count - 1];
        Node chosenNode = new();

        float lowestH = 10000000.0f;
        foreach (Node node in getAdjacentNodes((int)startNode.obj.transform.position.x, (int)startNode.obj.transform.position.z))
        {
            
            if (!node.passable) { continue; }
            if (pathSoFar.Any(x => x.obj.GetEntityId() == node.obj.GetEntityId())) {  continue; }
            if (pathSoFar.Count > 0)
            {
                //calculate g from currentpathlength
            }
            float testH = Vector3.Distance(new Vector3(node.obj.transform.position.x, 0, node.obj.transform.position.z), dest.obj.transform.position);
            if (testH < lowestH)
            {
                lowestH = testH;
                chosenNode = node;
            }
        }

        if (chosenNode.obj == dest.obj)
        {  
            return pathSoFar; 
        }
        else
        {
            chosenNode.obj.GetComponent<MeshRenderer>().material.color = new Color(0, 0, 0, 1);
            pathSoFar.Add(chosenNode);
            return evaluateAdjacentNodes(pathSoFar, dest); // return the 
        }
    }

    float moveTime = 0.5f;
    public IEnumerator traversePath(List<Node> path)
    {
        Debug.Log("start movement");
        Node current, next;

        for (int x = 0; x + 1< path.Count; x++)
        {
            //if (x == path.Count - 1) { yield break; }
            current = path[x];
            next = path[x + 1];
            float timeMoving = 0.0f;
            while (next.obj.transform.position != enemy.transform.position)
            {
                enemy.transform.position = Vector3.Lerp(current.obj.transform.position, next.obj.transform.position, Mathf.Min( timeMoving / moveTime, 1.0f));
                yield return null;
                timeMoving += Time.deltaTime;
            }
        }
    moving = false;
    Debug.Log("path finished");
    currentPath = null;
    }

    public void startTraverseCoroutine()
    {
        if (moving == true) { Debug.Log("alredy moving"); return; } 
        moving = true;
        StartCoroutine(nameof(traversePath), currentPath);
    }
}
