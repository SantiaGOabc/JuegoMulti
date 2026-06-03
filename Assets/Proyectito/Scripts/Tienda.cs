using UnityEngine;
using UnityEngine.SceneManagement;

public class Tienda : MonoBehaviour
{
    public GameObject tienda;

    private void Start()
    {
        if (tienda != null)
            tienda.SetActive(false);
    }

    public void Reanudar()
    {
        if (tienda == null) return;
        tienda.SetActive(false);
        Time.timeScale = 1;
    }

    public void IrAlMenuPrincipal()
    {
        Time.timeScale = 1;
        SceneManager.LoadScene(0);
    }

    public void SalirDelJuego()
    {
        Application.Quit();
    }
}
