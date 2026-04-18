using System;
using UnityEngine;
using Quaternion = UnityEngine.Quaternion;
using Random = UnityEngine.Random;

[RequireComponent(typeof(Enemy))]
[RequireComponent(typeof(EnemyStateMachine))]
public class ProjectileHandler : MonoBehaviour
{
    public GameObject projectile;

    public float projectile_speed = 5;
    public float baragge_timer;
    public float baragge_multiplier;
    public bool start;
    public int tempo = 2;
    private float barrage_interval;
    private Rigidbody body;
    private Enemy enemy;
    private Animator enemy_animation;

    private GameObject player_reference;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    private void Start()
    {
        enemy = GetComponent<Enemy>();
        body = GetComponent<Rigidbody>();
        enemy_animation = GetComponent<Animator>();
        barrage_interval = baragge_timer;
    }

    // Update is called once per frame
    private void Update()
    {
        if (start)
        {
            transform.LookAt(player_reference.transform);
            baragge_timer -= Time.deltaTime;
            if (baragge_timer <= 0)
            {
                enemy_animation.SetTrigger("ThrowProjectile");
                enemy.audio_player.PlayOneShot(enemy.attack_clip);
                var original_position = gameObject.transform.position;
                var scale = gameObject.GetComponentInParent<Transform>();

                var adjust_spawn = new Vector3(original_position.x, original_position.y+ gameObject.transform.parent.lossyScale.y, original_position.z);

                for (int i = 1; i < baragge_multiplier; i++)
                {
                    var variation = Random.Range(15f, 25f);
                    var angle_1 = Quaternion.Euler(0, i * variation, 0);
                    var angle_2 = Quaternion.Euler(0, i * -variation, 0);
                    spawnProjectile(adjust_spawn, angle_1);
                    spawnProjectile(adjust_spawn, angle_2);
                }
                spawnProjectile(adjust_spawn, Quaternion.Euler(0, 0, 0));



                baragge_timer = Random.Range(barrage_interval, barrage_interval +0.6f);
            }
        }
    }

    public void spawnProjectile(Vector3 spawn_location,Quaternion Send_Angle)
    {
        var projectile_reference = Instantiate(projectile, spawn_location, Quaternion.identity);
        var script_reference = projectile_reference.GetComponent<Projectile>();
        script_reference.setParent(enemy);

        var projectile_body = projectile_reference.GetComponent<Rigidbody>();

        var player_vector = player_reference.transform.position;
        var enemy_vector = body.transform.position;
        var adjusted_player = new Vector3(player_vector.x, player_vector.y, player_vector.z);
        var adjusted_enemy = new Vector3(enemy_vector.x, enemy_vector.y, enemy_vector.z);

        var normalized_vector = Vector3.Normalize(adjusted_player - adjusted_enemy)* projectile_speed;
        projectile_body.AddForce(Send_Angle * normalized_vector,ForceMode.Impulse);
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