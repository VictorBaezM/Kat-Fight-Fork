using System;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.UI;
using Player;

public class EnemyMovement : MonoBehaviour
{
    public enum State
    {
        Patroling,
        Attacking
    }

    public GameObject waypoints;
    public AudioClip encounter_clip;
    public Boolean debug;
    public Slider slider;
    public float life =100;
    private AudioSource audio_player;
    private int y_adjust = 5;

    public float speed = 10f;
    public int attack_pattern = 2; //attack pattern must be greater than 1 and less than the amount of waypoints.

    public float
        transition_delay =
            2f; //When in the attack state this variable takes care of adding a delay between waypoint transitions.

    public State current_state;
    public int current_waypoint;
    public int next_waypoint;
    public float aggro_range = 8f;
    private float arrival_time; //time that it takes the enemy to reach a waypoint
    private float delay_remaining;
    private float life_bleed_interval = 1;
    private float life_bleed_remaining;
    private float bleed_amount = 1;
    private NavMeshAgent nav_mesh_agent;
    private ProjectileHandler projectile_handler;
    private Rigidbody rigid_body;
    private GameObject player;

    private void Start()
    {
        nav_mesh_agent = GetComponent<NavMeshAgent>();
        rigid_body = GetComponent<Rigidbody>();
        projectile_handler = GetComponent<ProjectileHandler>();
        audio_player = GetComponent<AudioSource>();
        current_state = State.Patroling;
        if (slider != null)
            slider.value = life;
        life_bleed_remaining = life_bleed_interval;
        current_waypoint = 0;
        arrival_time = 0;
        nextWaypoint();

        if (GameManager.Instance != null)
            GameManager.Instance.RegisterEnemy(this);
    }

    private Boolean detectPlayer(Quaternion direction)
    {
        var vertical_adjust = rigid_body.transform.position;
        vertical_adjust.y = 0.55f;
        Debug.DrawRay(vertical_adjust,
                       direction * (rigid_body.transform.forward * aggro_range), Color.green);
        var result =  Physics.Raycast(vertical_adjust, direction * rigid_body.transform.forward,
                                out var hit,aggro_range) && hit.collider.CompareTag("Player");
        if (result)
        {
            player = hit.collider.gameObject;
        }
        return result;
    }

    private void Update()
    {

        if (current_state == State.Attacking)
        {
            life_bleed_remaining-=Time.deltaTime;
            if(life_bleed_remaining < 0 && life>0)
            {
                life_bleed_remaining = life_bleed_interval;
                life -= bleed_amount;
                if (slider != null)
                    slider.value = life;
            }
        }

          if (life <= 0)
        {
            if (player != null)
            {
                player.GetComponent<PlayerController>().ExitCombatState();
            }
            if (GameManager.Instance != null)
                GameManager.Instance.UnregisterEnemy(this);
            Destroy(this.gameObject);
            return;
        }

        if (debug == true)
        {
            Debug.DrawRay(rigid_body.transform.position, Quaternion.Euler(0, 0, 0) * (rigid_body.transform.forward * aggro_range), Color.green);
            Debug.DrawRay(rigid_body.transform.position, Quaternion.Euler(0, 20, 0) * (rigid_body.transform.forward * aggro_range), Color.green);
            Debug.DrawRay(rigid_body.transform.position, Quaternion.Euler(0, -20, 0) * (rigid_body.transform.forward * aggro_range), Color.green);
        }
            calculateWaypointTime();
        if (current_state == State.Patroling)
        {

            var direction_1 = Quaternion.Euler(0, 0, 0);
            var direction_2 = Quaternion.Euler(0, 20, 0);
            var direction_3 = Quaternion.Euler(0, -20, 0);
            var detect_1 = detectPlayer(direction_1);
            var detect_2 = detectPlayer(direction_2);
            var detect_3 = detectPlayer(direction_3);

            var seesPlayer = detect_1 || detect_2 || detect_3;

            Debug.DrawRay(rigid_body.transform.position, rigid_body.transform.forward* aggro_range, Color.green);
            if (seesPlayer)
            {
                setState(State.Attacking);
                audio_player.PlayOneShot(encounter_clip);
                // Debug.Log("Started Attacking: " + player);
                projectile_handler.initiate(player);
            }
        }

        if (nav_mesh_agent.remainingDistance == 0 && !nav_mesh_agent.pathPending)
        {
            if (current_state == State.Attacking)
            {
                if (delay_remaining <= 0)
                    nextWaypoint();
                else
                    delay_remaining -= Time.deltaTime;
                //Debug.Log("Current Delay: " + delay_remaining);
            }
            else
            {
                nextWaypoint();
            }
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        var projectile = other.GetComponentInParent<Projectile>();
        if (projectile && !projectile.enemy_immune)
        {
            life -= 25;
            if(life>=0 && slider != null)
            slider.value = life;
            // Debug.Log("This projectile has hurt the enemy");
            Destroy(projectile.gameObject);
        }
    }

    public void calculateWaypointTime()
    {
        var enemy_distance_vector =
            gameObject.transform.position - waypoints.transform.GetChild(current_waypoint).position;
        var enemy_velocity_vector = nav_mesh_agent.velocity;
        arrival_time = enemy_distance_vector.magnitude / enemy_velocity_vector.magnitude;
        // Debug.Log(arrival_time);
    }

    public float getArrivalTime()
    {
        if (arrival_time == Mathf.Infinity)
            arrival_time = 0;
        return arrival_time;
    }

    public NavMeshAgent getNavMeshAgent()
    {
        return nav_mesh_agent;
    }

    public Rigidbody getRigidBody()
    {
        return rigid_body;
    }

    private void setState(State state)
    {
        current_state = state;
    }

    private void nextWaypoint()
    {
        if (current_state == State.Attacking)
        {
            current_waypoint = (current_waypoint + attack_pattern) % waypoints.transform.childCount;
            next_waypoint = (current_waypoint + attack_pattern) % waypoints.transform.childCount;
            delay_remaining = transition_delay;
        }
        else
        {
            current_waypoint += 1;
            if (current_waypoint >= waypoints.transform.childCount) current_waypoint = 0;
        }

        var destination_waypoint = waypoints.transform.GetChild(current_waypoint);
        // Debug.Log("Going to waypoint: " + current_waypoint);
        nav_mesh_agent.SetDestination(destination_waypoint.position);
        nav_mesh_agent.speed = speed;
        nav_mesh_agent.acceleration = speed * 1000;
    }
}