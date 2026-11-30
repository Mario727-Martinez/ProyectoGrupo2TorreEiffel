using UnityEngine;
using UnityEngine.InputSystem;

/// <summary>
/// Reloj del día: controla la hora del juego y, con ella, el sol, la luna, el cielo,
/// la niebla, las luces de la torre y el faro giratorio.
///
///  - Hora configurable: se cambia con el panel (tecla T) o desde el Inspector.
///  - Ciclo automático: si se activa, el día avanza solo ("duracionDiaSegundos" por día completo).
///  - La tecla N salta de día a noche (y viceversa) con una transición suave.
///
/// Cómo funciona: la hora define la posición del sol en una trayectoria circular
/// (sale a las 6:00, culmina a las 12:00, se pone a las 18:00). La luz direccional del sol
/// se orienta según esa posición; como el cielo es procedural, cambia de color solo
/// (azul de día, naranja al atardecer, negro de noche). La luna va en el lado opuesto.
/// </summary>
public class RelojDelDia : MonoBehaviour
{
    [Header("Hora")]
    [Range(0f, 24f)] public float hora = 12f;
    [Tooltip("Si está activo, la hora avanza sola.")]
    public bool cicloAutomatico = false;
    [Tooltip("Segundos reales que dura un día completo de 24 horas.")]
    [Min(10f)] public float duracionDiaSegundos = 120f;
    [Tooltip("Horas de juego por segundo real en los saltos de la tecla N y de los botones.")]
    public float velocidadTransicion = 6f;

    [Header("Luces (se enlazan solas si se dejan vacías)")]
    public Light sol;
    public Light luna;
    public LucesTorre luces;
    public FaroGiratorio faro;

    [Header("Cielo y luz")]
    [Tooltip("Qué tan inclinada va la trayectoria del sol. 0 = pasa sobre la cabeza; mayor = más bajo.")]
    [Range(0f, 80f)] public float inclinacionTrayectoria = 35f;
    public float intensidadSol = 1.5f;
    public float intensidadLuna = 1.5f;
    public Color colorSolHorizonte = new Color(1f, 0.55f, 0.25f);
    public Color colorSolAlto = new Color(1f, 0.96f, 0.9f);
    public Color nieblaDia = new Color(0.7f, 0.7f, 0.8f);
    public Color nieblaNoche = new Color(0.1f, 0.1f, 0.2f);

    [Header("Interfaz")]
    public Key teclaPanel = Key.T;

    private bool panelAbierto = false;
    private bool enTransicion = false;
    private float horaDestino;
    private float horaAmbiente = -1f;
    private float temporizadorAmbiente = 0f;

    private GUIStyle estiloCaja, estiloReloj, estiloPista, estiloTitulo, estiloTexto;
    private GUIStyle estiloBoton, estiloSlider, estiloThumb;

    /// <summary>Hora en formato HH:MM.</summary>
    public string HoraTexto
    {
        get
        {
            int minutos = Mathf.FloorToInt(hora * 60f) % 1440;
            return (minutos / 60).ToString("00") + ":" + (minutos % 60).ToString("00");
        }
    }

    // ------------------------------------------------------------------
    // Inicio
    // ------------------------------------------------------------------
    void Start()
    {
        if (luces == null) luces = FindFirstObjectByType<LucesTorre>();
        if (faro == null) faro = FindFirstObjectByType<FaroGiratorio>();

        if (sol == null && luces != null) sol = luces.luzDia;
        if (luna == null && luces != null) luna = luces.luzNoche;
        if (sol == null)
        {
            GameObject objetoSol = GameObject.Find("Luz_Dia");
            if (objetoSol != null) sol = objetoSol.GetComponent<Light>();
        }
        if (luna == null)
        {
            GameObject objetoLuna = GameObject.Find("Luz_Noche");
            if (objetoLuna != null) luna = objetoLuna.GetComponent<Light>();
        }

        // El cielo procedural debe seguir al sol, no a la luna.
        if (sol != null) RenderSettings.sun = sol;

        horaDestino = hora;
    }

