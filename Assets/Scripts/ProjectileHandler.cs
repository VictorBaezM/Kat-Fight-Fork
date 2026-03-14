using System.Numerics;
using UnityEngine;
using Quaternion = UnityEngine.Quaternion;
[RequireComponent(typeof(EnemyMovement))]
public class ProjectileHandler : MonoBehaviour
{
    public GameObject projectile;

    public float baragge_timer = 0;
    public bool start = false;
    public int tempo = 2;

    private GameObject player_reference;
    private EnemyMovement enemy_movement;
    private Rigidbody body;
    private float barrage_interval;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        enemy_movement = GetComponent<EnemyMovement>();
        body = GetComponent<Rigidbody>();
        barrage_interval = baragge_timer;
    }
    public void initiate(GameObject player_reference)
    {
        this.player_reference = player_reference;
        start = true;
    }

    public EnemyMovement getEnemyMovement()
    {
        return enemy_movement;
    }
    public void terminate()
    {
        start = false;
    }

    // Update is called once per frame
    void Update()
    {
        //calculateWaypointTime();
        if (start)
        {
            
            baragge_timer -= Time.deltaTime;
            if (baragge_timer <= 0)
            {

                var projectile_reference = Instantiate(projectile, body.transform.position, Quaternion.identity);
                var script_reference = projectile_reference.GetComponent<Projectile>();
                script_reference.setParent(enemy_movement);

                Debug.Log("Player vector: " + (body.transform.position - player_reference.transform.position));


                var projectile_body = projectile_reference.GetComponent<Rigidbody>();
                projectile_body.AddForce((Quaternion.Euler(0, 0, 0) * player_reference.transform.position - body.transform.position) / tempo, ForceMode.Impulse);

                baragge_timer = barrage_interval;
            }
            
        }
    }
}
