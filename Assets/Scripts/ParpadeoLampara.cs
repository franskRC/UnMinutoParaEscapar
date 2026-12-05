
using UnityEngine;
using UnityEngine.Rendering.Universal;
using System.Collections;

[RequireComponent(typeof(Light2D))]
public class ParpadeoLampara : MonoBehaviour
{
    public float intensidadMinima = 0.7f;
    public float intensidadMaxima = 2.2f;

    public float intervaloMinimo = 0.05f;
    public float intervaloMaximo = 0.18f;

    public float pausaMinima = 2f;
    public float pausaMaxima = 5f;

    private Light2D luz;

    void Start()
    {
        luz = GetComponent<Light2D>();
        StartCoroutine(Parpadear());
    }

    IEnumerator Parpadear()
    {
        while (true)
        {
            luz.intensity = intensidadMaxima;

            yield return new WaitForSeconds(
                Random.Range(pausaMinima, pausaMaxima));

            int cantidad = Random.Range(2, 5);

            for (int i = 0; i < cantidad; i++)
            {
                luz.intensity = Random.Range(
                    intensidadMinima, intensidadMaxima);

                yield return new WaitForSeconds(
                    Random.Range(intervaloMinimo, intervaloMaximo));
            }
        }
    }
}
