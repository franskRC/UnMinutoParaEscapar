
using UnityEngine;
using UnityEngine.UI;
using System.Collections;
using System.Collections.Generic;

public class CelebracionVictoria : MonoBehaviour
{
    [Header("Configuracion")]
    public int cantidadConfeti = 140;
    public int particulasFuego = 40;
    public float duracion = 5f;
    public float gravedad = 350f;
    public float tamanoConfeti = 12f;
    public float intervaloFuegos = 0.55f;

    private RectTransform area;
    private readonly List<Particula> particulas = new();

    private Color[] colores =
    {
        new Color32(255, 215, 0, 255),
        new Color32(255, 65, 85, 255),
        new Color32(0, 210, 255, 255),
        new Color32(80, 255, 120, 255),
        new Color32(180, 80, 255, 255),
        new Color32(255, 140, 0, 255)
    };

    private class Particula
    {
        public RectTransform rect;
        public Image imagen;
        public Vector2 velocidad;
        public float rotacion;
        public float vida;
        public float vidaMaxima;
        public float gravedad;
    }

    private void OnEnable()
    {
        area = GetComponent<RectTransform>();
        StartCoroutine(Celebrar());
    }

    private IEnumerator Celebrar()
    {
        yield return new WaitForSecondsRealtime(0.3f);

        CrearConfeti();

        float tiempo = 0.3f;

        while (tiempo < duracion - 0.7f)
        {
            CrearFuegoArtificial();

            yield return new WaitForSecondsRealtime(
                intervaloFuegos);

            tiempo += intervaloFuegos;
        }
    }

    private void CrearConfeti()
    {
        float ancho = area.rect.width;
        float alto = area.rect.height;

        for (int i = 0; i < cantidadConfeti; i++)
        {
            bool izquierda = i % 2 == 0;

            Vector2 posicion = new Vector2(
                izquierda ? -ancho * 0.48f : ancho * 0.48f,
                -alto * 0.45f
            );

            Vector2 velocidad = new Vector2(
                Random.Range(80f, 300f) *
                (izquierda ? 1f : -1f),
                Random.Range(280f, 600f)
            );

            CrearParticula(
                posicion,
                velocidad,
                colores[Random.Range(0, colores.Length)],
                new Vector2(tamanoConfeti * 0.6f, tamanoConfeti),
                Random.Range(2.5f, 4.5f),
                gravedad,
                Random.Range(-400f, 400f)
            );
        }
    }

    private void CrearFuegoArtificial()
    {
        float ancho = area.rect.width;
        float alto = area.rect.height;

        Vector2 centro = new Vector2(
            Random.Range(-ancho * 0.48f, ancho * 0.48f),
            Random.Range(alto * 0.25f, alto * 0.65f)
        );

        Color color = colores[
            Random.Range(0, colores.Length)];

        for (int i = 0; i < particulasFuego; i++)
        {
            float angulo = i * Mathf.PI * 2f /
                particulasFuego;

            float velocidad = Random.Range(90f, 230f);

            Vector2 direccion = new Vector2(
                Mathf.Cos(angulo),
                Mathf.Sin(angulo)
            );

            CrearParticula(
                centro,
                direccion * velocidad,
                color,
                new Vector2(5f, 10f),
                Random.Range(0.6f, 1.3f),
                65f,
                0f
            );
        }

        CrearParticula(
            centro,
            Vector2.zero,
            Color.white,
            new Vector2(20f, 20f),
            0.15f,
            0f,
            0f
        );
    }

    private void CrearParticula(
        Vector2 posicion,
        Vector2 velocidad,
        Color color,
        Vector2 tamano,
        float vida,
        float fuerzaGravedad,
        float rotacion)
    {
        GameObject objeto = new GameObject(
            "Particula",
            typeof(RectTransform),
            typeof(Image)
        );

        objeto.transform.SetParent(transform, false);

        RectTransform rect =
            objeto.GetComponent<RectTransform>();

        rect.anchorMin = new Vector2(0.5f, 0.5f);
        rect.anchorMax = new Vector2(0.5f, 0.5f);
        rect.anchoredPosition = posicion;
        rect.sizeDelta = tamano;

        rect.localRotation = Quaternion.Euler(
            0f, 0f, Random.Range(0f, 360f));

        Image imagen = objeto.GetComponent<Image>();
        imagen.color = color;
        imagen.raycastTarget = false;

        particulas.Add(new Particula
        {
            rect = rect,
            imagen = imagen,
            velocidad = velocidad,
            rotacion = rotacion,
            vida = vida,
            vidaMaxima = vida,
            gravedad = fuerzaGravedad
        });
    }

    private void Update()
    {
        float dt = Time.unscaledDeltaTime;

        for (int i = particulas.Count - 1; i >= 0; i--)
        {
            Particula p = particulas[i];

            p.vida -= dt;

            if (p.vida <= 0f)
            {
                Destroy(p.rect.gameObject);
                particulas.RemoveAt(i);
                continue;
            }

            p.velocidad.y -= p.gravedad * dt;

            p.rect.anchoredPosition += p.velocidad * dt;

            p.rect.Rotate(0f, 0f, p.rotacion * dt);

            Color color = p.imagen.color;

            color.a = Mathf.Clamp01(
                p.vida / (p.vidaMaxima * 0.4f));

            p.imagen.color = color;
        }
    }

    private void OnDisable()
    {
        StopAllCoroutines();

        foreach (Particula p in particulas)
        {
            if (p.rect != null)
                Destroy(p.rect.gameObject);
        }

        particulas.Clear();
    }
}
