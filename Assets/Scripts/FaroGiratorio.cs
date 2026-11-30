using UnityEngine;
using UnityEngine.Rendering;

/// <summary>
/// Faro giratorio de la cima de la Torre Eiffel.
///
/// Al iniciar el juego construye, como hijos de este objeto, un pivote que gira
/// sobre el eje vertical. Del pivote salen varios haces; cada haz tiene:
///   1) una luz tipo Spot, que ilumina de verdad la torre, los árboles y el suelo, y
///   2) un cono de luz semitransparente (aditivo), que es el rayo que se ve en el aire.
///
/// El valor "nivel" (0 a 1) controla qué tan encendido está el faro. Lo maneja
/// RelojDelDia: 0 de día (apagado) y 1 de noche (encendido). Si no existe el reloj,
/// el faro queda siempre encendido (nivel = 1).
/// </summary>
public class FaroGiratorio : MonoBehaviour
{
    [Header("Giro")]
    [Tooltip("Segundos que tarda el faro en dar una vuelta completa.")]
    public float segundosPorVuelta = 8f;

    [Header("Haces de luz")]
    [Range(1, 4)] public int cantidadHaces = 2;
    [Tooltip("Largo del rayo visible, en metros.")]
    public float longitudHaz = 140f;
    [Tooltip("Radio del rayo junto al faro.")]
    public float radioInicial = 0.15f;
    [Tooltip("Radio del rayo en el extremo lejano.")]
    public float radioFinal = 12f;
    [Tooltip("Grados que el haz apunta por debajo del horizonte (para que barra el parque).")]
    public float inclinacion = 8f;
    public Color colorHaz = new Color(1f, 0.95f, 0.8f);
    [Tooltip("Brillo del rayo visible. Súbelo si no se nota, bájalo si deslumbra.")]
    public float brilloHaz = 0.35f;
    [Tooltip("Material aditivo del rayo. Lo crea el menú Eiffel > Agregar faro giratorio y reloj.")]
    public Material materialHaz;

    [Header("Luz proyectada")]
    [Tooltip("Intensidad de la luz Spot. En URP la luz cae con el cuadrado de la distancia, por eso es alta.")]
    public float intensidadLuz = 15000f;
    public float rangoLuz = 150f;
    public float anguloLuz = 24f;

    [Header("Estado")]
    [Range(0f, 1f)] public float nivel = 1f;

    private Transform pivote;
    private Light[] luces;
    private MeshRenderer[] visuales;
    private MaterialPropertyBlock bloque;
    private float nivelAplicado = -1f;
    private static readonly int IdColorBase = Shader.PropertyToID("_BaseColor");

    void Awake()
    {
        Construir();
    }

    void Update()
    {
        if (pivote != null)
        {
            float gradosPorSegundo = 360f / Mathf.Max(0.1f, segundosPorVuelta);
            pivote.Rotate(0f, gradosPorSegundo * Time.deltaTime, 0f, Space.Self);
        }

        AplicarNivel(false);
    }

    /// <summary>Cambia qué tan encendido está el faro (0 apagado, 1 encendido).</summary>
    public void SetNivel(float valor)
    {
        nivel = Mathf.Clamp01(valor);
    }

    // ------------------------------------------------------------------
    // Construcción del faro
    // ------------------------------------------------------------------
    private void Construir()
    {
        pivote = new GameObject("Pivote").transform;
        pivote.SetParent(transform, false);

        luces = new Light[cantidadHaces];
        visuales = new MeshRenderer[cantidadHaces];
        bloque = new MaterialPropertyBlock();

        Material material = materialHaz != null ? materialHaz : CrearMaterialDeRespaldo();
        Mesh cono = CrearCono(longitudHaz, radioInicial, radioFinal, 24);

        for (int i = 0; i < cantidadHaces; i++)
        {
            GameObject haz = new GameObject("Haz_" + i);
            haz.transform.SetParent(pivote, false);

            // Primero se inclina hacia abajo (eje X) y luego se reparte en giro (eje Y).
            haz.transform.localRotation = Quaternion.Euler(inclinacion, i * 360f / cantidadHaces, 0f);

            Light luz = haz.AddComponent<Light>();
            luz.type = LightType.Spot;
            luz.color = colorHaz;
            luz.range = rangoLuz;
            luz.spotAngle = anguloLuz;
            luz.innerSpotAngle = anguloLuz * 0.5f;
            luz.shadows = LightShadows.None;
            luces[i] = luz;

            if (material != null)
            {
                haz.AddComponent<MeshFilter>().sharedMesh = cono;
                MeshRenderer visual = haz.AddComponent<MeshRenderer>();
                visual.sharedMaterial = material;
                visual.shadowCastingMode = ShadowCastingMode.Off;
                visual.receiveShadows = false;
                visuales[i] = visual;
            }
        }

        AplicarNivel(true);
    }

