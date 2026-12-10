using UnityEngine;

// Add an Animator to the character model and use these parameter names:
// Speed (float), Grounded (bool), VerticalVelocity (float).
[RequireComponent(typeof(ThirdPersonMotor))]
public class PlayerAnimatorDriver : MonoBehaviour
{
    public Animator animator;
    private ThirdPersonMotor motor;

    void Awake()
    {
        motor = GetComponent<ThirdPersonMotor>();
        if (animator == null) animator = GetComponentInChildren<Animator>();
    }

    void Update()
    {
        if (animator == null) return;
        animator.SetFloat("Speed", motor.CurrentSpeed, 0.12f, Time.deltaTime);
        animator.SetBool("Grounded", motor.IsGrounded);
        animator.SetFloat("VerticalVelocity", motor.VerticalVelocity);
    }
}
