
using UnityEngine;

public class LaserElectrico : MonoBehaviour
{
    [Header("Dimensiones del laser")]
    public float longitud = 1.5f;
    public bool horizontal = false;

    [Header("Descargas electricas")]
    public int cantidadRayos = 3;
    public int segmentos = 16;
    public float amplitud = 0.12f;
    public float grosor = 0.025f;
    public float frecuencia = 12f;

    public Color colorRayo =
        new Color(1f, 0.25f, 0.15f);

    private LineRenderer[] rayos;
    private Material material;
    private float siguienteCambio;

    void Start()
    {
        material = new Material(
            Shader.Find("Sprites/Default"));

        rayos = new LineRenderer[cantidadRayos];

        for (int i = 0; i < cantidadRayos; i++)
        {
            GameObject objeto = new GameObject(
                "Descarga_" + i);

            objeto.transform.SetParent(
                transform, false);

            LineRenderer linea =
                objeto.AddComponent<LineRenderer>();

            linea.material = material;
            linea.useWorldSpace = false;
            linea.positionCount = segmentos;
            linea.startWidth = grosor;
            linea.endWidth = grosor * 0.5f;
            linea.startColor = colorRayo;
            linea.endColor = colorRayo;
            linea.sortingOrder = 20;

            rayos[i] = linea;
        }

        GenerarDescargas();
    }

    void Update()
    {
        if (Time.time >= siguienteCambio)
        {
            GenerarDescargas();

            siguienteCambio = Time.time +
                1f / Mathf.Max(1f, frecuencia);
        }
    }

    void GenerarDescargas()
    {
        foreach (LineRenderer rayo in rayos)
        {
            for (int i = 0; i < segmentos; i++)
            {
                float t = i / (float)(segmentos - 1);

                float avance =
                    (t - 0.5f) * longitud;

                float desvio = Random.Range(
                    -amplitud, amplitud);

                desvio *= Mathf.Sin(t * Mathf.PI);

                Vector3 posicion = horizontal
                    ? new Vector3(avance, desvio, 0)
                    : new Vector3(desvio, avance, 0);

                rayo.SetPosition(i, posicion);
            }
        }
    }

    void OnDestroy()
    {
        if (material != null)
            Destroy(material);
    }
}

