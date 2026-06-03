using UnityEngine;
using UnityEngine.SceneManagement;

public class HudManager : MonoBehaviour
{
    public GameObject tienda;
    public GameObject botonTienda;
    public GameObject logros;
    public GameObject botonLogros;
    public GameObject pausaPanel;
    public GameObject[] logrosIndividuales;

    private void Start()
    {
        if (tienda != null)
            tienda.SetActive(false);

        if (logros != null)
            logros.SetActive(false);

        if (pausaPanel != null)
            pausaPanel.SetActive(false);
    }

    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.F))
        {
            AnalizarTienda();
        }
        else if (Input.GetKeyDown(KeyCode.Q))
        {
            AnalizarLogros();
        }
        else if (Input.GetKeyDown(KeyCode.Escape))
        {
            if (pausaPanel != null && !pausaPanel.activeInHierarchy)
            {
                Pausar();
            }
            else if (pausaPanel != null && pausaPanel.activeInHierarchy)
            {
                ReanudarPausa();
            }
        }
    }

    public void Pausar()
    {
        if (pausaPanel == null) return;
        if (SoundManager.Instance != null)
            SoundManager.Instance.Tienda();
        pausaPanel.SetActive(true);
        Time.timeScale = 0;
    }

    public void ReanudarPausa()
    {
        if (pausaPanel == null) return;
        pausaPanel.SetActive(false);
        Time.timeScale = 1;
    }

    public void IrAlMenuPrincipal()
    {
        Time.timeScale = 1;
        SceneManager.LoadScene(0);
    }

    private void AnalizarLogros()
    {
        if (logros == null) return;

        if (!logros.activeInHierarchy)
        {
            PausarLogros();
        }
        else if (logros.activeInHierarchy)
        {
            ReanudarLogros();
        }
    }

    public void PausarLogros()
    {
        if (logros == null) return;
        if (SoundManager.Instance != null)
            SoundManager.Instance.Tienda();
        logros.SetActive(true);
        Time.timeScale = 0;
    }

    public void ReanudarLogros()
    {
        if (logros == null) return;
        if (SoundManager.Instance != null)
            SoundManager.Instance.Tienda();
        logros.SetActive(false);
        Time.timeScale = 1;
    }

    private void AnalizarTienda()
    {
        if (tienda == null) return;

        if (!tienda.activeInHierarchy)
        {
            PausarTienda();
        }
        else if (tienda.activeInHierarchy)
        {
            ReanudarTienda();
        }
    }

    public void PausarTienda()
    {
        if (tienda == null) return;
        if (SoundManager.Instance != null)
            SoundManager.Instance.Tienda();
        tienda.SetActive(true);
        Time.timeScale = 0;
    }

    public void ReanudarTienda()
    {
        if (tienda == null) return;
        tienda.SetActive(false);
        Time.timeScale = 1;
        if (SoundManager.Instance != null)
            SoundManager.Instance.Tienda();
    }

    public void PausarYReanudarTienda()
    {
        if (tienda == null) return;
        if (SoundManager.Instance != null)
            SoundManager.Instance.Tienda();
        tienda.SetActive(!tienda.activeSelf);
        Time.timeScale = tienda.activeSelf ? 0 : 1;
    }

    public void PausarYReanudarLogros()
    {
        if (logros == null) return;
        if (SoundManager.Instance != null)
            SoundManager.Instance.Tienda();
        logros.SetActive(!logros.activeSelf);
        Time.timeScale = logros.activeSelf ? 0 : 1;
    }
}
