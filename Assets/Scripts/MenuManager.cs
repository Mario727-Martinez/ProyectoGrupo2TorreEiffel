using UnityEngine;

public class MenuManager : MonoBehaviour
{
    public GameObject menuPrincipal;
    public LucesTorre controlLuces;
    public PrimeraPersona controlJugador;

    private bool juegoIniciado = false;

    void Start()
    {
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;

        if (menuPrincipal != null)
        {
            menuPrincipal.SetActive(true);
            Debug.Log("Menú activado");
        }

        Time.timeScale = 0f;

        if (controlLuces != null)
        {
            controlLuces.enabled = false;
        }
    }

    public void ComenzarJuego()
    {
        if (juegoIniciado) return;
        juegoIniciado = true;

        Debug.Log("Comenzando juego...");

        if (menuPrincipal != null)
        {
            menuPrincipal.SetActive(false);
        }

        Time.timeScale = 1f;

        if (controlLuces != null)
        {
            controlLuces.enabled = true;
            controlLuces.MododDia();
        }

        if (controlJugador != null)
        {
            controlJugador.ActivarJuego();
        }
        else
        {
            Cursor.lockState = CursorLockMode.Locked;
            Cursor.visible = false;
        }

        Debug.Log("Experiencia iniciada");
    }

    public void SalirJuego()
    {
        Debug.Log("BOTÓN SALIR PRESIONADO");

#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#else
        Application.Quit();
#endif
    }
}