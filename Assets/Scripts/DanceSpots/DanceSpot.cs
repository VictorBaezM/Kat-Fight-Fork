using System;
using Player;
using UnityEngine;

public class DanceSpot : MonoBehaviour
{
    [SerializeField] private GameObject projectile;
    
    private bool _playerInside;
    private PlayerController _playerController;
    private Enemy _enemy;

    private void Start()
    {
        _playerController = FindFirstObjectByType<PlayerController>();
    }

    public void SetEnemy(Enemy enemy)
    {
        _enemy = enemy;
    }

    void Update()
    {
        if (_playerInside && _playerController is not null)
        {
            if (_playerController.IsDancing && _playerController.CurrentDanceLevel != BackgroundMusicController.BeatAccuracyMultiplier.Bad)
            {
                if (_enemy is not null)
                {
                    var attackForce = _playerController.CurrentDanceLevel switch
                    {
                        BackgroundMusicController.BeatAccuracyMultiplier.Okay => 5,
                        BackgroundMusicController.BeatAccuracyMultiplier.Good => 10,
                        BackgroundMusicController.BeatAccuracyMultiplier.Perfect => 20,
                        _ => 0
                    };

                    var bullet = Instantiate(projectile, transform.position, Quaternion.identity);
                    var p = bullet.GetComponent<Projectile>();
                    p.setParent(_enemy);
                    p.Parry(_playerController.gameObject.transform.position);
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
