using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(Rigidbody))]
public class PlayerController3D : MonoBehaviour
{
    [SerializeField] private float speed = 5f;

    // Límites del suelo (ajústalos en el Inspector)
    [SerializeField] private float minX = -4.5f;
    [SerializeField] private float maxX = 4.5f;
    [SerializeField] private float minZ = -4.5f;
    [SerializeField] private float maxZ = 4.5f;

    private Rigidbody rb;
    private Vector2 movementInput;

    void Awake()
    {
        rb = GetComponent<Rigidbody>();
    }

    // Lo llama el Player Input (acción "Move")
    void OnMove(InputValue input)
    {
        movementInput = input.Get<Vector2>();
    }

    void FixedUpdate()
    {
        // 1. Mover en X y Z, conservando la velocidad vertical (gravedad)
        Vector3 velocity = rb.linearVelocity; // en Unity 2022 o anterior: rb.velocity
        velocity.x = movementInput.x * speed;
        velocity.z = movementInput.y * speed;
        rb.linearVelocity = velocity;

        // 2. Restringir (Clamp) la posición
        Vector3 pos = rb.position;
        pos.x = Mathf.Clamp(pos.x, minX, maxX);
        pos.z = Mathf.Clamp(pos.z, minZ, maxZ);
        rb.position = pos;
    }
}