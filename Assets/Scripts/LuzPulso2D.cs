
using UnityEngine;
using UnityEngine.Rendering.Universal;

public class LuzPulso2D : MonoBehaviour
{
    public float intensidadMinima = 0.7f;
    public float intensidadMaxima = 1.1f;
    public float velocidad = 3f;
    public bool parpadeoIrregular = false;

    [Header("Fallas electricas")]
    public float intervaloMinimo = 2f;
    public float intervaloMaximo = 6f;
    public float duracionApagado = 0.15f;

    private Light2D luz2D;
    private float siguienteFalla;
    private float finApagado;
    private float semilla;

    private void Awake()
    {
        luz2D = GetComponent<Light2D>();
        semilla = Random.Range(0f, 1000f);
        ProgramarFalla();
    }

    private void Update()
    {
        if (luz2D == null) return;

        if (Time.time < finApagado)
        {
            luz2D.intensity = 0.05f;
            return;
        }

        if (Time.time >= siguienteFalla)
        {
            finApagado = Time.time + duracionApagado;
            luz2D.intensity = 0.05f;
            ProgramarFalla();
            return;
        }

        float pulso;

        if (parpadeoIrregular)
        {
            pulso = Mathf.PerlinNoise(
                Time.time * velocidad, semilla);
        }
        else
        {
            pulso = (Mathf.Sin(
                Time.time * velocidad + semilla) + 1f) / 2f;
        }

        luz2D.intensity = Mathf.Lerp(
            intensidadMinima,
            intensidadMaxima,
            pulso);
    }

    private void ProgramarFalla()
    {
        siguienteFalla = Time.time + Random.Range(
            intervaloMinimo, intervaloMaximo);
    }
}
