using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerMovement3D : MonoBehaviour
{
    [Header("Referencias")]
    [SerializeField] private CharacterController controller;
    [SerializeField] private Animator animator; // el de Modelo_Humanoide

    [Header("Parámetros de Movimiento")]
    [SerializeField] private float speed = 5f;
    [SerializeField] private float runSpeed = 9f;
    [SerializeField] private float rotationSpeed = 10f;
    [SerializeField] private float gravity = -20f;
    [SerializeField] private float jumpHeight = 1.5f;

    private Vector2 moveInput;
    private float verticalVelocity;
    private bool isRunning;

    private void Awake()
    {
        if (controller == null) controller = GetComponent<CharacterController>();
        if (animator == null) animator = GetComponentInChildren<Animator>();
    }

    public void OnMove(InputValue value) => moveInput = value.Get<Vector2>();
    public void OnRun(InputValue value) => isRunning = value.isPressed;

    public void OnJump(InputValue value)
    {
        if (value.isPressed && controller.isGrounded)
        {
            verticalVelocity = Mathf.Sqrt(jumpHeight * -2f * gravity);
            if (animator != null) animator.SetTrigger("Jump");
        }
    }

    private void Update()
    {
        // 1. Vector2 (XY) a plano XZ
        Vector3 move = new Vector3(moveInput.x, 0f, moveInput.y);
        if (move.sqrMagnitude > 1f) move.Normalize();

        float currentTargetSpeed = isRunning ? runSpeed : speed;

        // 2. Parámetros del Animator
        if (animator != null)
        {
            float speedParam = move.magnitude * (isRunning ? 1.0f : 0.5f);
            animator.SetFloat("Speed", speedParam, 0.1f, Time.deltaTime);
            animator.SetFloat("Turn", moveInput.x, 0.1f, Time.deltaTime);
            animator.SetBool("IsGrounded", controller.isGrounded);
        }

        // 3. Gravedad
        if (controller.isGrounded && verticalVelocity < 0f)
            verticalVelocity = -2f;
        verticalVelocity += gravity * Time.deltaTime;

        // 4. Desplazamiento
        Vector3 velocity = move * currentTargetSpeed;
        velocity.y = verticalVelocity;
        controller.Move(velocity * Time.deltaTime);

        // 5. Rotación suave
        if (move.sqrMagnitude > 0.01f)
        {
            Quaternion targetRotation = Quaternion.LookRotation(move);
            transform.rotation = Quaternion.Slerp(
                transform.rotation, targetRotation, rotationSpeed * Time.deltaTime);
        }
    }
}