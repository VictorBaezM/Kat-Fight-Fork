using UnityEngine;
using UnityEngine.AI;

public class Projectile : MonoBehaviour
{
    public bool parryed;
    public bool enemy_immune = true;
    private float expire_remaining;
    private Enemy parent;

    public AudioSource audio_player;
    public AudioClip parry_clip;
    private readonly int parry_speed = 8;
    private readonly float projectile_expire = 5f;
    private readonly int target_waypoint = 0;

    public int Damage { get; private set; } = 25;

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

    public void Parry(Vector3 playerPosition, int damage)
    {
        this.Damage = damage;
        Parry(playerPosition);
    }

    public void Parry(Vector3 player_position)
    {
        audio_player.PlayOneShot(parry_clip);
        if (parent == null)
        {
            Destroy(gameObject);
            return;
        }

        enemy_immune = false;
        expire_remaining = projectile_expire + 5f;
        changeColor();
        var body = GetComponent<Rigidbody>();
        //parent.transform.position - player_position
        //projectile_body.AddForce(
        //            (Quaternion.Euler(0, 0, 0) * player_reference.transform.position - body.transform.position) / tempo,
        //            ForceMode.Impulse);
        body.linearVelocity = Vector3.zero;
        var parent_vector = parent.transform.position;
        var adjusted_projectile = new Vector3(player_position.x,0,player_position.z);
        var adjusted_parent = new Vector3(parent_vector.x, 0, parent_vector.z);
        body.AddForce(adjusted_parent - adjusted_projectile, ForceMode.Impulse);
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

}