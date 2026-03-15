using UnityEngine;

public class DoorTrigger : MonoBehaviour
{
    [SerializeField] private GameObject door;
    [SerializeField] private float openAngle = 90f;
    [SerializeField] private float openSpeed = 2f;

    private Quaternion _closedRotation;

    private bool _isOpen = false;
    private Quaternion _openRotation;

    private bool _playerInRange;

    public void Start()
    {
        _closedRotation = door.transform.localRotation;
    }

    public void Update()
    {
        var target = _playerInRange ? _openRotation : _closedRotation;
        door.transform.localRotation =
            Quaternion.Lerp(door.transform.localRotation, target, Time.deltaTime * openSpeed);
    }

    public void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            _playerInRange = true;
            var toPlayer = other.transform.position - door.transform.position;
            var dot = Vector3.Dot(transform.forward, toPlayer);

            var angle = dot > 0 ? Mathf.Abs(openAngle) : -Mathf.Abs(openAngle);
            _openRotation = _closedRotation * Quaternion.Euler(0, angle, 0);
        }
    }

    public void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("Player")) _playerInRange = false;
    }
}