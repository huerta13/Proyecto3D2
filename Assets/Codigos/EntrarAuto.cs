using UnityEngine;

public class EntrarAuto : MonoBehaviour
{
    public GameObject camaraVehiculo;
    public GameObject jugador;
    public bool puedoEntrar;
    public VehicleControl vehicleControl;
    public GameObject salirVehiculo;

    void Update()
    {
        if (puedoEntrar && Input.GetKeyDown(KeyCode.C))
        {
            EntrarVehiculo();
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            jugador = other.gameObject;
            puedoEntrar = true;
        }
    }

    private void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            puedoEntrar = false;
        }
    }

    public void EntrarVehiculo()
    {
        // 🔹 Desactivar jugador y cámara del jugador
        jugador.SetActive(false);

        // 🔹 Activar cámara del vehículo y control
        camaraVehiculo.SetActive(true);
        vehicleControl.enabled = true;
        vehicleControl.ActivarConduccion(true); // <--- Activa el control del auto

        // 🔹 Mostrar el objeto que permitirá salir del vehículo
        salirVehiculo.SetActive(true);

        // 🔹 Desactivar este trigger para no volver a entrar accidentalmente
        gameObject.SetActive(false);
    }
}
