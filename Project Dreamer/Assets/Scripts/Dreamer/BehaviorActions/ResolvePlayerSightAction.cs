using System;
using Unity.Behavior;
using UnityEngine;
using Action = Unity.Behavior.Action;
using Unity.Properties;

[Serializable, GeneratePropertyBag]
[NodeDescription(name: "ResolvePlayerSight", story: "Resolve player in sight", category: "Action", id: "d174c2d64130bea33d1d3149fdd44cda")]
public partial class ResolvePlayerSightAction : Action
{
    [SerializeReference] public BlackboardVariable<StarManager> Star;
    protected override Status OnStart()
    {
        //Resets star's state
        Star.Value.UpdateStar(StarState.Wander);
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

