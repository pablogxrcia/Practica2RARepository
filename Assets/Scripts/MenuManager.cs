using UnityEngine;
using UnityEngine.SceneManagement;

public class MenuManager : MonoBehaviour
{
    
    public void PlayGame()
    {
        SceneManager.LoadScene(1);
    }
    public void QuitGame()
    {
        Debug.Log(" Pablo: salir del juego");
        Application.Quit();
    }
    public void LoadExplicacion()
    {
        Debug.Log(" Pablo Entra explicacion");
        SceneManager.LoadScene(2);  
    }
    public void CargaMenu()
    {
        Debug.Log(" Pablo Entra menu");
        SceneManager.LoadScene(0);
    }
    public void volverMenu()
    {
        SceneManager.LoadScene(0);
    }
    public void VolverJugar()
    {
        Debug.Log(" Pablo: volver a jugar");
        SceneManager.LoadScene(1);
    }
}