    // ------------------------------------------------------------------
    // Cada cuadro
    // ------------------------------------------------------------------
    void Update()
    {
        // Abrir o cerrar el panel (solo mientras se juega, no en los menús).
        if (Keyboard.current != null && Time.timeScale > 0f && Keyboard.current[teclaPanel].wasPressedThisFrame)
        {
            if (panelAbierto) CerrarPanel(); else AbrirPanel();
        }

        if (panelAbierto && Time.timeScale <= 0f) CerrarPanel();   // se abrió el menú de pausa

        if (panelAbierto && Time.timeScale > 0f && Cursor.lockState != CursorLockMode.None)
        {
            Cursor.lockState = CursorLockMode.None;
            Cursor.visible = true;
        }

        // Avance de la hora.
        if (enTransicion)
        {
            float diferencia = Mathf.DeltaAngle(hora * 15f, horaDestino * 15f) / 15f;   // horas, por el camino corto
            float paso = velocidadTransicion * Time.deltaTime;
            if (Mathf.Abs(diferencia) <= paso)
            {
                hora = horaDestino;
                enTransicion = false;
            }
            else
            {
                hora = Mathf.Repeat(hora + Mathf.Sign(diferencia) * paso, 24f);
            }
        }
        else if (cicloAutomatico)
        {
            hora = Mathf.Repeat(hora + Time.deltaTime * 24f / duracionDiaSegundos, 24f);
        }
    }

    // LateUpdate para que estos valores pisen a los que fija LucesTorre en un cuadro.
    void LateUpdate()
    {
        AplicarHora();
    }

    // ------------------------------------------------------------------
    // Efecto de la hora sobre la escena
    // ------------------------------------------------------------------
    /// <summary>Dirección hacia el sol para una hora dada (vector unitario).</summary>
    private Vector3 DireccionHaciaSol(float horaDelDia)
    {
        float theta = (horaDelDia - 6f) / 24f * 2f * Mathf.PI;     // 0 = amanecer, PI/2 = mediodía
        float fi = inclinacionTrayectoria * Mathf.Deg2Rad;
        // El sol sale por +X, culmina hacia -Z (queda detrás del jugador al inicio) y se pone por -X.
        return new Vector3(
            Mathf.Cos(theta),
            Mathf.Sin(theta) * Mathf.Cos(fi),
            -Mathf.Sin(theta) * Mathf.Sin(fi)).normalized;
    }

    private void AplicarHora()
    {
        Vector3 haciaSol = DireccionHaciaSol(hora);
        float altura = haciaSol.y;   // -1 (bajo el suelo) a 1 (en el cenit)

        // 0 = noche cerrada, 1 = día pleno; suave alrededor del amanecer y el atardecer.
        float dia = Mathf.SmoothStep(0f, 1f, Mathf.InverseLerp(-0.05f, 0.25f, altura));

        if (sol != null)
        {
            sol.transform.rotation = Quaternion.LookRotation(-haciaSol);
            sol.intensity = intensidadSol * dia;
            sol.color = Color.Lerp(colorSolHorizonte, colorSolAlto, Mathf.InverseLerp(0f, 0.45f, altura));
        }

        if (luna != null)
        {
            luna.transform.rotation = Quaternion.LookRotation(haciaSol);
            luna.intensity = intensidadLuna * (1f - dia);
        }

        RenderSettings.fogColor = Color.Lerp(nieblaNoche, nieblaDia, dia);

        // Luces de la torre: se encienden cuando el sol ya se puso.
        bool noche = altura < 0.02f;
        if (luces != null && luces.EsNoche != noche)
        {
            if (noche) luces.MododNoche(); else luces.MododDia();
        }

        // El faro se enciende de forma gradual al caer la noche.
        if (faro != null) faro.SetNivel(Mathf.InverseLerp(0.05f, -0.1f, altura));

        // La luz ambiental del cielo hay que recalcularla cuando el sol se mueve.
        temporizadorAmbiente += Time.unscaledDeltaTime;
        if (temporizadorAmbiente >= 0.5f && !Mathf.Approximately(hora, horaAmbiente))
        {
            DynamicGI.UpdateEnvironment();
            horaAmbiente = hora;
            temporizadorAmbiente = 0f;
        }
    }

    // ------------------------------------------------------------------
    // Control desde otros scripts y desde el panel
    // ------------------------------------------------------------------
    /// <summary>Va a la hora indicada con una transición suave.</summary>
    public void IrAHora(float horaNueva)
    {
        horaDestino = Mathf.Repeat(horaNueva, 24f);
        enTransicion = true;
    }

    /// <summary>Si es de día va a medianoche; si es de noche, a mediodía. Lo usa la tecla N.</summary>
    public void AlternarDiaNoche()
    {
        bool esNoche = DireccionHaciaSol(hora).y < 0.02f;
        IrAHora(esNoche ? 12f : 0f);
    }

    private void AbrirPanel()
    {
        panelAbierto = true;
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
    }

