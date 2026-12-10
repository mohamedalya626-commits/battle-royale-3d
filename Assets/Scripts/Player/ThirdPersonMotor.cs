using UnityEngine;

[RequireComponent(typeof(CharacterController))]
public class ThirdPersonMotor : MonoBehaviour
{
    [Header("Movement")]
    public float walkSpeed = 4.5f;
    public float sprintSpeed = 7.2f;
    public float jumpHeight = 1.35f;
    public float gravity = -22f;
    public float rotationSmoothTime = 0.10f;
    public Transform cameraTransform;

    public float CurrentSpeed { get; private set; }
    public bool IsGrounded { get; private set; }
    public float VerticalVelocity => verticalVelocity;

    private CharacterController controller;
    private float verticalVelocity;
    private float turnSmoothVelocity;

    void Awake()
    {
        controller = GetComponent<CharacterController>();
        if (cameraTransform == null && Camera.main != null)
            cameraTransform = Camera.main.transform;
    }

    void Update()
    {
        if (cameraTransform == null) return;

        float x = Input.GetAxisRaw("Horizontal");
        float z = Input.GetAxisRaw("Vertical");
        Vector3 input = Vector3.ClampMagnitude(new Vector3(x, 0f, z), 1f);
        IsGrounded = controller.isGrounded;

        if (IsGrounded && verticalVelocity < 0f) verticalVelocity = -2f;
        if (IsGrounded && Input.GetButtonDown("Jump"))
            verticalVelocity = Mathf.Sqrt(jumpHeight * -2f * gravity);
        verticalVelocity += gravity * Time.deltaTime;

        CurrentSpeed = 0f;
        bool aiming = Input.GetMouseButton(1);
        float cameraYaw = cameraTransform.eulerAngles.y;

        if (input.sqrMagnitude > 0.01f)
        {
            float moveAngle = Mathf.Atan2(input.x, input.z) * Mathf.Rad2Deg + cameraYaw;
            float facingAngle = aiming ? cameraYaw : moveAngle;
            float angle = Mathf.SmoothDampAngle(transform.eulerAngles.y, facingAngle,
                ref turnSmoothVelocity, rotationSmoothTime);
            transform.rotation = Quaternion.Euler(0f, angle, 0f);

            Vector3 direction = Quaternion.Euler(0f, moveAngle, 0f) * Vector3.forward;
            bool sprinting = !aiming && Input.GetKey(KeyCode.LeftShift);
            float speed = sprinting ? sprintSpeed : walkSpeed;
            CurrentSpeed = speed * input.magnitude;
            controller.Move(direction.normalized * CurrentSpeed * Time.deltaTime);
        }
        else if (aiming)
        {
            float angle = Mathf.SmoothDampAngle(transform.eulerAngles.y, cameraYaw,
                ref turnSmoothVelocity, rotationSmoothTime);
            transform.rotation = Quaternion.Euler(0f, angle, 0f);
        }

        controller.Move(Vector3.up * verticalVelocity * Time.deltaTime);
        IsGrounded = controller.isGrounded;
    }
}
