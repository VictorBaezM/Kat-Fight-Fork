using Player;
using UnityEngine;

public class EnemyEncounter : MonoBehaviour
{
    private PlayerController _player;

    private void Start()
    {

    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            _player = other.GetComponent<PlayerController>();
            if (_player != null && _player.currentState != PlayerController.PlayerState.Interacting)
            {
                _player.EnterCombatState();
            }
        }
    }
}