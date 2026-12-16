using UnityEngine;

namespace erezg.hauntedHouse.Puzzle
{
[RequireComponent(typeof(MeshRenderer))]
[RequireComponent(typeof(Collider))]
public class Door : MonoBehaviour {
    [SerializeField] private KeySO keyData;
    [SerializeField] private Transform hinge;
    private bool unlocked = false;
    private MeshRenderer doorRenderer;
    private Collider doorCollider;

    private void Awake(){
        doorRenderer = GetComponent<MeshRenderer>();
        if (doorRenderer == null){
            Debug.LogError($"Door on {name} needs a MeshRenderer component.", this);
        }
        doorCollider = GetComponent<Collider>();
        if (doorCollider == null){
            Debug.LogError($"Door on {name} needs a Collider component.", this);
        }
    }

    private void OnEnable(){
        GameEvents.UnlockDoor += OnUnlockDoor;
        GameEvents.ReplayLevel += Reset;
    }

    private void OnDisable(){
        GameEvents.UnlockDoor -= OnUnlockDoor;
        GameEvents.ReplayLevel -= Reset;
    }

    private void OnUnlockDoor(KeySO unlockedWith){
        if (unlocked) return;
        if (unlockedWith != keyData) return;
        unlocked = true;
        // Rotate the door around the hinge point so it looks open.
        Transform pivot = hinge != null ? hinge : transform;
        pivot.Rotate(0f, -30f, 0f);
    }

    private void OnPlayerCollision(){
        if (!unlocked) return;
        doorRenderer.enabled = false;
        doorCollider.enabled = false;
    }

    private void Reset() {
        unlocked = false;
        doorRenderer.enabled = true;
        doorCollider.enabled = true;
        Transform pivot = hinge != null ? hinge : transform;
        pivot.Rotate(0f, 0f, 0f);
    }
}}
