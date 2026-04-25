using Player;
using System;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.UI;
using UnityEngine.UIElements;
using static EnemyStateMachine;
using static UnityEngine.EventSystems.EventTrigger;
using Slider = UnityEngine.UI.Slider;

[RequireComponent(typeof(CapsuleCollider))]
[RequireComponent(typeof(NavMeshAgent))]
[RequireComponent(typeof(Rigidbody))]
[RequireComponent(typeof(Animator))]
[RequireComponent(typeof(EnemyStateMachine))]
[RequireComponent(typeof(EnemyEncounter))]
[RequireComponent(typeof(ProjectileHandler))]
[RequireComponent(typeof(AudioSource))]
[RequireComponent(typeof(ParticleSystem))]
public class Enemy : MonoBehaviour
{
    public float aggro_range = 0f;
    public int attack_pattern = 0;
    public AudioSource audio_player;
    public float bleed_amount = 1;
    public AudioClip encounter_clip;
    public AudioClip attack_clip;
    public AudioClip death_clip;
    public float max_life = 100;
    public AudioClip walk_clip;
    public float max_patience = 10;
    public bool show_raycast = true;
    public Slider slider;
    public Slider patience_slider;
    public GameObject patience_icon;
    public float speed = 10.0f;
    public float ray_vertical_adjust = 0.55f;
    public GameObject waypoints;
    [NonSerialized] public GameObject player;
    [NonSerialized] public float life;
    [NonSerialized] public float patience;
    public int experienceReward = 10;

    private Rigidbody rigid_body;
    private EnemyStateMachine state_machine;
    private string _uniqueId;
    private NavMeshAgent _navMeshAgent;
    private ParticleSystem _dustParticles;

    public string UniqueId => _uniqueId;

    private string BuildUniqueId()
    {
        var path = gameObject.name;
        var current = transform.parent;
        while (current != null)
        {
            path = $"{current.name}/{path}";
            current = current.parent;
        }
        return path;
    }

    private void Awake()
    {
        _dustParticles = GetComponent<ParticleSystem>();
        _navMeshAgent = GetComponent<NavMeshAgent>();
    }

    private void Start()
    {
        state_machine = GetComponent<EnemyStateMachine>();
        rigid_body = GetComponent<Rigidbody>();
        _uniqueId = BuildUniqueId();
        patience_slider = GameManager.Instance.patienceSlider;
        patience_icon.SetActive(false);
        if (patience_slider != null)
            patience_slider.gameObject.SetActive(false);
        if (GameManager.Instance != null && GameManager.Instance.IsEnemyDefeated(_uniqueId))
        {
            GameManager.Instance.NotifyDefeatedEnemySkipped();
            enabled = false;
            Destroy(gameObject);
            return;
        }

        if (GameManager.Instance != null)
            GameManager.Instance.RegisterEnemy(this);

        SetLife(max_life);
        SetPatience(max_patience);
    }

    private void Update()
    {
        var current_state = state_machine.enemy_animation.GetCurrentAnimatorStateInfo(0);
        if (life <= 0 && !state_machine.is_dying)
        {
            if(state_machine.getState() != State.Idle)
            {
                defeat();
            }
            state_machine.Kill();
            return;
        }
        if (state_machine.getState() != State.Idle && patience <= 0)
        {   
            // remove the health bar and display the patience icon if enemy gets defeated by patience
            if (slider != null)
                slider.gameObject.SetActive(false);
            if (patience_icon != null)
            {
                var rect = patience_icon.GetComponent<RectTransform>();
                rect.localPosition = new Vector3(rect.localPosition.x, rect.localPosition.y-1.5f, rect.localPosition.z);
                patience_icon.SetActive(true);
            }
            defeat();
            state_machine.giveUp();
        }
        if (show_raycast == true)
        {
            debugShowRays();
        }

        if (_navMeshAgent.velocity.magnitude > 0 && !_dustParticles.isPlaying)
        {
            _dustParticles.Play();
        }
        else if (_navMeshAgent.velocity.magnitude == 0 && _dustParticles.isPlaying)
        {
            _dustParticles.Pause();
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
            life -= projectile.Damage;
            SetLife(life);

            // Debug.Log("This projectile has hurt the enemy");
            Destroy(projectile.gameObject);
        }
    }

    private void defeat()
    {
        if (player != null) player.GetComponent<PlayerController>().ExitCombatState();
        if (GameManager.Instance != null)
            GameManager.Instance.UnregisterEnemy(this);
        GameManager.Instance.playerEvents.ExperienceGained(experienceReward);
        state_machine.projectile_handler.terminate();
    }

    private void SetLife(float life)
    {
        this.life = life;
        if (life >= 0 && slider != null)
            slider.value = life / max_life * 100;
    }
    public void SetPatience(float patience)
    {
        this.patience = patience;
        if (patience >= 0 && patience_slider != null)
        {
            patience_slider.value = patience / max_patience * 100;
        }
    }
}