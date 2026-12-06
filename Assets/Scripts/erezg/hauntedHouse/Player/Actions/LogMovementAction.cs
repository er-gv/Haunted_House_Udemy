using System;
using Unity.Behavior;
using UnityEngine;
using Action = Unity.Behavior.Action;
using Unity.Properties;

namespace erezg.hauntedHouse.Player.Actions
{
[Serializable, GeneratePropertyBag]
[NodeDescription(name: "Log Movement", story: "[Player] heading to [Direction]", category: "Action/Debug", id: "78ec074cbbfb928d1734a2c904b2f2db")]
public partial class LogMovementAction : Action{
    [SerializeReference] public BlackboardVariable<GameObject> Player;
    [SerializeReference] public BlackboardVariable<Vector3> Direction;

    protected override Status OnStart(){
        return Status.Running;
    }

    protected override Status OnUpdate(){
        return Status.Success;
    }

    protected override void OnEnd() {
        Debug.Log($"Player {Player.Value.name} is heading to {Direction.Value}");
    }
}}
