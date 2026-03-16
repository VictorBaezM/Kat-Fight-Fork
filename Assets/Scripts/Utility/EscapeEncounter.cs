using UnityEngine;
using Player;
using TMPro;

[RequireComponent(typeof(PlayerController))]
[RequireComponent(typeof(CharacterController))]
public class EscapeEncounter : MonoBehaviour
{
    [SerializeField] private DrawCombatZone combatZone;

    [SerializeField] private GameObject escapePanel;
    [SerializeField] private TMP_Text escapeText;

    [SerializeField] private float maxEscapeTime = 5f;

    private PlayerController _player;
    private CharacterController _characterController;
    private float _currentEscapeTime;
    private bool _isEscaping;

    void Awake()
    {
        _player = GetComponent<PlayerController>();
        _characterController = GetComponent<CharacterController>();
        ResetEscapeTimer();
    }
    
    void LateUpdate() // need late update or conflicts with playerController update
    {
        if (_player.currentState == PlayerController.PlayerState.Fighting)
        {
            HandleCombatZone();
        } 
        else if (_isEscaping)
        {
            ResetEscapeTimer();
        }
    }

    private void HandleCombatZone()
    {
        Vector3 currentXZ = new Vector3(transform.position.x, 0f, transform.position.z);
        Vector3 centerXZ = new Vector3(_player.CombatCenter.x, 0f, _player.CombatCenter.z);

        float maxDist = combatZone.radius - _characterController.radius - 0.05f;

        if (Vector3.Distance(currentXZ, centerXZ) > maxDist)
        {
            // find arena edge point
            Vector3 arenaEdge = centerXZ + (currentXZ - centerXZ).normalized * maxDist;

            // just moving the character back causes it to get stuck in circle sometimes.
            // so we teleport
            Vector3 safePosition = new Vector3(arenaEdge.x, transform.position.y, arenaEdge.z);
            transform.position = safePosition;

            _isEscaping = true;
            _currentEscapeTime -= Time.deltaTime;

            if (escapePanel != null && escapeText != null)
            {
                escapePanel.SetActive(true);
                escapeText.text = "Escaping... " + Mathf.CeilToInt(_currentEscapeTime).ToString();
            }

            if (_currentEscapeTime <= 0f)
            {
                _player.ExitCombatState();
                ResetEscapeTimer();
            }
        }
        else if (_isEscaping) // reset the timer if player stops escaping
        {
            ResetEscapeTimer();
        }
    }

    private void ResetEscapeTimer()
    {
        _isEscaping = false;
        _currentEscapeTime = maxEscapeTime;

        if (escapePanel != null)
        {
            escapePanel.SetActive(false);
        }
    }
}
