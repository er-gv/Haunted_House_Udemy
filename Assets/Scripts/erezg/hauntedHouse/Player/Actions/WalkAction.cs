using System;
using Unity.Behavior;
using UnityEngine;
using Action = Unity.Behavior.Action;
using Unity.Properties;

namespace erezg.hauntedHouse.Player.Actions
{
[Serializable, GeneratePropertyBag]
[NodeDescription(name: "Walk", story: "Player turn to [Direction] at [SpinSpeed] then moves forward as [Speed]", category: "Action", id: "09fe18c66d02911cb73483f7a5b41454")]
public partial class WalkAction : Action{
    
    [SerializeReference] public BlackboardVariable<Vector2> Direction;
    [SerializeReference] public BlackboardVariable<float> SpinSpeed;
    [SerializeReference] public BlackboardVariable<float> Speed;
    [SerializeReference] public BlackboardVariable<EWalkState> WalkState;

    private static readonly int IsWalkingHash = Animator.StringToHash("IsWalking");
    private BehaviorInputReader inputReader;
    private CharacterController PlayerController;
    private Animator animator;
    

    protected override Status OnStart(){
        inputReader = GameObject.GetComponent<BehaviorInputReader>();
        if(inputReader == null){
            Debug.LogError("WalkAction: BehaviorInputReader component not found on GameObject.");
            return Status.Failure;
        }
        animator = GameObject.GetComponent<Animator>();
        if(animator == null){
            Debug.LogError("WalkAction: Animator component not found on GameObject.");
            return Status.Failure;
        }
        PlayerController = GameObject.GetComponent<CharacterController>();
        if(PlayerController == null){
            Debug.LogError("WalkAction: CharacterController component not found on GameObject.");
            return Status.Failure;
        }
        Debug.Log($"WalkAction started running.");
        Debug.Log($"WalkState is {WalkState.Value} ");
        return Status.Running;
    }

    protected override Status OnUpdate(){
        
        Vector2 input = inputReader.MoveDirection;
        if(input == Vector2.zero){
            WalkState.Value = EWalkState.Idle;
            animator.SetBool(IsWalkingHash, false);
            return Status.Success;   
        }
        animator.SetBool(IsWalkingHash, true);
        WalkState.Value = EWalkState.Walking;
        Direction.Value = input;
        
        
        Vector3 flatDirection = new Vector3(input.x, 0f, input.y).normalized;
        Quaternion targetRotation = Quaternion.LookRotation(flatDirection);
        GameObject.transform.rotation = Quaternion.RotateTowards(
            GameObject.transform.rotation,
            targetRotation,
            SpinSpeed.Value * Time.deltaTime
        );
        PlayerController.Move(Speed.Value * Time.deltaTime * GameObject.transform.forward);
        return Status.Running;
    }

    protected override void OnEnd() {
        Debug.Log($"WalkState is {WalkState.Value} ");
    }
}}