    private void CerrarPanel()
    {
        panelAbierto = false;
        if (Time.timeScale > 0f)
        {
            Cursor.lockState = CursorLockMode.Locked;
            Cursor.visible = false;
        }
    }

    // ------------------------------------------------------------------
    // Interfaz (IMGUI): reloj siempre visible y panel de configuración
    // ------------------------------------------------------------------
    private void CrearEstilos()
    {
        estiloCaja = new GUIStyle(GUI.skin.box);
        estiloCaja.padding = new RectOffset(16, 16, 12, 12);

        estiloReloj = new GUIStyle(GUI.skin.label);
        estiloReloj.fontSize = 34;
        estiloReloj.fontStyle = FontStyle.Bold;
        estiloReloj.alignment = TextAnchor.MiddleLeft;
        estiloReloj.normal.textColor = Color.white;

        estiloPista = new GUIStyle(GUI.skin.label);
        estiloPista.fontSize = 20;
        estiloPista.normal.textColor = new Color(1f, 1f, 1f, 0.85f);

        estiloTitulo = new GUIStyle(GUI.skin.label);
        estiloTitulo.fontSize = 30;
        estiloTitulo.fontStyle = FontStyle.Bold;
        estiloTitulo.normal.textColor = Color.white;

        estiloTexto = new GUIStyle(GUI.skin.label);
        estiloTexto.fontSize = 24;
        estiloTexto.normal.textColor = Color.white;

        estiloBoton = new GUIStyle(GUI.skin.button);
        estiloBoton.fontSize = 22;
        estiloBoton.fixedHeight = 52;

        estiloSlider = new GUIStyle(GUI.skin.horizontalSlider);
        estiloSlider.fixedHeight = 24;

        estiloThumb = new GUIStyle(GUI.skin.horizontalSliderThumb);
        estiloThumb.fixedWidth = 30;
        estiloThumb.fixedHeight = 30;
    }

    void OnGUI()
    {
        if (Time.timeScale <= 0f) return;      // no se dibuja sobre el menú principal ni la pausa
        if (estiloCaja == null) CrearEstilos();

        // Todo se diseña para 1080 píxeles de alto y se escala a la resolución real.
        float escala = Screen.height / 1080f;
        GUI.matrix = Matrix4x4.Scale(new Vector3(escala, escala, 1f));

        GUI.Box(new Rect(20, 20, 300, 64), GUIContent.none, estiloCaja);
        GUI.Label(new Rect(36, 20, 280, 64), "Hora  " + HoraTexto, estiloReloj);
        if (!panelAbierto)
        {
            GUI.Label(new Rect(24, 88, 420, 30), "[T] Configurar hora", estiloPista);
            return;
        }

        GUILayout.BeginArea(new Rect(20, 100, 600, 430), estiloCaja);

        GUILayout.Label("Configurar hora", estiloTitulo);
        GUILayout.Space(6);
        GUILayout.Label("Hora del día: " + HoraTexto, estiloTexto);

        float nuevaHora = GUILayout.HorizontalSlider(hora, 0f, 23.99f, estiloSlider, estiloThumb, GUILayout.Height(34));
        if (!Mathf.Approximately(nuevaHora, hora))
        {
            hora = nuevaHora;       // al arrastrar el control, el cambio es inmediato
            enTransicion = false;
        }

        GUILayout.Space(10);
        GUILayout.BeginHorizontal();
        if (GUILayout.Button("Amanecer\n06:00", estiloBoton)) IrAHora(6f);
        if (GUILayout.Button("Mediodía\n12:00", estiloBoton)) IrAHora(12f);
        if (GUILayout.Button("Atardecer\n18:00", estiloBoton)) IrAHora(18f);
        if (GUILayout.Button("Medianoche\n00:00", estiloBoton)) IrAHora(0f);
        GUILayout.EndHorizontal();

        GUILayout.Space(14);
        string textoCiclo = cicloAutomatico ? "Ciclo automático: ACTIVADO" : "Ciclo automático: DESACTIVADO";
        if (GUILayout.Button(textoCiclo, estiloBoton)) cicloAutomatico = !cicloAutomatico;

        GUILayout.Space(10);
        GUILayout.Label("Duración de un día: " + Mathf.RoundToInt(duracionDiaSegundos) + " s", estiloTexto);
        duracionDiaSegundos = GUILayout.HorizontalSlider(duracionDiaSegundos, 10f, 600f, estiloSlider, estiloThumb, GUILayout.Height(34));

        GUILayout.EndArea();
    }
}
