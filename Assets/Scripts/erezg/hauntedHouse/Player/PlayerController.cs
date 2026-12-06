
using UnityEngine;


namespace erezg.hauntedHouse.Player
{
[RequireComponent(typeof(CharacterController))]
[RequireComponent(typeof(BehaviorInputReader))]
    public class PlayerController : MonoBehaviour{

        private const string playerCollisionMessage = "OnPlayerCollision";
        private Vector3 playerSpawnPosition;
        private CharacterController characterController;
        private BehaviorInputReader behaviorInputReader;
        

        private void Awake() {
             characterController = GetComponent<CharacterController>();
             if (characterController == null){
                 Debug.LogError($"PlayerController on {name} needs a CharacterController component.", this);
             }
             behaviorInputReader = GetComponent<BehaviorInputReader>();
             if (behaviorInputReader == null){
                 Debug.LogError($"PlayerController on {name} needs a BehaviorInputReader component.", this);
             }
             playerSpawnPosition = transform.position;
        }

       private void OnEnable(){
            GameEvents.PlayerCaught += OnPlayerCaught;
            GameEvents.FadeInComplete += OnFadeInComplete;
            GameEvents.FadeScreenReset += OnFadeScreenReset;
        }

        private void OnDisable(){
            GameEvents.PlayerCaught -= OnPlayerCaught;
            GameEvents.FadeInComplete -= OnFadeInComplete;
            GameEvents.FadeScreenReset -= OnFadeScreenReset;
        }

        private void OnControllerColliderHit(ControllerColliderHit hit){
            hit.gameObject.SendMessage(playerCollisionMessage, SendMessageOptions.DontRequireReceiver);
        }

        private void OnFadeScreenReset(){
            characterController.enabled = true;
        }

        private void OnPlayerCaught(){
            behaviorInputReader.enabled = false;
            characterController.enabled = false;
        }

        private void OnFadeInComplete(){
            // CharacterController overrides direct transform writes while enabled, so disable it around the move.
            bool wasEnabled = characterController.enabled;
            characterController.enabled = false;
            transform.position = playerSpawnPosition;
            characterController.enabled = wasEnabled;
        }

        public void Restart(){
            behaviorInputReader.enabled = true;
            characterController.enabled = true;   
        }
    }
}
