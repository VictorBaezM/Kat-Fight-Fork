using System;
using System.Collections;
using Unity.Cinemachine;
using UnityEngine;
using UnityEngine.InputSystem;

namespace Player
{
    [RequireComponent(typeof(PlayerInput))]
    [RequireComponent(typeof(Animator))]
    [RequireComponent(typeof(CharacterController))]
    [RequireComponent(typeof(AudioSource))]
    [RequireComponent(typeof(CapsuleCollider))]
    public class PlayerController : MonoBehaviour
    {
        private const float RotationSpeed = 100f;

        private static readonly int DanceLevel = Animator.StringToHash("danceLevel");
        private static readonly int DanceTrigger = Animator.StringToHash("dance");
        private static readonly int Jumping = Animator.StringToHash("jumping");
        private static readonly int Falling = Animator.StringToHash("falling");
        private static readonly int Vely = Animator.StringToHash("vely");
        private static readonly int Velx = Animator.StringToHash("velx");
        private static readonly int Death = Animator.StringToHash("death");
        private static readonly int Hit = Animator.StringToHash("hit");
        private static readonly int ExitDance = Animator.StringToHash("exitDance");

        [SerializeField] private float playerSpeed = 5.0f;
        [SerializeField] private float gravityValue = -9.81f;
        [SerializeField] private float jumpHeight = 1.5f;
        [SerializeField] private GameObject musicController;
        [SerializeField] private AudioClip footstep;
        [SerializeField] private AudioClip deathSound;
        [SerializeField] private GameObject danceCamera;
        [SerializeField] private GameObject playerCamera;


        [SerializeField] private bool kill;
        private Vector3 _airVelocity;

        [Header("Components")] private Animator _animator;
        private AudioSource _audioSource;
        private BackgroundMusicController _backgroundMusicController;
        private CapsuleCollider _capsuleCollider;
        private CharacterController _characterController;

        // Whatever the player is standing next to
        private InterfaceInteractable _currentInteractable;
        private CinemachineCamera _danceCamera;
        private bool _dancing;

        private bool _dead
        {
            get => Health <= 0;
        }

        private bool _grounded;
        private bool _jumping;
        private Vector2 _look;
        private Vector2 _move;
        private CinemachineCamera _playerCamera;
        private Vector3 _playerVelocity = Vector3.zero;
        private Vector2 _smoothedMotion;
        // COMBAT ZONE
        [SerializeField] private DrawCombatZone _combatZone;
        private Vector3 _combatCenter;

        private int _health = 100;
        public int Health
        {
            get => _health;
            private set => _health = Math.Clamp(value, 0, 100);
        }

        // STATES: Exploring, Fighting, Talking
        public PlayerState currentState = PlayerState.Exploring;
        private float _smoothedTurnBlend;

        public enum PlayerState
        {
            Exploring,
            Fighting,
            Interacting
        }

        private void Awake()
        {
            _animator = GetComponent<Animator>();
            _characterController = GetComponent<CharacterController>();
            _backgroundMusicController = musicController.GetComponent<BackgroundMusicController>();
            _animator.ApplyBuiltinRootMotion();
            _audioSource = GetComponent<AudioSource>();
            _capsuleCollider = GetComponent<CapsuleCollider>();
            _capsuleCollider.enabled = false;
            _danceCamera = danceCamera.GetComponent<CinemachineCamera>();
            _playerCamera = playerCamera.GetComponent<CinemachineCamera>();
        }

        private void Update()
        {
            if (kill)
            {
                kill = false;
                Kill();
            }

            // Stop all player motion when talking to something
            if (currentState == PlayerState.Interacting)
            {
                _move = Vector2.zero;
                _jumping = false;
            }

            var state = _animator.GetCurrentAnimatorStateInfo(0);
            if (state.IsTag("Dance"))
                _dancing = true;
            else if (!_animator.IsInTransition(0)) _dancing = false;


            if (_dancing)
            {
                _danceCamera.Priority = 10;
                _playerCamera.Priority = 5;
            }
            else
            {
                _playerCamera.Priority = 10;
                _danceCamera.Priority = 5;
            }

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
            else if (_grounded && _move.magnitude > 0.1f)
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
                // float rawTurn = Mathf.Clamp(_look.x / 5f, -1f, 1f); // 5f = sensitivity tuning
                _smoothedTurnBlend = Mathf.Lerp(_smoothedTurnBlend, _look.x, Time.deltaTime * 10f);

                if (_smoothedTurnBlend > 0.5f)
                {
                    PlayFootStep();
                }

                _animator.SetFloat(Velx, _smoothedTurnBlend);
                _animator.SetFloat(Vely, 0f);
            }

