using System.Collections.Generic;
using System.Linq;
using Unity.VisualScripting;
using UnityEngine;


[RequireComponent(typeof(Enemy))]
[RequireComponent(typeof(EnemyStateMachine))]
public class DanceSpotSpawner : MonoBehaviour
{
    private const float MinSpawnTime = 5f;
    private const float MaxSpawnTime = 10f;
    
    [SerializeField] private GameObject danceSpotPrefab;
    [SerializeField] private GameObject combatZone;
    
    private float _nextSpawnTime;
    private Enemy _enemy;
    private EnemyStateMachine _enemyStateMachine;
    private DrawCombatZone _drawCombatZone;

    private List<DanceSpot> _danceSpots = new(); 
    
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        _nextSpawnTime = Time.time + 10;
        _enemy = GetComponent<Enemy>();
        _drawCombatZone = combatZone.GetComponent<DrawCombatZone>();
        _enemyStateMachine = GetComponent<EnemyStateMachine>();
    }

    // Update is called once per frame
    void Update()
    {
        _danceSpots = _danceSpots.Where((spot) => spot).ToList();
        
        if (Time.time >= _nextSpawnTime && _danceSpots.Count < 5 && _enemyStateMachine.IsAttacking && combatZone.GetComponent<LineRenderer>().enabled)
        {
            var center = _drawCombatZone.center;
            var x = center.x + 
                    Random.Range(-_drawCombatZone.radius + 1, _drawCombatZone.radius - 1);
            var z = center.z + 
                    Random.Range(-_drawCombatZone.radius + 1, _drawCombatZone.radius - 1);
            var randomLocation = new Vector3(x, center.y, z);
            
            var spotGameObject = Instantiate(danceSpotPrefab, randomLocation, Quaternion.identity);
            
            var danceSpot = spotGameObject.GetComponentInChildren<DanceSpot>();
            danceSpot.SetEnemy(_enemy);
            
            _danceSpots.Add(danceSpot);
            _nextSpawnTime = Time.time + Random.Range(MinSpawnTime, MaxSpawnTime);
        }
    }
}
