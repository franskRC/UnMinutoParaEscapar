
using UnityEngine;
using UnityEngine.Tilemaps;

public class Laser : MonoBehaviour
{
    [Header("Pulso Suave")]
    public bool pulsoSuave = true;
    public float velocidad = 5f;
    [Range(0.2f, 1f)] public float alphaMinimo = 0.72f;
    [Range(0.2f, 1f)] public float alphaMaximo = 1f;

    private Tilemap tilemap;
    private Color colorBase;
    private bool danoAplicado = false;

    private void Awake()
    {
        tilemap = GetComponent<Tilemap>();

        if (tilemap != null)
        {
            colorBase = tilemap.color;
        }
    }

    private void Update()
    {
        if (!pulsoSuave || tilemap == null) return;

        float factor = (Mathf.Sin(Time.time * velocidad) + 1f) * 0.5f;
        Color c = colorBase;
        c.a = Mathf.Lerp(alphaMinimo, alphaMaximo, factor);
        tilemap.color = c;
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (danoAplicado) return;

        if (collision.CompareTag("Player"))
        {
            NivelManager manager = FindAnyObjectByType<NivelManager>();

            if (manager == null) return;

            danoAplicado = true;

            // Sonido exclusivo del laser
            if (AudioManager.Instancia != null)
            {
                AudioManager.Instancia.SonidoElectrico();
            }

            manager.ReiniciarPorObstaculo();
        }
    }
}
