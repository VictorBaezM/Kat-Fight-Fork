using Player;
using UnityEngine;

public class EnemyEncounter : MonoBehaviour
{
    [SerializeField] private DrawCombatZone combatZone;

    private PlayerController _player;

    // things from enemy
    private UnityEngine.AI.NavMeshAgent _navAgent;
    private Enemy _enemy;
    private Animator _animator;
    private ProjectileHandler _projectileHandler;

    private Vector3 _combatCenter;

    private bool _isActiveFighter = false;
    private float _agentRadius;

    private void Awake()
    {
        _navAgent = GetComponent<UnityEngine.AI.NavMeshAgent>();
        _enemy = GetComponent<Enemy>();
        _animator = GetComponent<Animator>();
        _projectileHandler = GetComponent<ProjectileHandler>();
        _agentRadius = _navAgent != null ? _navAgent.radius : 0.5f;
    }

    private void LateUpdate()
    {
        if (_isActiveFighter) TrapActiveFighter();
    }

    private void OnEnable()
    {
        PlayerController.OnCombatStateChanged += HandleCombatStateChange;
    }

    private void OnDisable()
    {
        PlayerController.OnCombatStateChanged -= HandleCombatStateChange;
    }

    private void OnTriggerEnter(Collider other)
    {
        //if (other.CompareTag("Player"))
        //{
        //    _player = other.GetComponent<PlayerController>();
        //    if (_player != null && _player.currentState == PlayerController.PlayerState.Exploring)
        //        _player.EnterCombatState(gameObject);
        //}
    }

    public void triggerCombat(GameObject player)
    {
        _player = player.GetComponent<PlayerController>();
        if (_player != null && _player.currentState == PlayerController.PlayerState.Exploring)
            _player.EnterCombatState(gameObject);
    }

    private void TrapActiveFighter()
    {
        var currentXZ = new Vector3(transform.position.x, 0f, transform.position.z);
        var centerXZ = new Vector3(_combatCenter.x, 0f, _combatCenter.z);

        var maxDist = combatZone.radius - _agentRadius - 0.05f;

        if (Vector3.Distance(currentXZ, centerXZ) > maxDist)
        {
            var arenaEdge = centerXZ + (currentXZ - centerXZ).normalized * maxDist;
            var safePosition = new Vector3(arenaEdge.x, transform.position.y, arenaEdge.z);

            // in case enemy doesnt have ai pathing logic
            if (_navAgent != null)
                _navAgent.Warp(safePosition);
            else
                transform.position = safePosition;
        }

        // clamp the destination so the agent doesn't keep going out the zone
        if (_navAgent != null)
        {
            var destXZ = new Vector3(_navAgent.destination.x, 0f, _navAgent.destination.z);
            if (Vector3.Distance(destXZ, centerXZ) > maxDist)
            {
                var clampedDest = centerXZ + (destXZ - centerXZ).normalized * maxDist;
                _navAgent.SetDestination(new Vector3(clampedDest.x, _navAgent.destination.y, clampedDest.z));
            }
        }
    }

    private void HandleCombatStateChange(bool isCombatActive, GameObject activeEnemy)
    {
        if (isCombatActive)
        {
            if (_player == null) _player = FindAnyObjectByType<PlayerController>();

            _combatCenter = _player.CombatCenter;

            // Helps determine who we're fighting and who to freeze
            if (activeEnemy == gameObject)
            {
                _isActiveFighter = true;
            }
            else // enemy isnt the active fighter
            {
                _isActiveFighter = false;
                // need a bunch of if != null or null reference errors in console
                if (_animator != null) _animator.speed = 0f;
                if (_enemy != null)
                {
                    _enemy.pause();
                    _enemy.audio_player.Stop();
                }
                if (_navAgent != null) _navAgent.isStopped = true;

                if (_projectileHandler != null)
                {
                    _projectileHandler.enabled = false;
                    _projectileHandler.ClearActiveProjectiles();
                }

                var currentXZ = new Vector3(transform.position.x, 0f, transform.position.z);
                var centerXZ = new Vector3(_combatCenter.x, 0f, _combatCenter.z);

                var distFromZone = Vector3.Distance(currentXZ, centerXZ);

                if (distFromZone < combatZone.radius)
                {
                    var direction = (currentXZ - centerXZ).normalized;

                    var outsideEdge = centerXZ + direction * (combatZone.radius * 1.2f);
                    var safePosition = new Vector3(outsideEdge.x, transform.position.y, outsideEdge.z);

                    // in case enemy doesnt have ai pathing logic
                    if (_navAgent != null)
                        _navAgent.Warp(safePosition);
                    else
                        transform.position = safePosition;
                }
            }
        }
        else // we arent fighting anymore
        {
            _isActiveFighter = false;
            var enemyState = activeEnemy.GetComponent<EnemyStateMachine>();
            enemyState.setState(EnemyStateMachine.State.Patroling);
            if (_animator != null) _animator.speed = 1f;
            if (_enemy != null)
            {
                _enemy.unpause();
                _enemy.audio_player.Play();
            }
            if (_navAgent != null) _navAgent.isStopped = false;

            if (_projectileHandler != null)
            {
                // fighting over, re-enable projectile handler but don't it let actively shoot
                _projectileHandler.enabled = true;
                _projectileHandler.terminate();
            }
        }
    }
}