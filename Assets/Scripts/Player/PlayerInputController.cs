using System;
using System.Collections;
using Unity.Cinemachine;
using Unity.VisualScripting;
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
        [SerializeField] private float gravityValue = -9.81f;
        [SerializeField] private float jumpHeight = 1.5f;
        [SerializeField] private GameObject musicController;
        private Transform _camera;
        private Vector2 _smoothedMotion;


        private Animator _animator;
        private CharacterController _characterController;
        private BackgroundMusicController _backgroundMusicController;

        private bool jumping;
        private bool grounded;
        private bool dancing;
        private Vector3 playerVelocity;
        private float rotationSpeed = 100f;


        private Vector2 look;
        private Vector2 move;


        // talking state. NOTE: probably better way to do this with state machines? Like Exploring, Fighting, Talking instead
        public bool talking { get; set; } = false;

        // Whatever the player is standing next to
        private InterfaceInteractable _currentInteractable;

        private void Awake()
        {
            _animator = GetComponent<Animator>();
            _characterController = GetComponent<CharacterController>();
            _backgroundMusicController = musicController.GetComponent<BackgroundMusicController>();
            _animator.applyRootMotion = true;
            _camera = transform.Find("PlayerCam");
        }

        private void OnMove(InputValue value)
        {
            move = value.Get<Vector2>();
        }

        private void OnLook(InputValue value)
        {
            look = value.Get<Vector2>();
        }

        public void OnJump(InputValue value)
        {
            jumping = value.isPressed;
        }


        private void Update()
        {   
            // Stop all player motion when talking to something
            if (talking)
            {
                move = Vector2.zero;
                jumping = false;
            }

            var state = _animator.GetCurrentAnimatorStateInfo(0);
            dancing = state.IsTag("Dance");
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

            var isFalling = !grounded && playerVelocity.y < -2.0f && !jumping; // Only "fall" if moving down

            var finalMove = Vector3.zero;
            if (true)
            {
                // handle moving relative to where the player is "looking"
                var localMove = new Vector3(move.x, 0, move.y);
                finalMove = transform.TransformDirection(localMove);
                finalMove *= playerSpeed;
                _animator.SetFloat("velx", move.x);
                _animator.SetFloat("vely", move.y);
            }
            else
            {
                _animator.SetFloat("velx", 0f);
                _animator.SetFloat("vely", 0f);
            }
            
            finalMove.y = playerVelocity.y;
            
            _characterController.Move(finalMove * Time.deltaTime);

            transform.Rotate(0, look.x * rotationSpeed * Time.deltaTime, 0f);
            
            _animator.SetBool("falling", isFalling);
            _animator.SetBool("jumping", jumping);
            jumping = false;
        }

        IEnumerator StopDancing()
        {
            yield return new WaitWhile(() => _animator.GetCurrentAnimatorStateInfo(0).IsName("StartDance"));
            yield return new WaitForSeconds(3f);
            _animator.SetBool("dance", false);
        }

        private void OnAnimatorMove()
        {
            var rootMotion = _animator.deltaPosition;
            var finalMove = transform.TransformDirection(rootMotion);

            _characterController.Move(finalMove);
        }

        private void OnAttack(InputValue value)
        {
            if (value.isPressed && _backgroundMusicController.onBeat > 0)
            {
                _animator.SetBool("dance", true);
                StartCoroutine(StopDancing());
            }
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
        
        
        // private void OnTriggerEnter(Collider other)
        // {
        //     Debug.Log(other.ToString());
        //     if (other.gameObject.CompareTag("Projectile"))
        //     {
        //         Debug.Log("I am hit!");
        //     }
        // }
    }
}