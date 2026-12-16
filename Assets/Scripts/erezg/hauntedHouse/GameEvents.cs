using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;
namespace erezg.hauntedHouse
{
    public class GameEvents{
        public static event UnityAction PlayerCaught;
        public static event UnityAction PlayerEscaped;
        public static event UnityAction AllowEndGame;
        
        public static event UnityAction RespawnPlayer;
        
        public static event UnityAction ReplayLevel;
        public static event UnityAction NextLevel;
        public static event UnityAction QuitGame;
        
        public static event UnityAction<string, string, Color> EnableDialogue;
        public static event UnityAction DisableDialogue;
        public static event UnityAction<Puzzle.KeySO> UnlockDoor;
        public static event UnityAction<string> ShowDialogue;

        public static void RaiseUnlockDoor(Puzzle.KeySO keyData){
            Debug.Log("GameEvents: UnlockDoor event raised.");
            UnlockDoor?.Invoke(keyData);
        }
    
        public static void RaiseShowDialogue(string dialogueLine){
            ShowDialogue?.Invoke(dialogueLine);
        }

        public static void RaisePlayerCaught(){
            PlayerCaught?.Invoke();
        }

        public static void RaiseAllowEndGame(){
            AllowEndGame?.Invoke();
        }

        public static void RaisePlayerEscaped(){
            Debug.Log("GameEvents: PlayerEscaped event raised.");
            PlayerEscaped?.Invoke();
        }

        public static void RaiseReplayLevel(){
            ReplayLevel?.Invoke();
        }

        public static void RaiseNextLevel(){
            NextLevel?.Invoke();
        }

        public static void RaiseQuitGame(){
            QuitGame?.Invoke();
        }

        public static void RaiseRespawnPlayer(){
            Debug.Log("GameEvents: RespawnPlayer event raised.");
            RespawnPlayer?.Invoke();
        }

        
        public static void RaiseEnableDialogue(string initialLine = "Invalid dialogue line", string speakerName = "Invalid Speaker Name", Color textColor = default){
            EnableDialogue?.Invoke(initialLine, speakerName, textColor);
        }

        public static void RaiseDisableDialogue(){
            DisableDialogue?.Invoke();
        }
    }
}
