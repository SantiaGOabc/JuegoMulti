using UnityEngine;
using UnityEngine.SceneManagement;

public class MainMenu : MonoBehaviour
{
    Transition trans;

    public GameObject panel;
    public GameObject fondo;
    public GameObject[] botones;
    public GameObject[] botonesNivel;
    public GameObject[] botonesSeleccionNivel;

    private int nivelSeleccionado = 1;
    private bool desdeNiveles = false;

    private void Start()
    {
        trans = panel.GetComponent<Transition>();

        Primera();
    }

    private void Primera()
    {
        SoundManager.Instance.Menu();
        fondo.SetActive(true);

        if (botones.Length > 0 && botones[0].transform.parent != null)
            botones[0].transform.parent.gameObject.SetActive(true);

        foreach (GameObject btn in botones)
            btn.SetActive(true);

        foreach (GameObject btn in botonesNivel)
            btn.SetActive(false);

        if (botonesSeleccionNivel.Length > 0 && botonesSeleccionNivel[0].transform.parent != null)
            botonesSeleccionNivel[0].transform.parent.gameObject.SetActive(false);

        foreach (GameObject btn in botonesSeleccionNivel)
            btn.SetActive(false);
    }

    public void Jugar()
    {
        SoundManager.Instance.MouseHover();
        desdeNiveles = false;
        nivelSeleccionado = 1;

        foreach (GameObject btn in botones)
            btn.SetActive(false);

        if (botonesNivel.Length > 0 && botonesNivel[0].transform.parent != null)
            botonesNivel[0].transform.parent.gameObject.SetActive(true);

        foreach (GameObject btn in botonesNivel)
            btn.SetActive(true);
    }

    public void AbrirNiveles()
    {
        SoundManager.Instance.MouseHover();

        foreach (GameObject btn in botones)
            btn.SetActive(false);

        if (botonesSeleccionNivel.Length > 0 && botonesSeleccionNivel[0].transform.parent != null)
            botonesSeleccionNivel[0].transform.parent.gameObject.SetActive(true);

        foreach (GameObject btn in botonesSeleccionNivel)
            btn.SetActive(true);
    }

    public void SeleccionarTutorial()
    {
        nivelSeleccionado = 1;
        desdeNiveles = true;
        MostrarDificultad();
    }

    public void SeleccionarNivel1()
    {
        nivelSeleccionado = 2;
        desdeNiveles = true;
        MostrarDificultad();
    }

    public void SeleccionarNivel2()
    {
        nivelSeleccionado = 3;
        desdeNiveles = true;
        MostrarDificultad();
    }

    public void SeleccionarNivel3()
    {
        nivelSeleccionado = 4;
        desdeNiveles = true;
        MostrarDificultad();
    }

    public void SeleccionarJefe()
    {
        nivelSeleccionado = 5;
        desdeNiveles = true;
        MostrarDificultad();
    }

    private void MostrarDificultad()
    {
        SoundManager.Instance.MouseHover();

        foreach (GameObject btn in botonesSeleccionNivel)
            btn.SetActive(false);

        if (botonesSeleccionNivel.Length > 0 && botonesSeleccionNivel[0].transform.parent != null)
            botonesSeleccionNivel[0].transform.parent.gameObject.SetActive(false);

        if (botonesNivel.Length > 0 && botonesNivel[0].transform.parent != null)
            botonesNivel[0].transform.parent.gameObject.SetActive(true);

        foreach (GameObject btn in botonesNivel)
            btn.SetActive(true);
    }

    public void Facil()
    {
        ModoJuego.Instance.vidaPersonaje = 5;
        ModoJuego.Instance.AtaqueEnemigos = 1;
        ModoJuego.Instance.espada = 2;
        ModoJuego.Instance.martillo = 3;
        panel.SetActive(true);
        trans.Transicion();
        SoundManager.Instance.MouseHover();
        Invoke("CargarNivel", 1);
    }

    public void Normal()
    {
        ModoJuego.Instance.vidaPersonaje = 3;
        ModoJuego.Instance.AtaqueEnemigos = 1;
        ModoJuego.Instance.espada = 1;
        ModoJuego.Instance.martillo = 2;
        panel.SetActive(true);
        trans.Transicion();
        SoundManager.Instance.MouseHover();
        Invoke("CargarNivel", 1);
    }

    public void Dificil()
    {
        ModoJuego.Instance.vidaPersonaje = 1;
        ModoJuego.Instance.AtaqueEnemigos = 1;
        ModoJuego.Instance.espada = 1;
        ModoJuego.Instance.martillo = 2;
        panel.SetActive(true);
        trans.Transicion();
        SoundManager.Instance.MouseHover();
        Invoke("CargarNivel", 1);
    }

    private void CargarNivel()
    {
        SceneManager.LoadScene(nivelSeleccionado);
    }

    public void Volver()
    {
        SoundManager.Instance.MouseHover();

        foreach (GameObject btn in botonesNivel)
            btn.SetActive(false);

        if (desdeNiveles)
        {
            if (botonesSeleccionNivel.Length > 0 && botonesSeleccionNivel[0].transform.parent != null)
                botonesSeleccionNivel[0].transform.parent.gameObject.SetActive(true);

            foreach (GameObject btn in botonesSeleccionNivel)
                btn.SetActive(true);
        }
        else
        {
            if (botones.Length > 0 && botones[0].transform.parent != null)
                botones[0].transform.parent.gameObject.SetActive(true);

            foreach (GameObject btn in botones)
                btn.SetActive(true);
        }
    }

    public void VolverDeNiveles()
    {
        SoundManager.Instance.MouseHover();

        foreach (GameObject btn in botonesSeleccionNivel)
            btn.SetActive(false);

        if (botonesSeleccionNivel.Length > 0 && botonesSeleccionNivel[0].transform.parent != null)
            botonesSeleccionNivel[0].transform.parent.gameObject.SetActive(false);

        if (botones.Length > 0 && botones[0].transform.parent != null)
            botones[0].transform.parent.gameObject.SetActive(true);

        foreach (GameObject btn in botones)
            btn.SetActive(true);
    }

    public void Salir()
    {
        Application.Quit();
    }
}
