using System;
using Unity.Behavior;
using UnityEngine;
using Action = Unity.Behavior.Action;
using Unity.Properties;


namespace Scripts.Player.Actions
{
[Serializable, GeneratePropertyBag]
[NodeDescription(name: "WaitForMoveInput", story: "Waits for player movement",category: "Action", id: "155922a8f4ba6d4e22f052dc913ca52b")]
public partial class WaitForMoveInputAction : Action{
    private static readonly int IsWalkingHash = Animator.StringToHash("IsWalking");
    private BehaviorInputReader inputReader;
    private Status status;
    private Animator animator;

    [SerializeReference] public BlackboardVariable<Vector2> Direction;
    [SerializeReference] public BlackboardVariable<EWalkState> WalkState;

    protected override void OnSetup(){
        inputReader = GameObject.GetComponent<BehaviorInputReader>();
        if(inputReader == null){
            Debug.LogError("WaitForMoveInputAction: BehaviorInputReader component not found on GameObject.");
        }
        animator = GameObject.GetComponent<Animator>();
        if(animator == null){
            Debug.LogError("WaitForMoveInputAction: Animator component not found on GameObject.");
        }
    }

    protected override Status OnStart(){
        status = Status.Running;
        if(inputReader == null || animator == null){
            return Status.Failure;
        }
        animator.SetBool(IsWalkingHash, false);
        return Status.Running;
    }

    protected override Status OnUpdate(){

        Debug.Log($"WaitForMoveInputAction OnUpdate: MoveDirection = {inputReader.MoveDirection}");
        if(inputReader.MoveDirection != Vector2.zero){

            status = Status.Success;
            animator.SetBool(IsWalkingHash, true);
            WalkState.Value = EWalkState.Walking;
        }
        return Status.Running;
    }

    protected override void OnEnd(){
        Debug.Log($"WalkState is {WalkState.Value} ");
    }
}}
