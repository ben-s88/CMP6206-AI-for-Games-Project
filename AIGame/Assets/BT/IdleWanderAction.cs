using System;
using Unity.Behavior;
using UnityEngine;
using Action = Unity.Behavior.Action;
using Unity.Properties;
using Random = UnityEngine.Random;

[Serializable, GeneratePropertyBag]
[NodeDescription(name: "idle wander", story: "[agent] wanders", category: "Action", id: "fc5d8ee88dd351df9aac19ae8be9ab26")]
public partial class IdleWanderAction : Action
{
    [SerializeReference] public BlackboardVariable<GameObject> Agent;
    MyNavMesh NVM;

    protected override Status OnStart()
    {
        NVM = GameObject.FindGameObjectWithTag("NVM").GetComponent<MyNavMesh>();

        
        return Status.Running;
    }

    protected override Status OnUpdate()
    {
        if (NVM.checkIfMoving()) { return Status.Running; }
        NVM.abandandonPath();
        int maxAttempts = 100;
        int attempts = 0;
        Vector2 wanderTo = new(Random.Range(0, 39), Random.Range(0, 39));
        do
        {
            wanderTo = new(Random.Range(0, 39), Random.Range(0, 39));
            attempts++;
        }
        while (!MyNavMesh.GOs[(int)wanderTo.x, (int)wanderTo.y].passable && attempts < maxAttempts);
        NVM.Astar(Agent.Value.transform.position.x, Agent.Value.transform.position.z, wanderTo.x, wanderTo.y);
        NVM.startTraverseCoroutine();
        return Status.Running;
        //return Status.Success;
    }

    protected override void OnEnd()
    {
    }
}

