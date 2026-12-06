using UnityEngine;

namespace erezg.hauntedHouse.Enemies
{
    public class YRoator : MonoBehaviour{
        [SerializeField] private float rotationSpeed = 90f;
        [SerializeField] private float minAngle = -45f;
        [SerializeField] private float maxAngle = 45f;
        [SerializeField] private AnimationCurve easingCurve = new AnimationCurve(new Keyframe(0f, 0f, 0f, 2f), new Keyframe(1f, 1f, 0f, 0f));

        private Quaternion startRotation;
        private AnimationCurve activeCurve;
        private float progress;

        private void Awake(){
            // Remember the starting rotation so the swing is applied as an offset from it.
            startRotation = transform.localRotation;
            // Copy the easing curve once. Later Inspector edits do not change the running motion.
            activeCurve = new AnimationCurve(easingCurve.keys);
        }

        private void Update(){
            // Runs every frame. Advances the swing and applies the new rotation.
            PingPongRotation();
        }

        private void PingPongRotation(){
            // Accumulate progress instead of using Time.time, so changing rotationSpeed does not make the object jump.
            progress += rotationSpeed * Time.deltaTime;
            float span = Mathf.Abs(maxAngle - minAngle);
            // Bounce progress between 0 and span, then normalize it to 0-1. InverseLerp returns 0 when span is 0.
            float t = Mathf.InverseLerp(0f, span, Mathf.PingPong(progress, span));
            // Shape the position with the easing curve. LerpUnclamped lets overshooting curves pass the angle limits.
            float angle = Mathf.LerpUnclamped(minAngle, maxAngle, activeCurve.Evaluate(t));
            transform.localRotation = startRotation * Quaternion.Euler(0f, angle, 0f);
        }
    }
}
