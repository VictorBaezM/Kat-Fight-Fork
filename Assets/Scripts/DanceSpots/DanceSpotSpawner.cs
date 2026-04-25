using System.Collections.Generic;
using System.Linq;
using Unity.VisualScripting;
using UnityEngine;

[RequireComponent(typeof(DrawCombatZone))]
[RequireComponent(typeof(LineRenderer))]
public class DanceSpotSpawner : MonoBehaviour
{
    private const float MinSpawnTime = 5f;
    private const float MaxSpawnTime = 10f;
    
    [SerializeField] private GameObject danceSpotPrefab;
    
    private float _nextSpawnTime;
    private List<Enemy> _enemies;
    private DrawCombatZone _drawCombatZone;
    private List<DanceSpot> _danceSpots = new();
    private LineRenderer _lineRenderer;
    
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        _nextSpawnTime = Time.time + 10;
        _drawCombatZone = GetComponent<DrawCombatZone>();
        _lineRenderer = GetComponent<LineRenderer>();
        _enemies = Resources.FindObjectsOfTypeAll<Enemy>().ToList();
    }

    void Update()
    {
        _danceSpots = _danceSpots.Where((spot) => spot).ToList();
        _enemies = _enemies.Where((enemy) => enemy).ToList();

        if (!_lineRenderer.enabled)
        {
            foreach (var spot in _danceSpots)
                if (spot) Destroy(spot.gameObject);
            _danceSpots.Clear();
            return;
        }

        Enemy enemyTarget = _enemies.FirstOrDefault(enemy => enemy.GetComponent<EnemyStateMachine>().IsAttacking);

        if (enemyTarget && Time.time >= _nextSpawnTime && _danceSpots.Count < 5)
        {
            var center = _drawCombatZone.center;
            var x = center.x + 
                    Random.Range(-_drawCombatZone.radius + 2, _drawCombatZone.radius - 2);
            var z = center.z + 
                    Random.Range(-_drawCombatZone.radius + 2, _drawCombatZone.radius - 2);
            var randomLocation = new Vector3(x, center.y, z);
            
            var spotGameObject = Instantiate(danceSpotPrefab, randomLocation, Quaternion.identity);
            
            var danceSpot = spotGameObject.GetComponentInChildren<DanceSpot>();
            danceSpot.SetEnemy(enemyTarget);
            
            _danceSpots.Add(danceSpot);
            _nextSpawnTime = Time.time + Random.Range(MinSpawnTime, MaxSpawnTime);
        }
    }
}
