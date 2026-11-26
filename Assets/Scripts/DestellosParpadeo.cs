using UnityEngine;

public class DestellosParpadeo : MonoBehaviour
{
    public Light[] destellosBlancos; // Destello_1 a Destello_120
    public float velocidad = 13f;     // MUY RÁPIDO

    private float[] tiempos;
    private float[] intensidadesActuales;

    void Start()
    {
        int cantidad = destellosBlancos.Length;
        tiempos = new float[cantidad];
        intensidadesActuales = new float[cantidad];

        for (int i = 0; i < cantidad; i++)
        {
            tiempos[i] = Random.Range(0f, 500f); // Cada uno con su propio tiempo
            intensidadesActuales[i] = 0f;
        }
    }

    void Update()
    {
        for (int i = 0; i < destellosBlancos.Length; i++)
        {
            Light luz = destellosBlancos[i];
            if (luz != null && luz.enabled)
            {
                // Ruido Perlin para parpadeo caótico
                float ruido = Mathf.PerlinNoise(Time.time * velocidad + tiempos[i], 0);

                // Intensidad: 0 o 15 (BRUSCO, sin intermedio)
                float intensidad = 0f;

                // BRUSCO: o está encendido o apagado (sin suavizado)
                if (ruido > 0.6f)
                {
                    intensidad = Random.Range(8f, 18f); // Destello fuerte pero aleatorio
                }
                else
                {
                    intensidad = 0f; // Apagado
                }

                // APLICAR INTENSIDAD DIRECTA (SIN SUAVIZADO)
                luz.intensity = intensidad;
            }
        }
    }
}