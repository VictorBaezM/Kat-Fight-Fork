using System;
using Player;
using UnityEngine;

public class DanceSpot : MonoBehaviour
{
    [SerializeField] private GameObject projectile;

    private bool _playerInside;
    private PlayerController _playerController;
    private Enemy _enemy;
    private float _destroyTime;

    private void Start()
    {
        _playerController = FindFirstObjectByType<PlayerController>();
        _destroyTime = Time.time + 15;
    }

    public void SetEnemy(Enemy enemy)
    {
        _enemy = enemy;
    }

    void Update()
    {
        if (Time.time > _destroyTime)
        {
            Destroy(gameObject);
            return;
        }

        if (_playerInside
            && _playerController.IsDancing)
        {
            var attackForce = _playerController.CurrentDanceLevel switch
            {
                BackgroundMusicController.BeatAccuracyMultiplier.Okay => 25,
                BackgroundMusicController.BeatAccuracyMultiplier.Good => 30,
                BackgroundMusicController.BeatAccuracyMultiplier.Perfect => 50,
                _ => 0
            };

            var bullet = Instantiate(projectile, transform.position, Quaternion.identity);
            var p = bullet.GetComponent<Projectile>();
            p.setParent(_enemy);
            p.Parry(gameObject.transform.position, attackForce);
            Destroy(gameObject);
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
        if (other.CompareTag("Player"))
        {
            _playerController = null;
            _playerInside = false;
        }
    }
}