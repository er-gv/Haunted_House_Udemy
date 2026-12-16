
using Unity.Cinemachine;
using Unity.Cinemachine.TargetTracking;
using UnityEngine;
namespace erezg.hauntedHouse.Player
{
[RequireComponent(typeof(CharacterController))]
[RequireComponent(typeof(BehaviorInputReader))]
[RequireComponent(typeof(CinemachineCamera))]
    public class PlayerController : MonoBehaviour{

        private const string playerCollisionMessage = "OnPlayerCollision";
        private Vector3 playerSpawnPosition;
        private CharacterController characterController;
        private BehaviorInputReader behaviorInputReader;
        private CinemachineFollow cinemachineFollow;
        [SerializeField] private CinemachineCamera followCamera;
        [SerializeField] private float followDistance = 6f;
        private CinemachineHardLookAt hardLookAt;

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
             //SetupFollowCamera();
        }


       private void OnEnable(){
            GameEvents.PlayerCaught += OnPlayerCaught;
            GameEvents.PlayerEscaped += OnPlayerEscaped;
            GameEvents.RespawnPlayer += OnRespawnPlayer;
            GameEvents.ReplayLevel += Restart;
        }

        private void OnDisable(){
            GameEvents.PlayerCaught -= OnPlayerCaught;
            GameEvents.PlayerEscaped -= OnPlayerEscaped;
            GameEvents.RespawnPlayer -= OnRespawnPlayer;
            GameEvents.ReplayLevel -= Restart;
        }

        private void OnControllerColliderHit(ControllerColliderHit hit){
            hit.gameObject.SendMessage(playerCollisionMessage, SendMessageOptions.DontRequireReceiver);
        }

        
        private void OnPlayerCaught(){
            behaviorInputReader.enabled = false;
        }

        private void OnPlayerEscaped(){
            behaviorInputReader.enabled = false;
        }   
        
        private void OnRespawnPlayer(){
            // CharacterController overrides direct transform writes while enabled, so disable it around the move.
            bool wasEnabled = characterController.enabled;
            characterController.enabled = false;
            transform.position = playerSpawnPosition;
            //cinemachineFollow.
            characterController.enabled = wasEnabled;
            
        }

        public void Restart(){
            characterController.enabled = false;
            gameObject.transform.position = playerSpawnPosition;
            behaviorInputReader.enabled = true;
            characterController.enabled = true;
            
        }
    }
}
