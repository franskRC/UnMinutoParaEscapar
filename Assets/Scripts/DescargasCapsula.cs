
using UnityEngine;
using System.Collections;

[RequireComponent(typeof(LineRenderer))]
public class DescargasCapsula : MonoBehaviour
{
    [Header("Dimensiones de la capsula")]
    public float ancho = 0.65f;
    public float alto = 1.4f;

    [Header("Configuracion del rayo")]
    public int segmentos = 8;
    public float grosor = 0.025f;
    public float irregularidad = 0.12f;

    [Header("Intervalos")]
    public float intervaloMinimo = 0.5f;
    public float intervaloMaximo = 2f;
    public float duracionDescarga = 0.12f;

    private LineRenderer linea;

    void Start()
    {
        linea = GetComponent<LineRenderer>();

        linea.useWorldSpace = false;
        linea.startWidth = grosor;
        linea.endWidth = grosor * 0.5f;

        linea.startColor = Color.white;
        linea.endColor = new Color(0.3f, 0.9f, 1f);

        linea.positionCount = Mathf.Max(2, segmentos);
        linea.sortingOrder = 5;
        linea.enabled = false;

        StartCoroutine(GenerarDescargas());
    }

    IEnumerator GenerarDescargas()
    {
        while (true)
        {
            yield return new WaitForSeconds(
                Random.Range(intervaloMinimo, intervaloMaximo));

            CrearRayo();
            linea.enabled = true;

            yield return new WaitForSeconds(duracionDescarga);

            linea.enabled = false;
        }
    }

    void CrearRayo()
    {
        Vector3 inicio = new Vector3(
            Random.Range(-ancho / 2f, ancho / 2f),
            alto / 2f, 0f);

        Vector3 fin = new Vector3(
            Random.Range(-ancho / 2f, ancho / 2f),
            -alto / 2f, 0f);

        for (int i = 0; i < linea.positionCount; i++)
        {
            float t = (float)i / (linea.positionCount - 1);

            Vector3 punto = Vector3.Lerp(inicio, fin, t);

            if (i > 0 && i < linea.positionCount - 1)
            {
                punto.x += Random.Range(
                    -irregularidad, irregularidad);
            }

            punto.x = Mathf.Clamp(
                punto.x, -ancho / 2f, ancho / 2f);

            linea.SetPosition(i, punto);
        }
    }
}
