using UnityEngine;

namespace erezg.hauntedHouse.Enemies
{
    public class Spin : MonoBehaviour{
        [SerializeField] private float rotationSpeed = 90f;
        [SerializeField] private Vector3 rotationAxis = Vector3.up;
        
        private Quaternion startRotation;
        private float progress;

        private void Awake(){
            // Remember the starting rotation so the swing is applied as an offset from it.
            startRotation = transform.localRotation;
            // Copy the easing curve once. Later Inspector edits do not change the running motion.
        
        }

        private void Update(){
            // Runs every frame. Advances the swing and applies the new rotation.
            progress = Mathf.Repeat(progress + Time.deltaTime * rotationSpeed, 360f);
            transform.localRotation = startRotation * Quaternion.AngleAxis(progress, rotationAxis);
        }

        
    }
}
