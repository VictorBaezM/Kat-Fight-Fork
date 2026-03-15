using System;
using UnityEngine;
using UnityEngine.InputSystem;

namespace Player
{
    [RequireComponent(typeof(PlayerInput))]
    [RequireComponent(typeof(Animator))]
    [RequireComponent(typeof(CharacterController))]
    [RequireComponent(typeof(AudioSource))]
    public class PlayerInputController : MonoBehaviour
    {
        private const float RotationSpeed = 100f;

        private static readonly int DanceLevel = Animator.StringToHash("danceLevel");
        private static readonly int Dance = Animator.StringToHash("dance");
        private static readonly int Jumping = Animator.StringToHash("jumping");
        private static readonly int Falling = Animator.StringToHash("falling");
        private static readonly int Vely = Animator.StringToHash("vely");
        private static readonly int Velx = Animator.StringToHash("velx");

        [SerializeField] private float playerSpeed = 5.0f;
        [SerializeField] private float gravityValue = -9.81f;
        [SerializeField] private float jumpHeight = 1.5f;
        [SerializeField] private GameObject musicController;
        [SerializeField] private AudioClip footstep;

        private Animator _animator;
        private AudioSource _audioSource;
        private BackgroundMusicController _backgroundMusicController;
        private CharacterController _characterController;

        // Whatever the player is standing next to
        private InterfaceInteractable _currentInteractable;
        private bool _dancing;

        private bool _grounded;

        private bool _jumping;

        private Vector2 _look;
        private Vector2 _move;
        private Vector3 _playerVelocity = Vector3.zero;
        private Vector2 _smoothedMotion;
        private Vector3 _airVelocity;


        // talking state. NOTE: probably better way to do this with state machines? Like Exploring, Fighting, Talking instead
        public bool Talking { get; set; } = false;

        private void Awake()
        {
            _animator = GetComponent<Animator>();
            _characterController = GetComponent<CharacterController>();
            _backgroundMusicController = musicController.GetComponent<BackgroundMusicController>();
            _animator.applyRootMotion = true;
            _audioSource = GetComponent<AudioSource>();
        }

        private void Update()
        {
            // Stop all player motion when talking to something
            if (Talking)
            {
                _move = Vector2.zero;
                _jumping = false;
            }

            var state = _animator.GetCurrentAnimatorStateInfo(0);
            _dancing = state.IsTag("Dance");
            _grounded = _characterController.isGrounded;


            if (_grounded && _playerVelocity.y < 0f) _playerVelocity.y = -2f;

            if (_grounded && _jumping)
            {
                _playerVelocity.y = Mathf.Sqrt(jumpHeight * -2f * gravityValue);

                if (_move.magnitude > 0.1f)
                {
                    var localMove = new Vector3(_move.x, 0, _move.y);
                    _airVelocity = transform.TransformDirection(localMove) * playerSpeed;
                }
                else
                {
                    _airVelocity = Vector3.zero;
                }
            }

            _playerVelocity.y += gravityValue * Time.deltaTime;

            var isFalling = !_grounded && _playerVelocity.y < -2.0f && !_jumping; // Only "fall" if moving down
            
            var finalMove = _playerVelocity;
            if (_dancing)
            {
                finalMove = Vector3.zero;
            }
            else if ( _grounded && _move.magnitude > 0.1f)
            {
                // handle moving relative to where the player is "looking"
                var localMove = new Vector3(_move.x, 0, _move.y);
                finalMove = transform.TransformDirection(localMove);
                finalMove *= playerSpeed;
                _animator.SetFloat(Velx, _move.x);
                _animator.SetFloat(Vely, _move.y);
                PlayFootStep();
            }
            else if (!_grounded)
            {
                finalMove = _airVelocity;
                _animator.SetFloat(Velx, 0f);
                _animator.SetFloat(Vely, 0f);
            }
            else 
            {
                _animator.SetFloat(Velx, 0f);
                _animator.SetFloat(Vely, 0f);
            }

            finalMove.y = _playerVelocity.y;
            _characterController.Move(finalMove * Time.deltaTime);

            transform.Rotate(0, _look.x * RotationSpeed * Time.deltaTime, 0f);
            _animator.SetBool(Falling, isFalling);
            _animator.SetBool(Jumping, _jumping);
            _jumping = false;
        }


        private void OnAnimatorMove()
        {
            if (_dancing)
            {
                var rootMotion = _animator.deltaPosition;
                var finalMove = transform.TransformDirection(rootMotion) * playerSpeed;

                finalMove.y = _playerVelocity.y;
                _characterController.Move(finalMove * Time.deltaTime);
            }
        }

        private void OnMove(InputValue value)
        {
            if (_grounded) // we can't move through the air like we can on ground
            {
                _move = value.Get<Vector2>();
            }
            else
            {
                _move = Vector2.zero;
            }
        }

        private void OnLook(InputValue value)
        {
            if (!_dancing && _grounded)
            {
                _look = value.Get<Vector2>();
            }
        }

        public void OnJump(InputValue value)
        {
            _jumping = value.isPressed;
        }


        private void PlayFootStep()
        {
            if (!_audioSource.isPlaying && _audioSource.resource != footstep)
            {
                _audioSource.PlayOneShot(footstep, 0.5f);
            }
        }

        private void OnAttack(InputValue value)
        {
            if (!value.isPressed || _backgroundMusicController.onBeat ==
                BackgroundMusicController.BeatAccuracyMultiplier.Bad) return;


            _animator.SetTrigger(Dance);
            _animator.SetInteger(DanceLevel, _backgroundMusicController.onBeat switch
            {
                BackgroundMusicController.BeatAccuracyMultiplier.Bad => 0,
                BackgroundMusicController.BeatAccuracyMultiplier.Good => 1,
                BackgroundMusicController.BeatAccuracyMultiplier.Okay => 2,
                BackgroundMusicController.BeatAccuracyMultiplier.Perfect => 3,
                _ => throw new ArgumentOutOfRangeException()
            });
        }

        public void OnInteract(InputValue value)
        {
            if (value.isPressed && _currentInteractable != null) _currentInteractable.Interact();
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