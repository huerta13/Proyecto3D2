using System.Diagnostics;
using UnityEngine;
using UnityEngine.SceneManagement;

public class Menu : MonoBehaviour
{
    public void BotonStart()
    {
        SceneManager.LoadScene("SampleScene");
    }

    public void BotonQuit()
    {
        UnityEngine.Debug.Log("Quitamos la aplicación");
        Application.Quit();
    }
}
