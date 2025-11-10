using System.Collections;
using System.Collections.Generic;
using UnityEngine;

using UnityEngine.UI;
using TMPro;

public class LogicaObjetivosEsferas : MonoBehaviour
{
    public int numDeObjetivos;
    public TextMeshProUGUI textoMision;
    public GameObject botonDeMision;

    public LogicaPersonaje1 logicaPersonaje1;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        numDeObjetivos = GameObject.FindGameObjectsWithTag("objetivo").Length;
        textoMision.text = "Obten las esferas verdes" +
                           "\n Restantes: " + numDeObjetivos;
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    void OnTriggerEnter(Collider col)
    {
        if (col.gameObject.tag == "objetivo")
        {
            Destroy(col.transform.parent.gameObject);
            numDeObjetivos --;
            textoMision.text = "Obten las esferas verdes" +
                               "\n Restantes: " + numDeObjetivos;
            if (numDeObjetivos <= 0)
            {
                logicaPersonaje1.nivelPersonaje++;
                textoMision.text = "Completaste la mision";
                botonDeMision.SetActive(true);
            }
        }
    }
}
