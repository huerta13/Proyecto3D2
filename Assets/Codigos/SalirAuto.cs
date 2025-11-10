using UnityEngine;

public class SalirAuto : MonoBehaviour
{
    public EntrarAuto entrarAuto;
    public GameObject camaraVehiculo;
    public GameObject jugador;
    public VehicleControl vehicleControl;

    void Start()
    {
        jugador = entrarAuto.jugador;
    }

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.C))
        {
            SalirVehiculo();
        }
    }

    public void SalirVehiculo()
    {
        // 🔹 Reactivar el jugador
        jugador.SetActive(true);

        // 🔹 Colocarlo al lado del vehículo (no dentro)
        jugador.transform.position = vehicleControl.transform.position + vehicleControl.transform.right * 2;

        // 🔹 Desactivar cámara del vehículo y control
        camaraVehiculo.SetActive(false);
        vehicleControl.ActivarConduccion(false); // <--- Desactiva el control
        vehicleControl.enabled = false;

        // 🔹 Reactivar el trigger de "EntrarAuto"
        entrarAuto.gameObject.SetActive(true);

        // 🔹 Desactivar este objeto
        gameObject.SetActive(false);
    }
}
