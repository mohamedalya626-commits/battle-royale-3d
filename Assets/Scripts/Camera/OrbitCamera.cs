using UnityEngine;

public class OrbitCamera : MonoBehaviour
{
    [Header("Target")]
    public Transform target;
    public Vector3 targetOffset = new Vector3(0f, 1.55f, 0f);
    public Vector3 shoulderOffset = new Vector3(0.55f, 0.1f, 0f);

    [Header("Orbit")]
    public float distance = 5f;
    public float minDistance = 2f;
    public float maxDistance = 8f;
    public float aimDistance = 2.8f;
    public float sensitivity = 2.5f;
    public float minPitch = -25f;
    public float maxPitch = 70f;
    public float followSharpness = 15f;

    [Header("Collision")]
    public float collisionRadius = 0.22f;
    public float collisionPadding = 0.12f;
    public LayerMask collisionMask = ~0;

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

        bool aiming = Input.GetMouseButton(1);
        float wantedDistance = aiming ? aimDistance : distance;
        if (!aiming)
            distance = Mathf.Clamp(distance - Input.GetAxis("Mouse ScrollWheel") * 3f,
                minDistance, maxDistance);

        Quaternion rotation = Quaternion.Euler(pitch, yaw, 0f);
        Vector3 focus = target.position + targetOffset;
        if (aiming) focus += rotation * shoulderOffset;

        Vector3 direction = -(rotation * Vector3.forward);
        float allowedDistance = wantedDistance;
        if (Physics.SphereCast(focus, collisionRadius, direction, out RaycastHit hit,
            wantedDistance, collisionMask, QueryTriggerInteraction.Ignore))
            allowedDistance = Mathf.Max(0.35f, hit.distance - collisionPadding);

        Vector3 desired = focus + direction * allowedDistance;
        float blend = 1f - Mathf.Exp(-followSharpness * Time.deltaTime);
        transform.position = Vector3.Lerp(transform.position, desired, blend);
        transform.rotation = rotation;
    }

    void OnDisable()
    {
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
    }
}
