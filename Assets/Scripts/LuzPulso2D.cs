using UnityEngine;
using UnityEngine.Rendering.Universal;

public class LuzPulso2D : MonoBehaviour
{
    public float intensidadMinima = 0.7f;
    public float intensidadMaxima = 1.1f;
    public float velocidad = 3f;
    public bool parpadeoIrregular = false;

    private Light2D luz2D;
    private float intensidadBase;

    private void Awake()
    {
        luz2D = GetComponent<Light2D>();
        if (luz2D != null)
        {
            intensidadBase = luz2D.intensity;
        }
    }

    private void Update()
    {
        if (luz2D == null) return;

        if (parpadeoIrregular)
        {
            float ruido = Mathf.PerlinNoise(Time.time * velocidad, 0f);
            luz2D.intensity = Mathf.Lerp(intensidadMinima, intensidadMaxima, ruido);
        }
        else
        {
            float t = (Mathf.Sin(Time.time * velocidad) + 1f) * 0.5f;
            luz2D.intensity = Mathf.Lerp(intensidadMinima, intensidadMaxima, t);
        }
    }
}