using UnityEngine;
using UnityEngine.InputSystem;
namespace Scripts.Player
{
    public class BehaviorInputReader : MonoBehaviour{
        private InputAction moveAction;

        public Vector2 MoveDirection { get; private set; }
        [SerializeField] private float speed = 5f;

        private void OnEnable(){
            moveAction = InputSystem.actions.FindAction("Player/Move");
            moveAction.performed += OnMovePerformed;
            moveAction.canceled += OnMoveCanceled;
        }

        private void OnDisable(){
            if(moveAction != null){
                moveAction.performed -= OnMovePerformed;
                moveAction.canceled -= OnMoveCanceled;
            }
        }

        public void OnMovePerformed(InputAction.CallbackContext context){
            MoveDirection = context.ReadValue<Vector2>();
        }

        public void OnMoveCanceled(InputAction.CallbackContext context){
            MoveDirection = Vector2.zero;
        }            
    }}