            finalMove.y = _playerVelocity.y;
            if (_characterController.enabled)
            {
                _characterController.Move(finalMove * Time.deltaTime);

                // CLAMPING THE PLAYER IN FIGHTING ZONE
                if (currentState == PlayerState.Fighting)
                {
                    Vector3 currentXZ = new Vector3(transform.position.x, 0f, transform.position.z);
                    Vector3 centerXZ = new Vector3(_combatCenter.x, 0f, _combatCenter.z);

                    float maxDist = _combatZone.radius - _characterController.radius - 0.05f;

                    if (Vector3.Distance(currentXZ, centerXZ) > maxDist)
                    {
                        // find arena edge point
                        Vector3 arenaEdge = centerXZ + (currentXZ - centerXZ).normalized * maxDist;

                        // just moving the character back causes it to get stuck in circle sometimes.
                        // so we teleport
                        Vector3 safePosition = new Vector3(arenaEdge.x, transform.position.y, arenaEdge.z);

                        // _characterController.enabled = false;
                        transform.position = safePosition;
                        // _characterController.enabled = true;
                    }
                }
            }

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
                if (_characterController.enabled)
                {
                    _characterController.Move(finalMove * Time.deltaTime);
                }
            }
        }

        public void Kill()
        {
            Health = 0;
            PlayDeathSound();
            _characterController.enabled = false;
            _capsuleCollider.enabled = true;
            _animator.SetTrigger(Death);

            ExitCombatState();

            // Notify GameManager to show Game Over screen
            if (GameManager.Instance != null)
                GameManager.Instance.TriggerGameOver();
        }


        private void Dance(int level)
        {
            _animator.SetTrigger(DanceTrigger);
            _animator.SetInteger(DanceLevel, level);
            _dancing = true;
        }

        private void OnMove(InputValue value)
        {
            if (_grounded && !_dead &&
                currentState != PlayerState.Interacting) // we can't move through the air like we can on ground
            {
                if (_dancing)
                {
                    _animator.SetTrigger(ExitDance);
                    _dancing = false;
                }

                _move = value.Get<Vector2>();
            }
            else
                _move = Vector2.zero;
        }

        private void OnLook(InputValue value)
        {
            if (!_dancing && _grounded && !_dead && currentState != PlayerState.Interacting)
            {
                _look = value.Get<Vector2>();
                // _animator.SetFloat("velx", _look.y);
            }
        }

        public void OnJump(InputValue value)
        {
            if (_dead || !_grounded && currentState != PlayerState.Interacting) return;

            _jumping = value.isPressed;
        }

        private void PlayFootStep()
        {
            if (!_audioSource.isPlaying && _audioSource.resource != footstep) _audioSource.PlayOneShot(footstep, 0.5f);
        }

        private void PlayDeathSound()
        {
            if (!_audioSource.isPlaying && _audioSource.resource != footstep)
                _audioSource.PlayOneShot(deathSound, 0.5f);
        }

        public void EnterCombatState()
        {
            if (currentState != PlayerState.Fighting)
            {
                currentState = PlayerState.Fighting;
                _combatCenter = transform.position; // current player pos
                _combatZone.drawZone(_combatCenter);
            }
        }

        public void ExitCombatState()
        {
            currentState = PlayerState.Exploring;
            _combatZone.hideZone();
        }

        private void OnAttack(InputValue value)
        {
            _backgroundMusicController.RegisterHit();

            if (!value.isPressed ||
                _backgroundMusicController.onBeat ==
                BackgroundMusicController.BeatAccuracyMultiplier.Bad ||
                currentState == PlayerState.Interacting)
                return;

            var level = _backgroundMusicController.onBeat switch
            {
                BackgroundMusicController.BeatAccuracyMultiplier.Bad => 0,
                BackgroundMusicController.BeatAccuracyMultiplier.Good => 1,
                BackgroundMusicController.BeatAccuracyMultiplier.Okay => 2,
                BackgroundMusicController.BeatAccuracyMultiplier.Perfect => 3,
                _ => throw new ArgumentOutOfRangeException()
            };

            Dance(level);
        }

        public void OnInteract(InputValue value)
        {
            if (value.isPressed && _currentInteractable != null && !_dead && currentState != PlayerState.Fighting)
            {
                if (_currentInteractable is Pickup)
                {
                    if (Health != 100)
                    {
                        Health += 5;
                    }
                }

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

        void TakeOnDamange(int damage = 10)
        {
            if (_dead) return;

            Health -= damage;

            _animator.SetTrigger(Hit);

            if (Health <= 0)
            {
                Kill();
            }
        }

        public void OnTriggerEnter(Collider hit)
        {
            if (hit.gameObject.CompareTag("Projectile"))
            {
                //Debug.Log("I am hit");
                var projectile = hit.gameObject.GetComponent<Projectile>();
                if (projectile == null)
                {
                    projectile = hit.gameObject.GetComponentInParent<Projectile>();
                }
                if (_dancing && projectile != null)
                {
                    projectile.Parry();
                }
                else
                {
                    TakeOnDamange();
                    Destroy(projectile.gameObject);
                }
            }
        }
    }
}