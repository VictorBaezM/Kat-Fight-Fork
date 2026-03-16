using UnityEngine;
using System.Linq;

public class QuestCopController : MonoBehaviour
{
    public GameObject[] enemies;
    public GameObject boss;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        if (enemies.All(enemy => enemy == null) && boss != null)
        {
            // Spawn the boss
            boss = Instantiate(boss);
        }
    }
}
