using UnityEngine;

public class PlayerFollow : MonoBehaviour
{
    public Transform playerTransform; // Referencia al jugador
    private Vector3 offset; // Desplazamiento entre la cámara y el jugador
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        offset = transform.position - playerTransform.position;
    }

    // Update is called once per frame
    void Update()
    {
        transform.position = playerTransform.position + offset;
    }
}
