using System.Numerics;
using Player;
using UnityEngine;

public class EnemyEncounter : MonoBehaviour
{
    private PlayerController _player;
    private UnityEngine.AI.NavMeshAgent _navAgent;
    private EnemyMovement _enemyMovement;
    private Animator _animator;

    private bool _isActiveFighter = false;

    private void Awake()
    {
        _navAgent = GetComponent<UnityEngine.AI.NavMeshAgent>();
        _enemyMovement = GetComponent<EnemyMovement>();
        _animator = GetComponent<Animator>();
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
        if (other.CompareTag("Player"))
        {
            _player = other.GetComponent<PlayerController>();
            if (_player != null && _player.currentState == PlayerController.PlayerState.Exploring)
            {
                _player.EnterCombatState(this.gameObject);
            }
        }
    }

    private void HandleCombatStateChange(bool isCombatActive, GameObject activeEnemy)
    {
        if (isCombatActive)
        {
            // Helps determine who we're fighting and who to freeze
            if (activeEnemy == this.gameObject)
            {
                _isActiveFighter = true;
            } 
            else
            {
                _isActiveFighter = false;
                // need a bunch of if != null or null reference errors in console
                if (_animator != null) _animator.speed = 0f; 
                if (_enemyMovement != null) _enemyMovement.enabled = false;
                if (_navAgent != null) _navAgent.isStopped = true;
            }
        }
        else
        {
            _isActiveFighter = false;
            if (_animator != null) _animator.speed = 1f;
            if (_enemyMovement != null) _enemyMovement.enabled = true;
            if (_navAgent != null) _navAgent.isStopped = false; 
        }
    }
}