    private void AplicarNivel(bool forzar)
    {
        float n = Mathf.Clamp01(nivel);
        if (!forzar && Mathf.Approximately(n, nivelAplicado)) return;
        nivelAplicado = n;

        bool activo = n > 0.01f;
        float k = brilloHaz * n;
        Color colorFinal = new Color(colorHaz.r * k, colorHaz.g * k, colorHaz.b * k, 1f);

        for (int i = 0; i < cantidadHaces; i++)
        {
            if (luces[i] != null)
            {
                luces[i].enabled = activo;
                luces[i].intensity = intensidadLuz * n;
            }

            if (visuales[i] != null)
            {
                visuales[i].enabled = activo;
                visuales[i].GetPropertyBlock(bloque);
                bloque.SetColor(IdColorBase, colorFinal);
                visuales[i].SetPropertyBlock(bloque);
            }
        }
    }

    /// <summary>
    /// Cono abierto: un anillo pequeño junto al faro y uno grande en el extremo, unidos por triángulos.
    /// El eje del cono es +Z (la dirección hacia la que apunta la luz Spot).
    /// </summary>
    private static Mesh CrearCono(float largo, float radio0, float radio1, int segmentos)
    {
        Vector3[] vertices = new Vector3[segmentos * 2];
        int[] triangulos = new int[segmentos * 6];

        for (int i = 0; i < segmentos; i++)
        {
            float angulo = i * Mathf.PI * 2f / segmentos;
            float c = Mathf.Cos(angulo);
            float s = Mathf.Sin(angulo);
            vertices[i] = new Vector3(c * radio0, s * radio0, 0f);
            vertices[segmentos + i] = new Vector3(c * radio1, s * radio1, largo);
        }

        for (int i = 0; i < segmentos; i++)
        {
            int j = (i + 1) % segmentos;
            int k = i * 6;
            triangulos[k] = i;
            triangulos[k + 1] = segmentos + i;
            triangulos[k + 2] = j;
            triangulos[k + 3] = j;
            triangulos[k + 4] = segmentos + i;
            triangulos[k + 5] = segmentos + j;
        }

        Mesh malla = new Mesh();
        malla.name = "HazCono";
        malla.vertices = vertices;
        malla.triangles = triangulos;
        malla.RecalculateBounds();
        return malla;
    }

    /// <summary>
    /// Solo se usa si no se asignó un material (por ejemplo, si no se corrió el menú de configuración).
    /// Crea un material URP Unlit transparente y aditivo.
    /// </summary>
    private Material CrearMaterialDeRespaldo()
    {
        Shader shader = Shader.Find("Universal Render Pipeline/Unlit");
        if (shader == null)
        {
            Debug.LogWarning("FaroGiratorio: no se encontró el shader URP Unlit; el faro solo tendrá luz, sin rayo visible.");
            return null;
        }

        Material material = new Material(shader);
        material.SetFloat("_Surface", 1f);     // 1 = transparente
        material.SetFloat("_Blend", 2f);       // 2 = aditivo
        material.SetFloat("_SrcBlend", 5f);    // SrcAlpha
        material.SetFloat("_DstBlend", 1f);    // One
        material.SetFloat("_ZWrite", 0f);
        material.SetFloat("_Cull", 0f);        // se ve por ambos lados
        material.EnableKeyword("_SURFACE_TYPE_TRANSPARENT");
        material.SetOverrideTag("RenderType", "Transparent");
        material.renderQueue = 3000;
        return material;
    }

    // Dibuja los haces en la vista Scene al seleccionar el objeto, para poder ubicarlo.
    void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(transform.position, 1f);
        for (int i = 0; i < cantidadHaces; i++)
        {
            Quaternion giro = transform.rotation * Quaternion.Euler(inclinacion, i * 360f / cantidadHaces, 0f);
            Gizmos.DrawRay(transform.position, giro * Vector3.forward * longitudHaz);
        }
    }
}
