using UnityEngine.Events;
namespace Scripts
{
    public class GameEvents{
        public static event UnityAction PlayerCaught;
        public static event UnityAction PlayerEscaped;

        public static void RaisePlayerCaught(){
            PlayerCaught?.Invoke();
        }

        public static void RaisePlayerEscaped(){
            PlayerEscaped?.Invoke();
        }
    }
}
