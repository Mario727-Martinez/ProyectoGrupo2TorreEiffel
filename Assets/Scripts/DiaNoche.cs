using UnityEngine;

public class DiaNoche : MonoBehaviour
{
    public Light luzDia;
    public Light luzNoche;
    public Light[] lucesTorre;
    public GameObject torreObjeto;
    public GameObject sueloObjeto;

    private bool esNoche = false;
    private Renderer torreRenderer;
    private Renderer sueloRenderer;
    private Material torreMaterial;
    private Material sueloMaterial;

    void Start()
    {
        // Obtener los materiales
        if (torreObjeto != null)
        {
            torreRenderer = torreObjeto.GetComponent<Renderer>();
            if (torreRenderer != null)
                torreMaterial = torreRenderer.material;
        }

        if (sueloObjeto != null)
        {
            sueloRenderer = sueloObjeto.GetComponent<Renderer>();
            if (sueloRenderer != null)
                sueloMaterial = sueloRenderer.material;
        }

        // CONTAR CUANTAS LUCES HAY ASIGNADAS
        int lucesAsignadas = 0;
        foreach (Light luz in lucesTorre)
        {
            if (luz != null)
                lucesAsignadas++;
        }
        Debug.Log("Luces asignadas: " + lucesAsignadas + " de " + lucesTorre.Length);

        ModoDia();
    }

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.N))
        {
            esNoche = !esNoche;
            if (esNoche)
                ModoNoche();
            else
                ModoDia();
        }
    }

    void ModoDia()
    {
        Debug.Log("=== MODO DIA ===");

        // LUCES
        luzDia.intensity = 1.2f;
        luzNoche.intensity = 0f;

        // APAGAR LUCES DE LA TORRE
        int contador = 0;
        foreach (Light luz in lucesTorre)
        {
            if (luz != null)
            {
                luz.enabled = false;
                contador++;
                Debug.Log("Luz apagada: " + luz.name);
            }
            else
            {
                Debug.LogWarning("Hay una luz VACIA en el array");
            }
        }
        Debug.Log("Luces apagadas: " + contador);

        // COLORES
        if (torreMaterial != null)
        {
            torreMaterial.SetColor("_BaseColor", new Color(0.545f, 0.451f, 0.333f));
            Debug.Log("Torre: MARRON DIA");
        }

        if (sueloMaterial != null)
        {
            sueloMaterial.SetColor("_BaseColor", new Color(0.502f, 0.502f, 0.502f));
            Debug.Log("Suelo: GRIS CLARO DIA");
        }

        RenderSettings.fogColor = new Color(0.7f, 0.7f, 0.8f);
    }

    void ModoNoche()
    {
        Debug.Log("=== MODO NOCHE ===");

        // LUCES
        luzDia.intensity = 0.3f;
        luzNoche.intensity = 0.8f;

        // ENCENDER LUCES DE LA TORRE
        int contador = 0;
        foreach (Light luz in lucesTorre)
        {
            if (luz != null)
            {
                luz.enabled = true;
                luz.intensity = 3f;
                contador++;
                Debug.Log("Luz encendida: " + luz.name + " - Intensidad: " + luz.intensity);
            }
            else
            {
                Debug.LogWarning("Hay una luz VACIA en el array");
            }
        }
        Debug.Log("Luces encendidas: " + contador);

        // COLORES
        if (torreMaterial != null)
        {
            torreMaterial.SetColor("_BaseColor", new Color(0.302f, 0.251f, 0.184f));
            Debug.Log("Torre: MARRON OSCURO NOCHE");
        }

        if (sueloMaterial != null)
        {
            sueloMaterial.SetColor("_BaseColor", new Color(0.2f, 0.2f, 0.25f));
            Debug.Log("Suelo: GRIS OSCURO NOCHE");
        }

        RenderSettings.fogColor = new Color(0.1f, 0.1f, 0.2f);
    }
}