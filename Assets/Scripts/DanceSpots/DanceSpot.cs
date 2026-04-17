using System;
using Player;
using UnityEngine;

public class DanceSpot : MonoBehaviour
{
    [SerializeField] private Enemy enemy;

    private bool _playerInside;
    private PlayerController _playerController;
    
    void Update()
    {
        if (_playerInside && _playerController is not null)
        {
            if (_playerController.IsDancing && _playerController.CurrentDanceLevel != BackgroundMusicController.BeatAccuracyMultiplier.Bad)
            {
                if (enemy is not null)
                {
                    var attackForce = _playerController.CurrentDanceLevel switch
                    {
                        BackgroundMusicController.BeatAccuracyMultiplier.Okay => 5,
                        BackgroundMusicController.BeatAccuracyMultiplier.Good => 10,
                        BackgroundMusicController.BeatAccuracyMultiplier.Perfect => 20,
                        _ => 0
                    };
                    // TODO: attack enemy 
                }
            }
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            _playerController = other.GetComponent<Player.PlayerController>();
            _playerInside = true;
        }
    }

    private void OnTriggerExit(Collider other)
    {
        _playerController = null;
        _playerInside = false;
    }
}
