using erezg.hauntedHouse.Player;
using UnityEngine;

namespace erezg.hauntedHouse.Puzzle
{
[RequireComponent(typeof(Collider))]
public class Escape : MonoBehaviour {
    private bool didTalkedToNPC;

    private void Awake(){
        didTalkedToNPC = false;
    }

    private void OnEnable(){
        GameEvents.AllowEndGame += OnAllowEndGame;
        GameEvents.ReplayLevel += Reset;
    }

    private void OnDisable(){
        GameEvents.AllowEndGame -= OnAllowEndGame;
        GameEvents.ReplayLevel -= Reset;
    }

    private void Reset() => didTalkedToNPC = false;
    private void OnAllowEndGame(){
        didTalkedToNPC = true;
    }

    private void OnTriggerEnter(Collider other){
        if (!didTalkedToNPC) {
            Debug.Log("Player tried to escape without talking to the NPC. Escape is not allowed.");
            return;}
        if (!other.CompareTag(GameTags.Player)) {
            Debug.Log("An object other than the player entered the escape area.");
            return;}
        GameEvents.RaisePlayerEscaped();
    }
}}
