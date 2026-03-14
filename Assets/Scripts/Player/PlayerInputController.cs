using System;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.Serialization;

namespace Player
{
    
        
    [RequireComponent(typeof(PlayerInput))]
    [RequireComponent(typeof(Animator))]
    [RequireComponent(typeof(CharacterController))]
    public class PlayerInputController : MonoBehaviour
    {
        [SerializeField] private float playerSpeed = 5.0f;
        [SerializeField] private Transform cameraTransform;
        [SerializeField] private float gravityValue = -9.81f;
        [SerializeField] private float jumpHeight = 1.5f;

        
        private Animator _animator;
        private Vector2 _motion;
        private CharacterController _characterController;


        private bool jumping;
        private bool grounded;
        private Vector3 playerVelocity;

        // talking state. NOTE: probably better way to do this with state machines? Like Exploring, Fighting, Talking instead
        public bool talking { get; set; } = false;

        // Whatever the player is standing next to
        private InterfaceInteractable _currentInteractable;

        private void Awake()
        {
            _animator = GetComponent<Animator>();
            _characterController = GetComponent<CharacterController>();
        }

        private void Update()
        {   

            // Stop all player motion when talking to something
            if (talking)
            {
                _motion = Vector2.zero;
                jumping = false;
            }

            grounded = _characterController.isGrounded;
            if (grounded && playerVelocity.y < 0f)
            {
                playerVelocity.y = -2f;
            }

            if (grounded && jumping)
            {
                playerVelocity.y = Mathf.Sqrt(jumpHeight * -2f * gravityValue);
            }

            playerVelocity.y += gravityValue * Time.deltaTime;
            
            // var finalMove = move * playerSpeed + Vector3.up * playerVelocity.y;
            
            _animator.SetFloat("vely", _motion.y);
            _animator.SetFloat("velx", _motion.x);
            _animator.SetBool("falling", !grounded);
            _animator.SetBool("jumping", jumping);
            
            jumping = false;
        }
        
        private void OnAnimatorMove()
        {
            var rootMotion = _animator.deltaPosition;
            rootMotion.y = playerVelocity.y * Time.deltaTime;

            _characterController.Move(rootMotion * playerSpeed);
        }

        public void OnMove(InputValue value)
        {
            _motion = value.Get<Vector2>();
        }

        public void OnJump(InputValue value)
        {
            jumping = value.isPressed;
        }
        
        private void OnAttack(InputValue value)
        {
            _animator.SetBool("dance", value.isPressed);
        }

        public void OnInteract(InputValue value)
        {
            if (value.isPressed && _currentInteractable != null)
            {
                _currentInteractable.Interact();
            }
        }

        // Methods for OBJECTS to register themselves
        public void SetInteractable(InterfaceInteractable interactable)
        {
            _currentInteractable = interactable;
        }

        public void ClearInteractable()
        {
            _currentInteractable = null;
        }
    }
}