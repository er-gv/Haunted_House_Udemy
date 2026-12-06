using UnityEngine;

namespace erezg.hauntedHouse.Puzzle
{
[RequireComponent(typeof(MeshRenderer))]
[RequireComponent(typeof(Collider))]
public class Key : MonoBehaviour {
    [SerializeField] private KeySO keyData;
    private const string playerTag = "Player";
    private Collider keyCollider;

    private void Awake(){
        keyCollider = GetComponent<Collider>();
        if (keyCollider == null){
            Debug.LogError($"Key on {name} needs a Collider component.", this);
        }
    }

    private void OnEnable(){
        GameEvents.UnlockDoor += OnUnlockDoor;
    }

    private void OnDisable(){
        GameEvents.UnlockDoor -= OnUnlockDoor;
    }

    private void OnTriggerEnter(Collider other){
        if (!other.CompareTag(playerTag)) return;
        keyCollider.enabled = false;
        GameEvents.RaiseUnlockDoor(keyData);
    }

    private void OnUnlockDoor(KeySO unlockedWith){
        if (unlockedWith != keyData) return;
        Destroy(gameObject);
    }
}}
