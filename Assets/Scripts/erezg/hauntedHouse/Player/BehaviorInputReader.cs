using UnityEngine;
using UnityEngine.InputSystem;
namespace erezg.hauntedHouse.Player
{
    public class BehaviorInputReader : MonoBehaviour{
        private InputAction moveAction;

        public Vector2 MoveDirection { get; private set; }
        [SerializeField] private float speed = 5f;

        private void Awake(){
            // Subscribed here, not in OnEnable, so the reset still arrives while this component is disabled.
            GameEvents.FadeScreenReset += OnFadeScreenReset;
        }

        private void OnDestroy(){
            GameEvents.FadeScreenReset -= OnFadeScreenReset;
        }

        private void OnFadeScreenReset(){
            if(moveAction == null) return;
            // Remove first so the move callbacks are never registered twice.
            moveAction.performed -= OnMovePerformed;
            moveAction.canceled -= OnMoveCanceled;
            moveAction.performed += OnMovePerformed;
            moveAction.canceled += OnMoveCanceled;
        }

        private void OnEnable(){
            moveAction = InputSystem.actions.FindAction("Player/Move");
            moveAction.performed += OnMovePerformed;
            moveAction.canceled += OnMoveCanceled;
           
        }

        private void OnDisable(){
            if(moveAction == null) return;
            moveAction.performed -= OnMovePerformed;
            moveAction.canceled -= OnMoveCanceled;
            MoveDirection = Vector2.zero;
        }


        public void OnMovePerformed(InputAction.CallbackContext context){
            MoveDirection = context.ReadValue<Vector2>();
        }

        public void OnMoveCanceled(InputAction.CallbackContext context){
            MoveDirection = Vector2.zero;
        }            
    }}
