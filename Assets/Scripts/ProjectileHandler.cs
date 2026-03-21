using System;
using UnityEngine;
using Quaternion = UnityEngine.Quaternion;

[RequireComponent(typeof(Enemy))]
[RequireComponent(typeof(EnemyStateMachine))]
public class ProjectileHandler : MonoBehaviour
{
    public GameObject projectile;

    public float baragge_timer;
    public bool start;
    public int tempo = 2;
    private float barrage_interval;
    private Rigidbody body;
    private Enemy enemy;

    private GameObject player_reference;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    private void Start()
    {
        enemy = GetComponent<Enemy>();
        body = GetComponent<Rigidbody>();
        barrage_interval = baragge_timer;
    }

    // Update is called once per frame
    private void Update()
    {
        //calculateWaypointTime();
        if (start)
        {
            baragge_timer -= Time.deltaTime;
            if (baragge_timer <= 0)
            {
                var projectile_reference = Instantiate(projectile, body.transform.position, Quaternion.identity);
                var script_reference = projectile_reference.GetComponent<Projectile>();
                script_reference.setParent(enemy);

                var projectile_body = projectile_reference.GetComponent<Rigidbody>();
                projectile_body.AddForce(
                    (Quaternion.Euler(0, 0, 0) * player_reference.transform.position - body.transform.position) / tempo,
                    ForceMode.Impulse);

                baragge_timer = barrage_interval;
            }
        }
    }

    public void initiate(GameObject player_reference)
    {
        this.player_reference = player_reference;
        start = true;
    }

    public void terminate()
    {
        start = false;
    }

    public Boolean isActive()
    {
        return start;
    }

    public void ClearActiveProjectiles()
    {
        var projctiles = GameObject.FindGameObjectsWithTag("Projectile");
        if (projctiles != null)
            foreach (var proj in projctiles)
                Destroy(proj.gameObject);
    }
}