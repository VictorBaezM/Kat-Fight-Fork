using UnityEngine;

public class QuestCopController : MonoBehaviour
{
    public GameObject boss;

    private bool _bossSpawned;

    private void Start()
    {
        if (GameManager.Instance != null)
            GameManager.Instance.OnAllEnemiesDefeated += OnAllEnemiesDefeated;
    }

    private void OnDestroy()
    {
        if (GameManager.Instance != null)
            GameManager.Instance.OnAllEnemiesDefeated -= OnAllEnemiesDefeated;
    }

    private void OnAllEnemiesDefeated()
    {
        if (_bossSpawned || boss == null) return;
        _bossSpawned = true;

        Instantiate(boss);
        Debug.Log("Boss spawned!");
    }
}
