using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

namespace erezg.hauntedHouse.NPC
{
[RequireComponent(typeof(Collider))]
public class Dialogue : MonoBehaviour {
    [SerializeField] private string characterName;
    [SerializeField] private Color characterNameColor = Color.white;
    [SerializeField] private List<string> dialogueLines;

    private int dialogueIndex = 0;

    
    private InputAction interactAction;

    private void Awake(){
        interactAction = InputSystem.actions.FindAction("Player/Interact");
        if (interactAction == null){
            Debug.LogError($"Dialogue on {name} could not find the Player/Interact input action.", this);
        }
    }

    private void OnTriggerEnter(Collider other){
        if (!other.CompareTag(GameTags.Player)) return;
        interactAction.performed += OnInteract;
        Register();
        GameEvents.RaiseAllowEndGame();
    }

    private void OnTriggerExit(Collider other){
        if (!other.CompareTag(GameTags.Player)) return;
        interactAction.performed -= OnInteract;
        Unregister();
    }

    

    private void Register(){
        Unregister(); // never double-register if Enter fires twice
        GameEvents.RaiseEnableDialogue(dialogueLines[dialogueIndex], characterName, characterNameColor);
        dialogueIndex = (dialogueIndex + 1) % dialogueLines.Count;
        if (interactAction == null) return;
        interactAction.performed += OnInteract;
    }

    private void Unregister(){
        GameEvents.RaiseDisableDialogue();
        if (interactAction == null) return;
        interactAction.performed -= OnInteract;
    }
    
    
    private void OnEnable(){
        interactAction = InputSystem.actions.FindAction("Player/Interact");
        if(interactAction == null){
            Debug.LogError($"Dialogue on {name} could not find the Player/Interact input action.", this);
        }
        GameEvents.ReplayLevel += Reset;

    }

    private void OnDisable(){
        //GameEvents.ShowDialogue -= OnShowDialogue;
        if (interactAction == null) return;
        interactAction.performed -= OnInteract;
        GameEvents.ReplayLevel -= Reset;
    }

    
    private void OnInteract(InputAction.CallbackContext context){
        GameEvents.RaiseShowDialogue(dialogueLines[dialogueIndex]);
        dialogueIndex = (dialogueIndex + 1) % dialogueLines.Count;
    }

    private void Reset(){
        dialogueIndex = 0;
    }

    
}}
