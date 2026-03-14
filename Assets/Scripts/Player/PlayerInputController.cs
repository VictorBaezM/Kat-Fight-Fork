using System;
using System.Collections;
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


        private Animator _animator;
        private Vector2 _motion;
        private CharacterController _characterController;
        private BackgroundMusicController _backgroundMusicController;

        private bool jumping;
        private bool grounded;
        private bool dancing;
        private Vector2 targetDirection;
        private Vector3 playerVelocity;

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
        }

        private void Update()
        {   
            // Stop all player motion when talking to something
            if (talking)
            {
                _motion = Vector2.zero;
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

            _animator.SetFloat("vely", _motion.y);
            _animator.SetFloat("velx", _motion.x);
            _animator.SetBool("falling", !grounded);
            _animator.SetBool("jumping", jumping);

            var pitch = targetDirection.y * Time.deltaTime;
            pitch = Math.Clamp(pitch, -80f, 80f);
            var yaw = targetDirection.x * Time.deltaTime;

            transform.rotation = Quaternion.Euler(pitch, yaw, 0);


            jumping = false;
        }

        private void OnAnimatorMove()
        {
            var rootMotion = _animator.deltaPosition;
            rootMotion *= playerSpeed;
            rootMotion.y = playerVelocity.y * Time.deltaTime;

            _characterController.Move(rootMotion);
        }

        public void OnMove(InputValue value)
        {
            _motion = value.Get<Vector2>();
        }

        public void OnJump(InputValue value)
        {
            jumping = value.isPressed;
        }

        public void OnLook(InputValue value)
        {
            targetDirection = value.Get<Vector2>();
        }

        IEnumerator StopDancing()
        {
            yield return new WaitWhile(() => _animator.GetCurrentAnimatorStateInfo(0).IsName("StartDance"));
            yield return new WaitForSeconds(3f);
            _animator.SetBool("dance", false);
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
    }
}