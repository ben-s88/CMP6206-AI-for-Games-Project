using System.Collections.Generic;
using System.Linq;
using TreeEditor;
using UnityEngine;

public class stackFSM : MonoBehaviour
{
    Stack<state> stateStack;
    enum state
    {
        IDLE,
        FLEE
    }

    MyNavMesh MouseNVM;
    Vector3 startPos;
    public GameObject enemy;

    state CurrentState = state.IDLE;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        MouseNVM = gameObject.GetComponent<MyNavMesh>();
        startPos = transform.position;
        stateStack.Push(state.IDLE);
    }

    // Update is called once per frame
    void Update()
    {
        switch (stateStack.Peek())
        {
            case state.IDLE:
                if (Vector3.Distance(transform.position, enemy.transform.position) < 7.5f && !MouseNVM.checkIfMoving())
                {
                    stateStack.Push(state.FLEE);
                    MouseNVM.Astar(transform.position.x, transform.position.z, startPos.x, startPos.z);
                    MouseNVM.startTraverseCoroutine();
                }
                break;
            case state.FLEE:
                if (!MouseNVM.checkIfMoving())
                {
                    stateStack.Pop();
                }
                break;
        }
    }

    public void soundEvent(Vector3 location)
    {

    }


}
