using System;
using Unity.Behavior;
using UnityEngine;
using Action = Unity.Behavior.Action;
using Unity.Properties;

[Serializable, GeneratePropertyBag]
[NodeDescription(name: "FullResolve", story: "Wipe current stimuli", category: "Action", id: "ff822ee9a890363ed66ffb6df3040613")]
public partial class FullResolveAction : Action
{

    [SerializeReference] public BlackboardVariable<LastHeardSound> TargetSound;
    [SerializeReference] public BlackboardVariable<LastHeardSound> NewTargetSound;
    [SerializeReference] public BlackboardVariable<Boolean> IsInvestigatingLoud;
    [SerializeReference] public BlackboardVariable<Boolean> IsInvestigatingSoft;
    [SerializeReference] public BlackboardVariable<Vector3> TargetPosition;
    [SerializeReference] public BlackboardVariable<GameObject> Item;
    [SerializeReference] public BlackboardVariable<Boolean> SawItem;

    protected override Status OnStart()
    {
        //Essentially wiping any stimuli that were active when the player stepped into view.
        //This is done since it's a long enough pause that it can cause a chain reaction of odd resolves.

        if (TargetSound.Value)
        {
            //Updates previous sound and nulls target sound
            UnityEngine.Object.Destroy(TargetSound.Value);
        }

        TargetSound.Value = null;
        IsInvestigatingLoud.Value = false;
        IsInvestigatingSoft.Value = false;

        //Also resetting target position to navigate to
        TargetPosition.Value = Vector3.zero;

        //Resets values
        Item.Value = null;
        SawItem.Value = false;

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

