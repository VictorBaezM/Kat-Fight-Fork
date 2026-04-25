using System;
using System.Collections;
using System.Collections.Generic;
using Dances;
using Unity.Cinemachine;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;
using UnityEngine.Serialization;

namespace Player
{
    [RequireComponent(typeof(PlayerInput))]
    [RequireComponent(typeof(Animator))]
    [RequireComponent(typeof(CharacterController))]
    [RequireComponent(typeof(AudioSource))]
    [RequireComponent(typeof(ParticleSystem))]
    public class PlayerController : MonoBehaviour
    {
        private const float RotationSpeed = 100f;

        private static readonly int DanceLevelAnimation = Animator.StringToHash("danceLevel");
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
        [SerializeField] private GameObject playerCamera;
        [SerializeField] private GameObject fightCamera;
        [SerializeField] private bool danceForever;
        [SerializeField] private float attackDebounceTime = 1f;
        [SerializeField] private DanceLibrary danceLibrary;
        [SerializeField] private bool ignoreMovement;
        [SerializeField] private RuntimeAnimatorController animatorController;

        
        [Header("Components")] 
        private Animator _animator;
        private AudioSource _audioSource;
        private BackgroundMusicController _backgroundMusicController;
        private CharacterController _characterController;
        private ParticleSystem _dustParticles;

        private AnimatorOverrideController _animatorOverrideController;

        // Whatever the player is standing next to
        private InterfaceInteractable _currentInteractable;
        private CinemachineFollow _cinemachineFollow;

        private bool Dead => Health <= 0;
        private GameObject _activeEnemy = null;
        private bool _grounded;
        private bool _jumping;
        private Vector2 _look;
        private Vector2 _move;
        private CinemachineCamera _playerCamera;
        private CinemachineCamera _fightCamera;
        private Vector3 _playerVelocity = Vector3.zero;
        private Vector2 _smoothedMotion;
        private Vector3 _airVelocity;
        private float _attackTimeout;
        
        // Level and experience;
        private int _experience;
        private int _level;


        private BackgroundMusicController.BeatAccuracyMultiplier _danceLevel;

        public BackgroundMusicController.BeatAccuracyMultiplier CurrentDanceLevel => _danceLevel;

        private bool Dancing
        {
            get
            {
                var state = _animator.GetCurrentAnimatorStateInfo(0);
                return state.IsTag("Dance");
            }
        }

        public bool IsDancing => Dancing;

        // COMBAT ZONE
        [FormerlySerializedAs("_combatZone")] [SerializeField]
        private DrawCombatZone combatZone;

        public Vector3 CombatCenter { get; private set; }

        // used for enemy encounter
        public static event Action<bool, GameObject> OnCombatStateChanged;

        private int _health = 50;

