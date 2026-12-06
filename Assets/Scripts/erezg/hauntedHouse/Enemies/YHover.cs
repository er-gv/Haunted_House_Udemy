using UnityEngine;

namespace erezg.hauntedHouse.Enemies
{
    public class YHover : MonoBehaviour{
        [SerializeField] private float minDelta = -0.5f;
        [SerializeField] private float maxDelta = 0.5f;
        [SerializeField] private float hoverSpeed = 0.5f;
        [SerializeField] private AnimationCurve easingCurve = new AnimationCurve(new Keyframe(0f, 0f, 0f, 0f), new Keyframe(0.5f, 0.2929f, 1.1107f, 1.1107f), new Keyframe(1f, 1f, 1.5708f, 0f));

        private AnimationCurve activeCurve;
        private Collider hoverCollider;
        private float t;
        private float direction = 1f;
        private float minHeight => transform.position.y + minDelta;
        private float maxHeight => transform.position.y + maxDelta; 

        private void Awake(){
            hoverCollider = GetComponent<Collider>();
            if (hoverCollider == null){
                Debug.LogError($"YHover on {name} needs a Collider to detect obstacles. Disabling component.", this);
                enabled = false;
                return;
            }
            // Copy the easing curve once. Later Inspector edits do not change the running motion.
            activeCurve = new AnimationCurve(easingCurve.keys);
        }

        private void Update() {
            // Work out where the object would be after this frame, before any collision check.
            // Span is the distance between the two heights. The max() avoids dividing by zero.
            float nextT, nextY, dy;
            GetNextStep(out nextT, out nextY, out dy);
            if (!CanMove(dy)) return;
            // Path is clear, so commit the new position. X and Z are left unchanged.
            Step(nextT, nextY);
        }

        private void Step(float nextT, float nextY) {
            t = nextT;
            transform.position = new Vector3(transform.position.x, nextY, transform.position.z);

            // Reverse at the ends of the range so the motion keeps going back and forth.
            if (t >= 1f) {
                direction = -1f;
            } else if (t <= 0f) {
                direction = 1f;
            }
        }


        private void GetNextStep(out float nextT, out float nextY, out float dy) {
            float span = Mathf.Max(maxHeight - minHeight, 0.0001f);
            // Advance the position along the 0-1 range. Speed is in world units per second.
            nextT = Mathf.Clamp01(t + direction * hoverSpeed * Time.deltaTime / span);
            // Shape the position with the easing curve and convert it to a world height.
            nextY = Mathf.LerpUnclamped(minHeight, maxHeight, activeCurve.Evaluate(nextT));
            dy = nextY - transform.position.y;
        }


        private bool CanMove(float dy) {
            // Make sure the collider's bounds match last frame's transform before casting.
            Physics.SyncTransforms();
            // Cast the collider's box along the direction of travel. A hit means something is in the way.
            // Colliders the box already overlaps are not reported, so the object does not hit itself.
            if (Mathf.Abs(dy) > 0f && Physics.BoxCast(hoverCollider.bounds.center, hoverCollider.bounds.extents, Vector3.up * Mathf.Sign(dy), out _, Quaternion.identity, Mathf.Abs(dy), Physics.DefaultRaycastLayers, QueryTriggerInteraction.Ignore)) {
                // Reverse direction and stay where we are. The next frame moves the other way.
                direction = -direction;
                return false;
            }

            return true;
        }

    }
}
