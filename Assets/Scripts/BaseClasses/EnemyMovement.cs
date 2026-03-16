using UnityEngine;
using UnityEngine.AI;

public class EnemyMovement : MonoBehaviour
{
    public enum State
    {
        Patroling,
        Attacking
    }

    public GameObject waypoints;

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
    private NavMeshAgent nav_mesh_agent;
    private ProjectileHandler projectile_handler;
    private Rigidbody rigid_body;

    private void Start()
    {
        nav_mesh_agent = GetComponent<NavMeshAgent>();
        rigid_body = GetComponent<Rigidbody>();
        projectile_handler = GetComponent<ProjectileHandler>();
        current_state = State.Patroling;
        current_waypoint = 0;
        arrival_time = 0;
        nextWaypoint();

        if (GameManager.Instance != null)
            GameManager.Instance.RegisterEnemy(this);
    }

    private void Update()
    {
        calculateWaypointTime();
        if (current_state == State.Patroling)
        {
            var seesPlayer = Physics.Raycast(rigid_body.transform.position, rigid_body.transform.forward, out var hit,
                                 aggro_range) &&
                             hit.collider.CompareTag("Player");
            Debug.DrawRay(rigid_body.transform.position, rigid_body.transform.forward, Color.green);
            if (seesPlayer)
            {
                setState(State.Attacking);
                Debug.Log("Started Attacking: " + hit.collider.gameObject);
                projectile_handler.initiate(hit.collider.gameObject);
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
            Debug.Log("This projectile has hurt the enemy");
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
        Debug.Log("Going to waypoint: " + current_waypoint);
        nav_mesh_agent.SetDestination(destination_waypoint.position);
        nav_mesh_agent.speed = speed;
        nav_mesh_agent.acceleration = speed * 1000;
    }
}