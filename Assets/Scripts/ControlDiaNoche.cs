using UnityEngine;
using UnityEngine.InputSystem;

public class LucesTorre : MonoBehaviour
{
    public Light luzDia;
    public Light luzNoche;

    public Light[] lucesAmarillas;
    public Light[] lucesAmarillas2;
    public Light[] destellosBlancos;

    private bool esNoche = false;
    private RelojDelDia reloj;

    // Permite que el reloj del día (RelojDelDia) consulte si las luces están en modo noche.
    public bool EsNoche
    {
        get { return esNoche; }
    }

    void Start()
    {
        reloj = FindFirstObjectByType<RelojDelDia>();
        ModoDia();
    }

    void Update()
    {
        if (Keyboard.current != null && Keyboard.current.nKey.wasPressedThisFrame)
        {
            // Con reloj: la tecla N lleva la hora a mediodía o medianoche con transición suave.
            if (reloj != null)
            {
                reloj.AlternarDiaNoche();
            }
            else if (esNoche) ModoDia();
            else ModoNoche();
        }
    }

    void ModoDia()
    {
        esNoche = false;

        if (luzDia != null) luzDia.intensity = 1.5f;
        if (luzNoche != null) luzNoche.intensity = 0f;

        ConfigurarGrupoLuces(lucesAmarillas, false, 0f);
        ConfigurarGrupoLuces(lucesAmarillas2, false, 0f);
        ConfigurarGrupoLuces(destellosBlancos, false, -1f);

        RenderSettings.fogColor = new Color(0.7f, 0.7f, 0.8f);
        Debug.Log("MODO DÍA");
    }

    void ModoNoche()
    {
        esNoche = true;

        if (luzDia != null) luzDia.intensity = 0f;
        if (luzNoche != null) luzNoche.intensity = 1.5f;

        int contadorAmarillas = ConfigurarGrupoLuces(lucesAmarillas, true, 250f);
        int contadorAmarillas2 = ConfigurarGrupoLuces(lucesAmarillas2, true, 2f);
        int contadorDestellos = ConfigurarGrupoLuces(destellosBlancos, true, -1f);

        Debug.Log($"Amarillas: {contadorAmarillas} | Amarillas2: {contadorAmarillas2} | Destellos: {contadorDestellos}");

        RenderSettings.fogColor = new Color(0.1f, 0.1f, 0.2f);
        Debug.Log("MODO NOCHE");
    }

    private int ConfigurarGrupoLuces(Light[] grupoLuces, bool encender, float intensidad)
    {
        if (grupoLuces == null) return 0;

        int contador = 0;
        foreach (Light luz in grupoLuces)
        {
            if (luz != null)
            {
                luz.enabled = encender;
                if (encender && intensidad >= 0f)
                {
                    luz.intensity = intensidad;
                }
                contador++;
            }
        }
        return contador;
    }

    public void MododDia()
    {
        ModoDia();
    }

    public void MododNoche()
    {
        ModoNoche();
    }
}