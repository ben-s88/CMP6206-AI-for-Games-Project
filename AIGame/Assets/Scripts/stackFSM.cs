using System.Collections.Generic;
using System.Linq;
using TreeEditor;
using Unity.VisualScripting;
using UnityEngine;

public class stackFSM : MonoBehaviour
{
    Stack<state> stateStack = new();
    enum state
    {
        IDLE,
        FLEE,
        PATROL,
        RETURN
    }

    MyNavMesh MouseNVM;
    Vector3 startPos;
    Vector3 returnPos = new(37, 0.0f, 37);
    public GameObject enemy;
    public GameObject Food;
    GameObject foodInstance;
    Vector3[] foodPosList = { new(20, 0.7f, 20), new(2, 0.7f, 2),  new(37, 0.7f, 2)};
    bool returning = false;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        MouseNVM = gameObject.GetComponent<MyNavMesh>();
        startPos = transform.position;
        stateStack.Push(state.IDLE);
        int chosenFoodPos = (int)Random.Range(0.0f, 3.0f);
        foodInstance = Instantiate(Food, foodPosList[chosenFoodPos], Quaternion.identity);
    }

    // Update is called once per frame
    void Update()
    {
        if (foodInstance != null && !returning && Vector3.Distance(transform.position, foodInstance.transform.position) < 10)
        {
            foodInstance.transform.SetParent(transform);
            foodInstance.transform.localPosition = Vector3.right;
            stateStack.Push(state.RETURN);
        }
        if (Vector3.Distance(transform.position, enemy.transform.position) < 7.5f && stateStack.Peek() != state.FLEE)
        {
            if ((int)transform.position.x == (int)startPos.x && (int)transform.position.z == (int)startPos.z) { return; }
            Debug.Log("fleeing");
            stateStack.Push(state.FLEE);
            //returning = false;
            MouseNVM.moveTime = 0.3f;
            MouseNVM.abandandonPath();
            MouseNVM.Astar(transform.position.x, transform.position.z, startPos.x, startPos.z);
            MouseNVM.startTraverseCoroutine();
        }

        switch (stateStack.Peek())
        {
            case state.IDLE:
                if (!MouseNVM.checkIfMoving())
                {
                    int maxAttempts = 100;
                    int attempts = 0;
                    Vector2 wanderTo = new(Random.Range(0, 39), Random.Range(0, 39));
                    do
                    {
                        wanderTo = new(Random.Range(0, 39), Random.Range(0, 39));
                        attempts++;
                    }
                    while (!MyNavMesh.GOs[(int)wanderTo.x, (int)wanderTo.y].passable && attempts < maxAttempts);
                    MouseNVM.Astar(transform.position.x, transform.position.z, wanderTo.x, wanderTo.y);
                    MouseNVM.startTraverseCoroutine();
                }
                break;
            case state.FLEE:
                if (!MouseNVM.checkIfMoving())
                {
                    MouseNVM.moveTime = 0.4f;
                    returning = false;
                    stateStack.Pop();
                }
                break;
            case state.RETURN:
                if (!MouseNVM.checkIfMoving() && returning)
                { 
                    returning = false;
                    stateStack.Pop();
                    foodInstance = null;
                    gameObject.transform.DetachChildren();
                    break;
                }
                if (returning) { break; }
                returning = true;
                MouseNVM.abandandonPath();
                MouseNVM.Astar(transform.position.x, transform.position.z, returnPos.x, returnPos.z);
                MouseNVM.startTraverseCoroutine();
                break;
        }
    }

    public void soundEvent(Vector3 location)
    {

    }


}
