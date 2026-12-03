using System;
using Unity.Behavior;
using UnityEngine;

[Serializable, Unity.Properties.GeneratePropertyBag]
[Condition(name: "PlayerInLOS", story: "Player in [LOS] [Star]?", category: "Conditions", id: "f680489602158e15469b887b2a86af33")]
public partial class PlayerInLosCondition : Condition
{
    [SerializeReference] public BlackboardVariable<DreamerSight> LOS;
    [SerializeReference] public BlackboardVariable<StarManager> Star;
    public override bool IsTrue()
    {
        //Check if player's in view
            //Don't need a variable update since this can't interrupt itself
        if (LOS.Value.SeesPlayer)
        {
            Star.Value.UpdateStar(StarState.Scared);
            return true;
        }

        return false;
    }

    public override void OnStart()
    {
    }

    public override void OnEnd()
    {
    }
}
