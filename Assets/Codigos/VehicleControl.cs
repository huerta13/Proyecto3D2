using UnityEngine;

public class VehicleControl : MonoBehaviour
{
    public float velocidad = 15f;
    public float rotacion = 100f;
    private Rigidbody rb;

    [Header("Control de Conducción")]
    public bool puedeConducir = false; // 🔹 Solo se mueve si está en true

    void Start()
    {
        rb = GetComponent<Rigidbody>();
        if (rb == null)
        {
            rb = gameObject.AddComponent<Rigidbody>();
        }

        rb.constraints = RigidbodyConstraints.FreezeRotationX | RigidbodyConstraints.FreezeRotationZ;
        rb.centerOfMass = new Vector3(0, -0.5f, 0); // mejor estabilidad
    }

    void FixedUpdate()
    {
        if (!puedeConducir) return; // 🚫 No hacer nada si no está habilitado

        float move = Input.GetAxis("Vertical") * velocidad;
        float turn = Input.GetAxis("Horizontal") * rotacion * Time.fixedDeltaTime;

        // Movimiento con física
        Vector3 movimiento = transform.forward * move * Time.fixedDeltaTime;
        rb.MovePosition(rb.position + movimiento);
        rb.MoveRotation(rb.rotation * Quaternion.Euler(0, turn, 0));
    }

    // 🔹 Método público para activar/desactivar el control
    public void ActivarConduccion(bool estado)
    {
        puedeConducir = estado;
    }
}
