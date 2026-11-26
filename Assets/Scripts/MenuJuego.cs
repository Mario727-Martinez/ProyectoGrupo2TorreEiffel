using UnityEngine;
using UnityEngine.InputSystem;

public class MenuJuego : MonoBehaviour
{
    public GameObject panelMenu;
    public GameObject panelInstrucciones;
    public GameObject botonMenu;
    public GameObject botonCerrarMenu;

    private bool menuAbierto = false;
    private bool instruccionesAbiertas = false;

    void Start()
    {
        if (panelMenu != null) panelMenu.SetActive(false);
        if (panelInstrucciones != null) panelInstrucciones.SetActive(false);
    }

    void Update()
    {
        if (Keyboard.current != null && Keyboard.current.escapeKey.wasPressedThisFrame)
        {
            if (instruccionesAbiertas)
            {
                CerrarInstrucciones();
            }
            else
            {
                AbrirCerrarMenu();
            }
        }
    }

    public void AbrirCerrarMenu()
    {
        menuAbierto = !menuAbierto;
        if (panelMenu != null) panelMenu.SetActive(menuAbierto);

        if (!menuAbierto)
        {
            CerrarInstrucciones();
            Time.timeScale = 1f;
            Cursor.lockState = CursorLockMode.Locked;
            Cursor.visible = false;
            Debug.Log("Menú cerrado - Juego reanudado");
        }
        else
        {
            Time.timeScale = 0f;
            Cursor.lockState = CursorLockMode.None;
            Cursor.visible = true;
            Debug.Log("Menú abierto - Juego pausado");
        }
    }

    public void AbrirInstrucciones()
    {
        if (panelInstrucciones != null) panelInstrucciones.SetActive(true);
        instruccionesAbiertas = true;

        if (botonCerrarMenu != null)
        {
            botonCerrarMenu.SetActive(false);
        }

        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
        Debug.Log("Instrucciones abiertas");
    }

    public void CerrarInstrucciones()
    {
        if (panelInstrucciones != null) panelInstrucciones.SetActive(false);
        instruccionesAbiertas = false;

        if (botonCerrarMenu != null)
        {
            botonCerrarMenu.SetActive(true);
        }

        Debug.Log("Instrucciones cerradas");
    }

    public void CerrarMenu()
    {
        if (menuAbierto)
        {
            AbrirCerrarMenu();
        }
    }

    public void SalirJuego()
    {
        Debug.Log("Saliendo del juego...");

#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#else
        Application.Quit();
#endif
    }
}