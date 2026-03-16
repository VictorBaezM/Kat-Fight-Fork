using System.Numerics;
using Player;
using UnityEngine;

public class EnemyEncounter : MonoBehaviour
{
    private PlayerController _player;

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
            }
        }
    }
}