using System;
using Unity.Behavior;
using UnityEngine;
using Action = Unity.Behavior.Action;
using Unity.Properties;

[Serializable, GeneratePropertyBag]
[NodeDescription(name: "path to location", story: "[Agent] moves to [target] [location]", category: "Action", id: "f4a91c41f5250328b312b5fdd6a95de1")]
public partial class PathToLocationAction : Action
{
    [SerializeReference] public BlackboardVariable<GameObject> Agent;
    [SerializeReference] public BlackboardVariable<GameObject> Target;
    [SerializeReference] public BlackboardVariable<Vector3> Location;
    [SerializeReference] public BlackboardVariable<bool> Moving;
    MyNavMesh nvmScript;
    protected override Status OnStart()
    {
        nvmScript = GameObject.FindGameObjectWithTag("NVM").GetComponent<MyNavMesh>();
        //if (nvmScript.checkIfMoving()) { Debug.Log("already moving"); return Status.Running; }
        Debug.Log("sound event detected at" + Location.Value.ToString());

        nvmScript.abandandonPath();
        nvmScript.Astar(Agent.Value.transform.position.x, Agent.Value.transform.position.z, Location.Value.x, Location.Value.z);
        nvmScript.startTraverseCoroutine();
        return Status.Running;
    }

    protected override Status OnUpdate()
    {
        return Status.Success;
    }

    protected override void OnEnd()
    {
    }
}

