using UnityEngine;
using UnityEngine.UI;

public class AnimacionLogoMenu : MonoBehaviour
{
    public float amplitud = 8f;
    public float velocidad = 1.8f;
    public float pulso = 0.025f;

    private RectTransform rect;
    private Vector2 posicionInicial;
    private Vector3 escalaInicial;
    private Image imagen;

    void Start()
    {
        rect = GetComponent<RectTransform>();
        imagen = GetComponent<Image>();

        posicionInicial = rect.anchoredPosition;
        escalaInicial = rect.localScale;
    }

    void Update()
    {
        float onda = Mathf.Sin(Time.unscaledTime * velocidad);

        rect.anchoredPosition = posicionInicial +
            new Vector2(0, onda * amplitud);

        rect.localScale = escalaInicial * (1f + onda * pulso);

        if (imagen != null)
        {
            float brillo = 0.95f + onda * 0.05f;
            imagen.color = new Color(brillo, brillo, brillo, 1f);
        }
    }
}
