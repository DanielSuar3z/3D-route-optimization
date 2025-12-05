using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem; // Si usas Starter Assets con PlayerInput

public class AvatarMover : MonoBehaviour
{
    public List<Vector3> rutaPuntos;
    public float velocidad = 2f;

    private int puntoActual = 0;
    private CharacterController controller;
    private PlayerInput playerInput; // Para desactivar input del jugador

    void Start()
    {
        controller = GetComponent<CharacterController>();
        playerInput = GetComponent<PlayerInput>();

        if (playerInput != null)
            playerInput.enabled = false; // Desactiva el control del jugador
    }

    void Update()
    {
        if (rutaPuntos == null || rutaPuntos.Count == 0 || puntoActual >= rutaPuntos.Count)
            return;

        Vector3 destino = rutaPuntos[puntoActual];
        Vector3 direccion = (destino - transform.position);
        direccion.y = 0f; // Evita movimiento vertical

        if (direccion.magnitude < 0.1f)
        {
            puntoActual++;
            if (puntoActual >= rutaPuntos.Count)
            {
                if (playerInput != null)
                    playerInput.enabled = true; // Devuelve el control al jugador

                enabled = false; // Movimiento terminado
                return;
            }
        }

        // Gira suavemente hacia el destino
        if (direccion != Vector3.zero)
        {
            Quaternion rotacion = Quaternion.LookRotation(direccion);
            transform.rotation = Quaternion.Slerp(transform.rotation, rotacion, Time.deltaTime * 5f);
        }

        // Mueve usando CharacterController
        Vector3 movimiento = direccion.normalized * velocidad * Time.deltaTime;
        controller.Move(movimiento);
    }
}
