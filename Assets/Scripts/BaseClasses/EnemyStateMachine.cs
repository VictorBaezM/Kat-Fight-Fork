using Player;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.UI;
using static UnityEngine.EventSystems.EventTrigger;
using Debug = UnityEngine.Debug;
using Random = UnityEngine.Random;
[RequireComponent(typeof(ProjectileHandler))]
public class EnemyStateMachine : MonoBehaviour
{
    public enum State
    {
        Idle,
        Patroling,
        Pursuing,
        Attacking,
        Dying
    }
    public enum Timer
    {
        Pursue_Max,
        Pursue_Remaining,
        Pursue_Cooldown_Max,
        Pursue_Cooldown_Remaining,
        Waypoint_Delay_Max,
        Waypoint_Delay_Remaining,
        Attack_Move,
        Attack_Move_Max,
        Patience_Bleed_Max,
        Patience_Bleed_Remaining
    }

    public int current_waypoint;
    [NonSerialized] public Animator enemy_animation;
    [NonSerialized] public Boolean is_dying = false;
    [NonSerialized] public ProjectileHandler projectile_handler;
    private Enemy enemy;
    private EnemyEncounter enemy_encounter;
    private State current_state;
    private NavMeshAgent nav_mesh_agent;
    private Rigidbody rigid_body;
    private Dictionary<Timer, float> state_timers = new Dictionary<Timer, float>
    {
        {Timer.Pursue_Max,5f},
        {Timer.Pursue_Remaining,5f},
        {Timer.Pursue_Cooldown_Max, 2f},
        {Timer.Pursue_Cooldown_Remaining,0f},
        {Timer.Waypoint_Delay_Max,3f},
        {Timer.Waypoint_Delay_Remaining,3f},
        {Timer.Patience_Bleed_Max,1f},
        {Timer.Patience_Bleed_Remaining,1f}
    };
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        current_state = State.Patroling;
        enemy = GetComponent<Enemy>();
        rigid_body = GetComponent<Rigidbody>();
        nav_mesh_agent = GetComponent<NavMeshAgent>();
        projectile_handler = GetComponent<ProjectileHandler>();
        enemy_encounter = GetComponent<EnemyEncounter>();
        enemy_animation = GetComponent<Animator>();
        enemy.audio_player.clip = enemy.walk_clip;
        //enemy.audio_player.volume = 2f;
        enemy.audio_player.loop = true;
        enemy.audio_player.Play();
    }

    public bool IsAttacking => current_state == State.Attacking;

    // Update is called once per frame
    void Update()
    {
        switch (current_state)
        {
            case State.Patroling:
                if (!enemy_animation.GetCurrentAnimatorStateInfo(0).IsName("walk"))
                {
                    enemy_animation.SetTrigger("StartWalking");
                    enemy.audio_player.loop = true;
                    enemy.audio_player.Play();
                    if (enemy.patience_slider != null)
                        enemy.patience_slider.gameObject.SetActive(false);
                    enemy.SetPatience(enemy.max_patience);
                }
                var direction_1 = Quaternion.Euler(0, 0, 0);
                var direction_2 = Quaternion.Euler(0, 20, 0);
                var direction_3 = Quaternion.Euler(0, -20, 0);
                var detect_1 = detectPlayer(direction_1);
                var detect_2 = detectPlayer(direction_2);
                var detect_3 = detectPlayer(direction_3);

                var seesPlayer = detect_1 || detect_2 || detect_3;

                if (seesPlayer && state_timers[Timer.Pursue_Cooldown_Remaining] <= 0)
                {
                    setState(State.Pursuing);
                    enemy.audio_player.PlayOneShot(enemy.encounter_clip,2f);
                }
                else
                {
                    if (nav_mesh_agent.remainingDistance == 0 && !nav_mesh_agent.pathPending)
                    {
                        nextWaypoint();
                    }
                }
                state_timers[Timer.Pursue_Cooldown_Remaining] -= Time.deltaTime;
                break;
            case State.Idle:
                break;
            case State.Pursuing:
                enemy.SetPatience(enemy.max_patience);
                if (state_timers[Timer.Pursue_Remaining]< 0)
                {
                    setState(State.Patroling);
                    state_timers[Timer.Pursue_Cooldown_Remaining]= state_timers[Timer.Pursue_Cooldown_Max];
                    state_timers[Timer.Pursue_Remaining] = state_timers[Timer.Pursue_Max];
                }
                else if (!nav_mesh_agent.pathPending && nav_mesh_agent.remainingDistance<3f)
                {
                    setState(State.Attacking);
                }
                else
                {
                    nav_mesh_agent.SetDestination(enemy.player.transform.position);
                }
                state_timers[Timer.Pursue_Remaining]-=Time.deltaTime;
                break;
            case State.Attacking:
                //Debug.Log("Saw Player");
                enemy.audio_player.loop = false;
                nav_mesh_agent.isStopped = true;
                nav_mesh_agent.velocity = Vector3.zero;
                if (!projectile_handler.isActive())
                {
                    if (enemy.patience_slider != null)
                        enemy.patience_slider.gameObject.SetActive(true);
                    enemy_animation.SetTrigger("StopWalking");
                    enemy_encounter.triggerCombat(enemy.player);
                    projectile_handler.initiate(enemy.player);
                    state_timers[Timer.Pursue_Cooldown_Remaining] = state_timers[Timer.Pursue_Cooldown_Max];
                }
                if (state_timers[Timer.Patience_Bleed_Remaining]<=0)
                {
                    enemy.SetPatience(enemy.patience -enemy.bleed_amount);
                    state_timers[Timer.Patience_Bleed_Remaining] = state_timers[Timer.Patience_Bleed_Max];

                }
                state_timers[Timer.Patience_Bleed_Remaining] -= Time.deltaTime;
                break;
            case State.Dying:
                if (enemy.patience_slider != null)
                    enemy.patience_slider.gameObject.SetActive(false);
                nav_mesh_agent.velocity = Vector3.zero;
                var status = enemy_animation.GetCurrentAnimatorStateInfo(0);
                var time = status.normalizedTime;
                if(status.IsName("die")&& time > 1.0f)
                {
                    Destroy(gameObject);
                }
                break;
        }
 }

    public void Kill()
    {
        GameManager.Instance.pacifist = false;
        is_dying = true;
        enemy_animation.SetTrigger("Die");
        setState(State.Dying);
        enemy.audio_player.PlayOneShot(enemy.death_clip);

    }

    public void giveUp()
    {
        enemy_animation.SetTrigger("Die");
        setState(State.Idle);
        if (enemy.patience_slider != null)
            enemy.patience_slider.gameObject.SetActive(false);
    }

    private void nextWaypoint()
    {
        current_waypoint = (current_waypoint + enemy.attack_pattern) % enemy.waypoints.transform.childCount;
        state_timers[Timer.Waypoint_Delay_Remaining] = state_timers[Timer.Waypoint_Delay_Max];

        //current_waypoint += 1;
        //if (current_waypoint >= enemy.waypoints.transform.childCount) current_waypoint = 0;

        var destination_waypoint = enemy.waypoints.transform.GetChild(current_waypoint);
        //Debug.Log("Going to waypoint: " + current_waypoint);
        nav_mesh_agent.SetDestination(destination_waypoint.position);
        nav_mesh_agent.speed = enemy.speed;
        nav_mesh_agent.acceleration = enemy.speed * 1000;
    }



    private bool detectPlayer(Quaternion direction)
    {
        var enemy_posititon = rigid_body.transform.position;
        enemy_posititon.y += enemy.ray_vertical_adjust;
        Debug.DrawRay(enemy_posititon, direction * (rigid_body.transform.forward * enemy.aggro_range), Color.green);
        var result = Physics.Raycast(enemy_posititon, direction * rigid_body.transform.forward,out var hit, enemy.aggro_range) && hit.collider.CompareTag("Player");
        if (result) {
            enemy.player = hit.collider.gameObject;
        }
        return result;
    }

    public void setState(State state)
    {
        current_state = state;
    }

    public State getState()
    {
        return current_state;
    }
}
