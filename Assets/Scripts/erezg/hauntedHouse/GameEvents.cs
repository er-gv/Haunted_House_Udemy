using UnityEngine;
using UnityEngine.Events;
namespace erezg.hauntedHouse
{
    public class GameEvents{
        public static event UnityAction PlayerCaught;
        public static event UnityAction PlayerEscaped;
        public static event UnityAction FadeInComplete;
        public static event UnityAction FadeScreenReset;
        public static event UnityAction<Puzzle.KeySO> UnlockDoor;

        public static void RaiseUnlockDoor(Puzzle.KeySO keyData){
            Debug.Log("GameEvents: UnlockDoor event raised.");
            UnlockDoor?.Invoke(keyData);
        }

        public static void RaisePlayerCaught(){
            Debug.Log("GameEvents: PlayerCaught event raised.");
            PlayerCaught?.Invoke();
        }

        public static void RaisePlayerEscaped(){
            Debug.Log("GameEvents: PlayerEscaped event raised.");
            PlayerEscaped?.Invoke();
        }

        public static void RaiseFadeInComplete(){
            Debug.Log("GameEvents: FadeInComplete event raised.");
            FadeInComplete?.Invoke();
        }

        public static void RaiseFadeScreenReset(){
            Debug.Log("GameEvents: FadeScreenReset event raised.");
            FadeScreenReset?.Invoke();
        }
    }
}
