using System;
using Unity.Behavior;
using UnityEngine;
using Action = Unity.Behavior.Action;
using Unity.Properties;
using UnityEngine.AI;
using System.Runtime.CompilerServices;

[Serializable, GeneratePropertyBag]
[NodeDescription(name: "Pick Up Item", story: "[Star] picks up [item]", category: "Action", id: "7fc043eb87c6000d98adb188f0f65f94")]
public partial class PickUpItemAction : Action
{
    [SerializeReference] public BlackboardVariable<GameObject> Star;
    [SerializeReference] public BlackboardVariable<GameObject> Item;
    [SerializeReference] public BlackboardVariable<GameObject> HeldItem;
    [SerializeReference] public BlackboardVariable<Boolean> HoldingItem;
    [SerializeReference] public BlackboardVariable<float> PickupRange;

    protected override Status OnStart()
    {
        //Access throwing script on Star
        DreamerThrowing throwing = Star.Value.GetComponent<DreamerThrowing>();

        //Distance between Star and item
        float distance = Vector3.Distance(Star.Value.transform.position, Item.Value.transform.position);

        //Only pick up if item is in range.
        if (throwing != null && distance < PickupRange.Value)
        {
            PickUp(throwing);

            return Status.Success;
        }

        //If the above didn't pass, check if the distance is <= range + 1
        if (distance > PickupRange.Value && distance <= (PickupRange.Value + 1))
        {
            //This effectively will allow for a pickup in any case unless the item is on the mesh but out of range,
                //in which case Star should move closer to it. 
          
            //Sample position
            if (NavMesh.SamplePosition(Item.Value.transform.position, out NavMeshHit hit, 0.5f, NavMesh.AllAreas))
            {
                //If the positions don't match, item isn't on mesh
                if (Item.Value.transform.position != hit.position)
                {
                    PickUp(throwing);
                    return Status.Success;
                }
            }

            //Item is far off mesh, pick up
            else
            {
                PickUp(throwing);
                return Status.Success;
            }
            
        }

        return Status.Failure;
    }

    /// <summary>
    /// All handling for picking up the item
    /// </summary>
    private void PickUp(DreamerThrowing throwing)
    {
        //Null out any velocity on the rigidbody so the item doesn't move oddly during pickup
        //This is mostly for accounting for if an item is picked up when it's still falling, letting Star "catch" items if they're close enough
        Rigidbody rigidbody = Item.Value.GetComponent<Rigidbody>();
        rigidbody.angularVelocity = Vector3.zero;
        rigidbody.linearVelocity = Vector3.zero;

        //Set held item as the item tied to blackboard
        throwing.SetHeldItem(Item.Value);
        HoldingItem.Value = true;
        HeldItem.Value = Item.Value;
    }

}



