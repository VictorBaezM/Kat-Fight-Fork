using UnityEngine;
public class NPC : MonoBehaviour
{
    void Start()
    {
        var animator = gameObject.GetComponent<Animator>();
        if (animator == null) {
            animator = gameObject.GetComponentInChildren<Animator>();
        }
        if (animator != null)
        {
            animator.SetTrigger("Idle");
        }
        else
        {
            Debug.LogError("NPC does not have animator attached");
        }
    }
}
