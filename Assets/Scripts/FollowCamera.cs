using UnityEngine;

public class FollowCamera : MonoBehaviour
{
    public Transform target; // Reference to the player/target object
    private Vector3 offset; // The initial distance from the camera to the target
    private float turnSpeed = 2f;

    // Start is called before the first frame update
    private void Start()
    {
        // Calculate the initial offset between the camera and the target
        offset = transform.position - target.position;
    }

    // LateUpdate is called once per frame, after all Update functions
    private void LateUpdate()
    {
        // Set the camera's position to the target's position plus the original offset
        transform.position = target.position + offset;

        Quaternion targetRotation = target.rotation;
        transform.rotation = Quaternion.Slerp(transform.rotation, targetRotation, Time.deltaTime * turnSpeed);
    }

   
}