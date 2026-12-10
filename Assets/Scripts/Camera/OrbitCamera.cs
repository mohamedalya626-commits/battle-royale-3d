using UnityEngine;

public class OrbitCamera : MonoBehaviour
{
    public Transform target;
    public Vector3 targetOffset = new Vector3(0f, 1.55f, 0f);
    public float distance = 5f;
    public float minDistance = 2f;
    public float maxDistance = 8f;
    public float sensitivity = 2.5f;
    public float minPitch = -25f;
    public float maxPitch = 70f;
    public float followSharpness = 15f;
    private float yaw;
    private float pitch = 12f;

    void Start()
    {
        if (target != null) yaw = target.eulerAngles.y;
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }

    void LateUpdate()
    {
        if (target == null) return;
        yaw += Input.GetAxis("Mouse X") * sensitivity;
        pitch -= Input.GetAxis("Mouse Y") * sensitivity;
        pitch = Mathf.Clamp(pitch, minPitch, maxPitch);
        distance = Mathf.Clamp(distance - Input.GetAxis("Mouse ScrollWheel") * 3f,
            minDistance, maxDistance);
        Quaternion rotation = Quaternion.Euler(pitch, yaw, 0f);
        Vector3 focus = target.position + targetOffset;
        Vector3 desired = focus - rotation * Vector3.forward * distance;
        transform.position = Vector3.Lerp(transform.position, desired,
            1f - Mathf.Exp(-followSharpness * Time.deltaTime));
        transform.rotation = rotation;
    }

    void OnDisable()
    {
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
    }
}
