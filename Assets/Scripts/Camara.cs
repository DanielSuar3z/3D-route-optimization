using UnityEngine;

public class FreeLookCamera : MonoBehaviour
{
    public Transform target;        // El objeto que queremos seguir (avatar)
    public Vector3 offset = new Vector3(0, 3, -5); // Posición relativa a seguir
    public float mouseSensitivity = 2f;
    public float distance = 5f;
    public float pitchMin = -30f, pitchMax = 70f;

    private float yaw = 0f;
    private float pitch = 10f;

    void Start()
    {
        Cursor.lockState = CursorLockMode.Locked;  // Oculta y bloquea el cursor
    }

    void Update()
    {
        yaw += Input.GetAxis("Mouse X") * mouseSensitivity;
        pitch -= Input.GetAxis("Mouse Y") * mouseSensitivity;
        pitch = Mathf.Clamp(pitch, pitchMin, pitchMax);
    }

    void LateUpdate()
    {
        if (!target) return;

        // Calcula la rotación de cámara
        Quaternion rotation = Quaternion.Euler(pitch, yaw, 0);
        Vector3 position = target.position - (rotation * Vector3.forward * distance) + offset;

        transform.position = position;
        transform.LookAt(target.position + Vector3.up * 2); // Mira un poco más arriba del pivote
    }
}

