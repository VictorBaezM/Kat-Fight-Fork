using Player;
using System;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.UI;
using static UnityEngine.EventSystems.EventTrigger;

[RequireComponent(typeof(CapsuleCollider))]
[RequireComponent(typeof(Rigidbody))]
[RequireComponent(typeof(EnemyStateMachine))]
[RequireComponent(typeof(EnemyEncounter))]
[RequireComponent(typeof(ProjectileHandler))]
[RequireComponent(typeof(AudioSource))]
public class Enemy : MonoBehaviour
{
    public float aggro_range = 0f;
    public int attack_pattern = 0;
    public AudioSource audio_player;
    public float bleed_amount = 1;
    public AudioClip encounter_clip;
    public AudioClip attack_clip;
    public float life = 100;
    public bool show_raycast = true;
    public Slider slider;
    public float speed = 10.0f;
    public float ray_vertical_adjust = 0.55f;
    public GameObject waypoints;
    [NonSerialized] public GameObject player;

    private Rigidbody rigid_body;
    private EnemyStateMachine state_machine;

    private void Start()
    {
        state_machine = GetComponent<EnemyStateMachine>();
        rigid_body = GetComponent<Rigidbody>();
        if (GameManager.Instance != null)
            GameManager.Instance.RegisterEnemy(this);

        if (slider != null)
            slider.value = life;
    }

   

    private void Update()
    {
        if (life <= 0)
        {
            if (player != null) player.GetComponent<PlayerController>().ExitCombatState();
            if (GameManager.Instance != null)
                GameManager.Instance.UnregisterEnemy(this);
            Destroy(gameObject);
            return;
        }
        if (show_raycast == true)
        {
            debugShowRays();
        }
    }

    void debugShowRays()
    {
        var rb_transform = rigid_body.transform;
        Debug.DrawRay(rb_transform.position, Quaternion.Euler(0, 0, 0) * (rb_transform.forward * aggro_range), Color.green);
        Debug.DrawRay(rb_transform.position, Quaternion.Euler(0, 20, 0) * (rb_transform.forward * aggro_range), Color.green);
        Debug.DrawRay(rb_transform.position, Quaternion.Euler(0, -20, 0) * (rb_transform.forward * aggro_range), Color.green);
    }

    public void pause()
    {
        state_machine.enabled = false;
    }

    public void unpause()
    {
        state_machine.enabled = true;
    }

    private void OnTriggerEnter(Collider other)
    {
        var projectile = other.GetComponentInParent<Projectile>();
        if (projectile && !projectile.enemy_immune)
        {
            life -= 25;
            if (life >= 0 && slider != null)
                slider.value = life;
            // Debug.Log("This projectile has hurt the enemy");
            Destroy(projectile.gameObject);
        }
    }
    public Rigidbody getRigidBody()
    {
        return rigid_body;
    }
}