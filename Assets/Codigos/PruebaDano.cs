using UnityEngine;

public class PruebaDano : MonoBehaviour
{

    public LogicaBarraVida logicaBarraVidaJugador;
    public LogicaBarraVida logicaBarraVidaNPC;

    public float dano = 0.0f;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        if (Input.GetMouseButtonDown(0))
        {
            logicaBarraVidaJugador.vidaActual -= dano;
            logicaBarraVidaNPC.vidaActual -= dano;
        }
    }
}
