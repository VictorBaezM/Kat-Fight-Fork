using UnityEngine;
using Player;

public class DoorTrigger : MonoBehaviour
{
    [SerializeField] private GameObject door;
    [SerializeField] private float openAngle = 90f;
    [SerializeField] private float openSpeed = 2f;

    private bool _isOpen = false;

    private bool _playerInRange = false;

    private Quaternion _closedRotation;
    private Quaternion _openRotation;

    public void Start()
    {
        _closedRotation = door.transform.localRotation;
    }

    public void Update()
    {
        Quaternion target = _playerInRange ? _openRotation : _closedRotation;
        door.transform.localRotation =
           Quaternion.Lerp(door.transform.localRotation, target, Time.deltaTime * openSpeed);
    }

    public void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            _playerInRange = true;
            Vector3 toPlayer = other.transform.position - door.transform.position;
            float dot = Vector3.Dot(transform.forward, toPlayer);

            float angle = dot > 0 ? Mathf.Abs(openAngle) : -Mathf.Abs(openAngle);
            _openRotation = _closedRotation * Quaternion.Euler(0, angle, 0);
        }
    }

    public void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            _playerInRange = false;
        }
    }

}
