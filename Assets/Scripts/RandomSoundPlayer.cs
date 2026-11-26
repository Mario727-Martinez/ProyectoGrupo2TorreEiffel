using UnityEngine;

public class RandomSoundPlayer : MonoBehaviour
{
    public AudioClip[] sonidosParis;
    public float tiempoMin = 3f;
    public float tiempoMax = 10f;
    public float radio = 15f;
    public float volumen = 0.3f;
    public Transform jugador;

    private AudioSource fuenteAudio;
    private float siguienteTiempo;

    void Start()
    {
        fuenteAudio = gameObject.AddComponent<AudioSource>();
        fuenteAudio.spatialBlend = 1f;
        fuenteAudio.volume = volumen;
        fuenteAudio.rolloffMode = AudioRolloffMode.Linear;
        fuenteAudio.maxDistance = 30f;

        if (jugador == null)
        {
            GameObject objJugador = GameObject.Find("Jugador");
            if (objJugador == null)
                objJugador = GameObject.FindGameObjectWithTag("Player");

            if (objJugador != null)
                jugador = objJugador.transform;
        }

        ProgramarSiguiente();
    }

    void Update()
    {
        if (Time.time >= siguienteTiempo && sonidosParis != null && sonidosParis.Length > 0)
        {
            ReproducirSonido();
        }
    }

    void ReproducirSonido()
    {
        int indice = Random.Range(0, sonidosParis.Length);
        AudioClip clip = sonidosParis[indice];

        if (clip != null)
        {
            transform.position = ObtenerPosicionAleatoria();
            fuenteAudio.clip = clip;
            fuenteAudio.Play();
        }

        ProgramarSiguiente();
    }

    Vector3 ObtenerPosicionAleatoria()
    {
        if (jugador == null)
            return Vector3.zero;

        Vector3 posicionJugador = jugador.position;
        float angulo = Random.Range(0f, 360f) * Mathf.Deg2Rad;
        float distancia = Random.Range(5f, radio);

        float x = posicionJugador.x + Mathf.Cos(angulo) * distancia;
        float z = posicionJugador.z + Mathf.Sin(angulo) * distancia;

        return new Vector3(x, 1f, z);
    }

    void ProgramarSiguiente()
    {
        float tiempoEspera = Random.Range(tiempoMin, tiempoMax);
        siguienteTiempo = Time.time + tiempoEspera;
    }
}