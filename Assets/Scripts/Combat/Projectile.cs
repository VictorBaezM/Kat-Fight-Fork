using UnityEngine;
using UnityEngine.AI;

public class Projectile : MonoBehaviour
{
    public bool parryed;
    public bool enemy_immune = true;
    private float expire_remaining;
    private Enemy parent;

    private readonly int parry_speed = 8;
    private readonly float projectile_expire = 5f;
    private readonly int target_waypoint = 0;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    private void Start()
    {
        expire_remaining = projectile_expire;
    }

    // Update is called once per frame
    private void Update()
    {
        if (expire_remaining <= 0)
            Destroy(gameObject);
        else
            expire_remaining -= Time.deltaTime;

        //if (parryed)
        //{
        //    parryed = false;
        //    Parry();
        //}
    }

    public void setParent(Enemy parent)
    {
        this.parent = parent;
    }

    public void Parry(Vector3 direction)
    {
        if (parent == null)
        {
            Destroy(gameObject);
            return;
        }

        enemy_immune = false;
        expire_remaining = projectile_expire + 5f;
        changeColor();
        var body = GetComponent<Rigidbody>();
        body.linearVelocity = Vector3.zero;
        body.AddForce(direction*100, ForceMode.Impulse);
        //gameObject.AddComponent<NavMeshAgent>();
        //var guide = gameObject.GetComponent<NavMeshAgent>();
        //guide.SetDestination(parent.gameObject.transform.position);




        //var enemy_current_waypoint = parent.current_waypoint;
        //var current_waypoint_location = parent.waypoints.transform.GetChild(enemy_current_waypoint).position;

        //var waypoint_distance = current_waypoint_location - transform.position;
        //var normalize_vector = Vector3.Normalize(waypoint_distance);
        //var velocity_vector = normalize_vector * parry_speed;
        //var body = GetComponent<Rigidbody>();
        //body.linearVelocity = Vector3.zero;

        //var time_expected = calculateTime(parent.waypoints.transform.GetChild(target_waypoint).position);

        //if (parent.getArrivalTime() >= time_expected)
        //{
        //    var enemy_velocity = parent.getNavMeshAgent().velocity;
        //    var future_position = parent.waypoints.transform.position + time_expected * enemy_velocity;
        //    var projectile_direction = future_position - transform.position;
        //    var normal_vector = Vector3.Normalize(projectile_direction);
        //    var velocity = normal_vector * parry_speed;
        //    gameObject.SetActive(false);
        //    gameObject.SetActive(true);
        //    body.AddForce(velocity, ForceMode.Impulse);
        //}
        //else if (parent.getArrivalTime() + parent.transition_delay >= time_expected)
        //{
        //    body.AddForce(velocity_vector, ForceMode.Impulse);
        //}
        //else
        //{
        //    body.AddForce(velocity_vector, ForceMode.Impulse);
        //}
    }

    private void changeColor()
    {
        var renderer = gameObject.GetComponent<Renderer>();
        if (renderer != null)
        {
            renderer.material.color = Color.red;
        }
        else
        {
            var renderers = gameObject.GetComponentsInChildren<Renderer>();
            if (renderers != null)
                foreach (var r in renderers)
                    r.material.color = Color.red;
        }
    }


    //public float calculateTime(Vector3 target)
    //{
    //    var waypoint_distance = target - transform.position;
    //    var normalize_vector = Vector3.Normalize(waypoint_distance);
    //    var velocity_vector = normalize_vector * parry_speed;
    //    var time_expected = waypoint_distance.magnitude / velocity_vector.magnitude;
    //    // Debug.Log(time_expected);
    //    return time_expected;
    //}
}