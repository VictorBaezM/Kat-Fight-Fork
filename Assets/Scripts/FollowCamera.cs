using UnityEngine;
using UnityEngine.InputSystem;

public class FollowCamera : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private Transform playerHead;
    private Vector3 offset; // The initial distance from the camera to the target
    // private float turnSpeed = 2f;

    // [Header("Settings")]
    // [SerializeField] private float mouseSensitivity = 0.15f;
    // [SerializeField] private float stickSensitivity = 120f;
    // [SerializeField] private float minPitch = -80f;
    // [SerializeField] private float maxPitch =  80f;
    // [SerializeField] private float mouseSpeed = 2f;
    //

    private float _yaw;
    private float _pitch;

    // private InputActionMap map;
    // private InputAction lookAction;

    void Start()
    {
        offset = transform.position - playerHead.position;
        Cursor.lockState = CursorLockMode.Locked;

        // // Initialize from current angles so camera doesn't snap on start
        // _yaw   = transform.eulerAngles.y;
        // _pitch = transform.eulerAngles.x;
        //
        // map = new InputActionMap("Follow Camera");
        //
        // lookAction = map.AddAction("look", type: InputActionType.Value);
        // lookAction.AddBinding("<Gamepad>/rightStick");
        // lookAction.AddBinding("<Mouse>/delta");
        // lookAction.Enable();
    }

    
    private void LateUpdate()
    {
        // bool isMouse = Mouse.current != null &&
        //                Mouse.current.delta.ReadValue() != Vector2.zero;
        //
        // float scale = isMouse ? mouseSensitivity : stickSensitivity * Time.deltaTime;
        //
        // _yaw   += lookAction.ReadValue<Vector2>().x * scale;
        // _pitch -= lookAction.ReadValue<Vector2>().y * scale;
        // _pitch  = Mathf.Clamp(_pitch, minPitch, maxPitch);
        //
        // // Build a rotation from yaw and pitch
        // Quaternion rotation = Quaternion.Euler(_pitch, _yaw, 0f);
        
        transform.position = playerHead.position + offset;
        // transform.rotation = playerHead.rotation;
    }
}