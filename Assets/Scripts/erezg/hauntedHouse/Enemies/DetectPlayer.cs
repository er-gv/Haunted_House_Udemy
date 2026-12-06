using UnityEngine;
namespace erezg.hauntedHouse.Enemies
{
    [RequireComponent(typeof(Collider))]
    public class DetectPlayer : MonoBehaviour{
        private Collider fieldOfView;
        private Collider enemyCollider;
        private const string playerTag = "Player";
        private bool playerDetected;

        private void Awake(){
            fieldOfView = GetComponent<Collider>();
            if (fieldOfView == null){
                Debug.LogError($"DetectPlayer on {name} needs a trigger Collider (FieldOfView). Disabling component.", this);
                enabled = false;
            }
            enemyCollider = transform.parent != null ? transform.parent.GetComponent<Collider>() : null;
            if (enemyCollider == null){
                Debug.LogError($"DetectPlayer on {name} needs a Collider on its parent Enemy to cast from. Disabling component.", this);
                enabled = false;
            }
        }

        private void OnTriggerEnter(Collider other){
            TryDetect(other);
        }

        private void OnTriggerStay(Collider other){
            TryDetect(other);
        }

        private void OnTriggerExit(Collider other){
            if (!other.CompareTag(playerTag)) return;
            playerDetected = false;
        }

        private void TryDetect(Collider other){
            if (!other.CompareTag(playerTag)) return;
            if (!HasLineOfSight(other)){
                playerDetected = false;
                return;
            }
            if (playerDetected) return;
            playerDetected = true;
            GameEvents.RaisePlayerCaught();
            Debug.Log($"{other.name} entered the field of view of {name}.", this);
        }

        private bool HasLineOfSight(Collider target){
            Vector3 origin = enemyCollider.bounds.center;
            Vector3 targetPoint = target.bounds.center;
            bool hitSomething = Physics.Linecast(origin, targetPoint, out RaycastHit hit, Physics.DefaultRaycastLayers, QueryTriggerInteraction.Ignore);
            bool visible = !hitSomething || hit.collider.CompareTag(playerTag);
            Vector3 endPoint = hitSomething ? hit.point : targetPoint;
            Debug.DrawLine(origin, endPoint, visible ? Color.green : Color.red);
            return visible;
        }
    }
}