        public int Health
        {
            get => _health;
            private set
            {
                _health = Math.Clamp(value, 0, 100);
                OnHealthChanged?.Invoke(_health);
            }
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

        public event Action<int> OnHealthChanged;

        // FOR QUEST LOG
        public static event Action OnQuestLogToggled;

        private void Awake()
        {
            _animatorOverrideController = new AnimatorOverrideController(animatorController);
            _animator = GetComponent<Animator>();
            _animator.runtimeAnimatorController = _animatorOverrideController;
            _characterController = GetComponent<CharacterController>();
            _backgroundMusicController = musicController.GetComponent<BackgroundMusicController>();
            _audioSource = GetComponent<AudioSource>();
            _playerCamera = playerCamera.GetComponent<CinemachineCamera>();
            _fightCamera = fightCamera.GetComponent<CinemachineCamera>();
            _dustParticles = GetComponent<ParticleSystem>();
            danceLibrary.Changed += RebindDanceSlots;

            if (GameManager.Instance != null && GameManager.Instance.HasStateToRestore)
            {
                // For a menu round-trip the saved state belongs to the scene the player came from.
                // Skip in any other scene (e.g. the dance equip menu's preview player) so the
                // saved state survives until the player actually returns home.
                if (GameManager.Instance.IsMenuTransition
                    && SceneManager.GetActiveScene().buildIndex != GameManager.Instance.MenuReturnSceneIndex)
                {
                    return;
                }

                Health = GameManager.Instance.SavedPlayerHealth;

                if (GameManager.Instance.IsMenuTransition && GameManager.Instance.SavedMenuPosition != Vector3.zero)
                {
                    _characterController.enabled = false;
                    transform.position = GameManager.Instance.SavedMenuPosition;
                    var facing = GameManager.Instance.SavedMenuFacing;
                    if (facing != Vector3.zero)
                        transform.rotation = Quaternion.LookRotation(facing);
                    _characterController.enabled = true;
                }
                else if (!GameManager.Instance.IsInsideBuilding && GameManager.Instance.SavedDoorPosition != Vector3.zero)
                {
                    _characterController.enabled = false;
                    transform.position = GameManager.Instance.SavedDoorPosition;
                    var facing = GameManager.Instance.SavedExitFacingDirection;
                    if (facing != Vector3.zero)
                        transform.rotation = Quaternion.LookRotation(-facing);
                    _characterController.enabled = true;
                }
                StartCoroutine(ClearTransitionStateNextFrame());
            }
        }

        public void RebindDanceSlots()
        {
            var overrides = new List<KeyValuePair<AnimationClip, AnimationClip>>();
            _animatorOverrideController.GetOverrides(overrides);
            
            for (var i = 0; i < overrides.Count; i++)
            {
                var key = overrides[i].Key;
                var newClip = key.name switch
                {
                    "DanceOk"      => danceLibrary.GetEquipped(Dance.DanceLevel.Ok)?.clip,
                    "DanceGood"    => danceLibrary.GetEquipped(Dance.DanceLevel.Good)?.clip,
                    "DancePerfect" => danceLibrary.GetEquipped(Dance.DanceLevel.Perfect)?.clip,
                    _ => overrides[i].Value
                };
                if (newClip != null)
                    overrides[i] = new KeyValuePair<AnimationClip, AnimationClip>(key, newClip);
            }

            _animatorOverrideController.ApplyOverrides(overrides);
        }
        
        private void OnEnable()
        {
            if (GameManager.Instance != null)
            {
                GameManager.Instance.playerEvents.onPlayerExperienceChange += OnExperienceChanged;
                GameManager.Instance.playerEvents.onPlayerLevelChange += OnPlayerLevelChanged;
            }
            
            RebindDanceSlots();
        }

        private void OnDisable()
        {
            if (GameManager.Instance != null)
            {
                GameManager.Instance.playerEvents.onPlayerExperienceChange -= OnExperienceChanged;
                GameManager.Instance.playerEvents.onPlayerLevelChange -= OnPlayerLevelChanged;
            }

            danceLibrary.Changed -= RebindDanceSlots;
        }


        private IEnumerator ClearTransitionStateNextFrame()
        {
            yield return null;
            if (GameManager.Instance != null)
                GameManager.Instance.ClearTransitionState();
        }

        private void Update()
        {
            if (Keyboard.current.kKey.wasPressedThisFrame
                && currentState == PlayerState.Fighting && _activeEnemy != null)
            {
                var enemy = _activeEnemy.GetComponent<Enemy>();
                if (enemy != null) enemy.life = 0;
            }

            // Stop all player motion when talking to something
            if (currentState == PlayerState.Interacting)
            {
                _move = Vector2.zero;
                _look = Vector2.zero;
                _jumping = false;
            }

            if (!Dancing && danceForever)
            {
                _animator.SetTrigger(DanceTrigger);
                _animator.SetInteger(DanceLevelAnimation, 1);
            }

            if (Dancing) _look = Vector2.zero;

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
            if (Dancing)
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
                KickUpDust();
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

                if (_smoothedTurnBlend > 0.5f) PlayFootStep();

                _animator.SetFloat(Velx, _smoothedTurnBlend);
                _animator.SetFloat(Vely, 0f);
            }

            finalMove.y = _playerVelocity.y;
            if (_characterController.enabled) _characterController.Move(finalMove * Time.deltaTime);

            transform.Rotate(0, _look.x * RotationSpeed * Time.deltaTime, 0f);
            _animator.SetBool(Falling, isFalling);
            _animator.SetBool(Jumping, _jumping);
            _jumping = false;
        } 


        private void OnAnimatorMove()
        {
            var rootMotion = _animator.deltaPosition;
            var finalMove = transform.TransformDirection(rootMotion) * playerSpeed;

            finalMove.y = _playerVelocity.y;
            if (_characterController.enabled) _characterController.Move(finalMove * Time.deltaTime);
        }

        public void Kill()
        {
            Health = 0;
            PlayDeathSound();
            _animator.SetTrigger(Death);
            ExitCombatState();

            // Notify GameManager to show Game Over screen
            if (GameManager.Instance != null)
                GameManager.Instance.TriggerGameOver();
        }


        public void StartDance(Dance.DanceLevel level)
        {
            string state = level switch
            {
                Dance.DanceLevel.Good    => "DanceGood",
                Dance.DanceLevel.Ok      => "DanceOk",
                Dance.DanceLevel.Perfect => "DancePerfect",
                _ => null
            };
            if (state != null) _animator.Play(state, 0, 0f);
        }

        private void OnMove(InputValue value)
        {
            if (ignoreMovement) return;
            if (_grounded && !Dead &&
                currentState != PlayerState.Interacting) // we can't move through the air like we can on ground
            {
                if (Dancing)
                {
                    _animator.SetTrigger(ExitDance);
                    _attackTimeout = 0.5f;
                }

               
                _move = value.Get<Vector2>();
            }
            else
            {
                _move = Vector2.zero;
            }
        }

        private void OnLook(InputValue value)
        {
            if (ignoreMovement) return;
            if (!Dancing && _grounded && !Dead && currentState != PlayerState.Interacting)
                _look = value.Get<Vector2>();
        }

        public void OnJump(InputValue value)
        {
            if (Dead || (!_grounded && currentState != PlayerState.Interacting)) return;

            _jumping = value.isPressed;
        }

        private void PlayFootStep()
        {
            if (!_audioSource.isPlaying && _audioSource.resource != footstep) _audioSource.PlayOneShot(footstep, 0.5f);
        }

        private void KickUpDust()
        {
            if (!_dustParticles.isPlaying)
            {
                _dustParticles.Play();
            }
        }

        private void PlayDeathSound()
        {
            if (!_audioSource.isPlaying && _audioSource.resource != footstep)
                _audioSource.PlayOneShot(deathSound, 0.5f);
        }

        public void EnterCombatState(GameObject enemy)
        {
            if (currentState != PlayerState.Fighting)
            {
                _fightCamera.Priority = 10;
                _playerCamera.Priority = 5;
                currentState = PlayerState.Fighting;
                CombatCenter = transform.position; // current player pos
                combatZone.DrawZone(CombatCenter);
                _activeEnemy = enemy;
                OnCombatStateChanged?.Invoke(true, enemy);
            }
        }

        public void ExitCombatState()
        {
            _fightCamera.Priority = 5;
            _playerCamera.Priority = 10;
            currentState = PlayerState.Exploring;
            combatZone.hideZone();

            OnCombatStateChanged?.Invoke(false, _activeEnemy);
            _activeEnemy = null;
        }

        private void OnAttack(InputValue value)
        {
            // Debounce
            if (ignoreMovement) return;
            if (Time.time < _attackTimeout) return;

            if (Dead) return;

            if (!value.isPressed ||
                _backgroundMusicController.onBeat ==
                BackgroundMusicController.BeatAccuracyMultiplier.Bad ||
                currentState == PlayerState.Interacting)
                return;

            var onBeat = _backgroundMusicController.onBeat;
            var level = onBeat switch
            {
                BackgroundMusicController.BeatAccuracyMultiplier.Good => Dance.DanceLevel.Good,
                BackgroundMusicController.BeatAccuracyMultiplier.Okay => Dance.DanceLevel.Ok,
                BackgroundMusicController.BeatAccuracyMultiplier.Perfect => Dance.DanceLevel.Perfect,
                _ => throw new ArgumentOutOfRangeException()
            };
            _backgroundMusicController.RegisterHit();
            _danceLevel = onBeat;
            StartDance(level);

            // Debounce
            _attackTimeout = Time.time + attackDebounceTime;
        }

        public void OnInteract(InputValue value)
        {
            if (value.isPressed && _currentInteractable != null && !Dead && currentState != PlayerState.Fighting)
                _currentInteractable.Interact();
        }

        public void OnToggleQuestLog(InputValue value)
        {
            if (value.isPressed && !Dead && currentState != PlayerState.Fighting) OnQuestLogToggled?.Invoke();
        }

        public void Heal(int amount)
        {
            if (Dead || amount <= 0) return;
            Health += amount;
            Debug.Log("Player health " + Health);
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

        private void TakeOnDamage(int damage = 10)
        {
            if (Dead) return;
            _move = Vector2.zero;

            Health -= damage;

            _animator.SetTrigger(Hit);

            if (Health <= 0) Kill();
        }

        private void OnExperienceChanged(int experience) => _experience = experience;
        private void OnPlayerLevelChanged(int level) => _level = level;


        public void OnTriggerEnter(Collider hit)
        {
            if (hit.gameObject.CompareTag("Projectile"))
            {
                //Debug.Log("I am hit");
                var projectile = hit.gameObject.GetComponent<Projectile>();
                if (projectile == null) projectile = hit.gameObject.GetComponentInParent<Projectile>();
                if (Dancing && projectile != null)
                {
                    Debug.Log(hit.gameObject.transform.position);
                    projectile.Parry(hit.gameObject.transform.position);
                }
                else
                {
                    TakeOnDamage(projectile.Damage);
                    Destroy(projectile.gameObject);
                }
            }
        }
    }
}