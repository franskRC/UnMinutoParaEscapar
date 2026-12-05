using UnityEngine;
using UnityEngine.UI;
using TMPro;
using UnityEngine.SceneManagement;
using System.Collections;

public class NivelManager : MonoBehaviour
{
    public TextMeshProUGUI textoTiempo;
    public TextMeshProUGUI textoProgreso;
    public TextMeshProUGUI textoVidas;
    public GameObject textoAviso;
    public GameObject textoVictoria;
    public GameObject fondoCartel;

    [Header("Cartel de victoria final")]
    public GameObject cartelVictoria;
    [Min(1f)] public float duracionVictoria = 5f;

    public Image iconoTarjeta;
    public Image iconoLlaveInglesa;
    public Image iconoMecanismo;
    public Image iconoGenerador;
    public Color colorActivo = new Color(0.2f, 1f, 0.45f, 1f);
    public Color colorPendiente = new Color(0.45f, 0.45f, 0.45f, 0.85f);

    public float tiempoRestante = 60f;
    public int vidasIniciales = 5;
    private static int vidasSesion = -1;
    private static int ciclosSesion = 1;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    private static void ReiniciarSesion()
    {
        vidasSesion = -1;
        ciclosSesion = 1;
    }

    private static void AlCargarEscena(Scene escena, LoadSceneMode modo)
    {
        if (escena.name == nombreMenuSesion) ReiniciarSesion();
    }

    private static string nombreMenuSesion = "Menu";
    public string escenaNivel1 = "Nivel1_Acceso";
    public string siguienteEscena = "Nivel2_Mantenimiento";
    public string escenaMenu = "Menu";

    private Vector3 escalaTiempo;
    private Image[] corazones;
    [Header("Sprites de vidas")]
    public Sprite corazonActivo;
    public Sprite corazonVacio;
    [Min(1f)] public float tamanoCorazon = 45f;
    [Min(0f)] public float separacionCorazones = 7f;
    private int ultimasVidas = -1;
    private int ciclosJugados;
    private int vidasRestantes;
    private int mecanismoReparado;
    private int generadorActivo;
    private bool juegoTerminado = false;
    private int ultimoSegundoSonado = -1;

    private bool tarjetaEstabaActiva = false;
    private bool llaveInglesaEstabaActiva = false;
    private bool mecanismoEstabaActivo = false;
    private bool generadorEstabaActivo = false;
    void Awake()
    {
        ReiniciarEstadoObjetosNivel();
    }
    private void ReiniciarEstadoObjetosNivel()
    {
        PlayerPrefs.SetInt("tieneTarjeta", 0);
        PlayerPrefs.SetInt("tieneLlaveInglesa", 0);
        PlayerPrefs.SetInt("mecanismoReparado", 0);
        PlayerPrefs.SetInt("generadorActivo", 0);
        PlayerPrefs.Save();
    }
    void Start()
    {
        Time.timeScale = 1f;
        if (textoTiempo != null)
        {
            escalaTiempo = textoTiempo.transform.localScale;
            textoTiempo.color = new Color32(255, 220, 121, 255);
        }

        nombreMenuSesion = escenaMenu;
        SceneManager.sceneLoaded -= AlCargarEscena;
        SceneManager.sceneLoaded += AlCargarEscena;
        if (vidasSesion <= 0)
        {
            vidasSesion = vidasIniciales;
            ciclosSesion = 1;
        }
        ciclosJugados = ciclosSesion;
        vidasRestantes = Mathf.Clamp(vidasSesion, 0, vidasIniciales);
        PlayerPrefs.SetInt("vidasRestantes", vidasRestantes);
        PlayerPrefs.SetInt("ciclos", ciclosJugados);
        PlayerPrefs.Save();

        mecanismoReparado = PlayerPrefs.GetInt("mecanismoReparado", 0);
        generadorActivo = PlayerPrefs.GetInt("generadorActivo", 0);

        bool tarjetaInicial = PlayerPrefs.GetInt("tieneTarjeta", 0) == 1;
        bool llaveInglesaInicial = PlayerPrefs.GetInt("tieneLlaveInglesa", 0) == 1;
        bool mecInicial = mecanismoReparado == 1;
        bool genInicial = generadorActivo == 1;

        tarjetaEstabaActiva = tarjetaInicial;
        llaveInglesaEstabaActiva = llaveInglesaInicial;
        mecanismoEstabaActivo = mecInicial;
        generadorEstabaActivo = genInicial;

        if (textoAviso != null) textoAviso.SetActive(false);
        if (textoVictoria != null) textoVictoria.SetActive(false);
        if (cartelVictoria != null) cartelVictoria.SetActive(false);
        if (fondoCartel != null) fondoCartel.SetActive(false);

        CrearCorazones();
        ActualizarTextoProgreso();
        AplicarEstadoVisualIconos(tarjetaInicial, llaveInglesaInicial, mecInicial, genInicial, false);
    }

    void Update()
    {
        if (juegoTerminado) return;

        tiempoRestante = Mathf.Max(0f, tiempoRestante - Time.deltaTime);
        int segundoActual = Mathf.CeilToInt(tiempoRestante);

        if (tiempoRestante > 0f && tiempoRestante <= 10f)
        {
            if (segundoActual != ultimoSegundoSonado)
            {
                ultimoSegundoSonado = segundoActual;

                if (AudioManager.Instancia != null)
                {
                    AudioManager.Instancia.SonidoCuentaRegresiva();
                }
            }
        }
        if (textoTiempo != null)
        {
            int totalCentesimas = Mathf.CeilToInt(tiempoRestante * 100f);
            int minutos = totalCentesimas / 6000;
            int segundos = (totalCentesimas / 100) % 60;
            int centesimas = totalCentesimas % 100;
            textoTiempo.text = $"{minutos:00}:{segundos:00}.{centesimas:00}";
            textoTiempo.color = tiempoRestante <= 10f ? Color.red :
                tiempoRestante <= 30f ? new Color(1f, 0.65f, 0.1f) : (Color)new Color32(255, 220, 121, 255);
            textoTiempo.transform.localScale = escalaTiempo *
                (tiempoRestante <= 10f ? 1f + Mathf.Sin(Time.time * 8f) * 0.12f : 1f);
        }
        if (tiempoRestante <= 0f)
            StartCoroutine(ReiniciarCiclo("¡TIEMPO AGOTADO!"));
    }
    public void ActualizarTextoProgreso()
    {
        if (textoProgreso != null)
        {
            textoProgreso.text = "Ciclo: " + ciclosJugados + " | Mecanismo: " + mecanismoReparado + "/1 | Energia: " + generadorActivo + "/1";
        }

        ActualizarCorazones();
    }

    public void ActualizarIconosEstado()
    {
        bool tarjetaActiva = PlayerPrefs.GetInt("tieneTarjeta", 0) == 1;
        bool llaveInglesaActiva = PlayerPrefs.GetInt("tieneLlaveInglesa", 0) == 1;
        bool mecListo = PlayerPrefs.GetInt("mecanismoReparado", 0) == 1;
        bool genListo = PlayerPrefs.GetInt("generadorActivo", 0) == 1;

        AplicarEstadoVisualIconos(tarjetaActiva, llaveInglesaActiva, mecListo, genListo, true);
    }

    private void AplicarEstadoVisualIconos(
        bool tarjetaActiva,
        bool llaveInglesaActiva,
        bool mecListo,
        bool genListo,
        bool animarSiNuevo)
    {
        if (iconoTarjeta != null)
        {
            iconoTarjeta.color = tarjetaActiva ? colorActivo : colorPendiente;
            if (animarSiNuevo && tarjetaActiva && !tarjetaEstabaActiva)
                StartCoroutine(EfectoPulso(iconoTarjeta));
        }

        if (iconoLlaveInglesa != null)
        {
            iconoLlaveInglesa.color = llaveInglesaActiva ? colorActivo : colorPendiente;
            if (animarSiNuevo && llaveInglesaActiva && !llaveInglesaEstabaActiva)
                StartCoroutine(EfectoPulso(iconoLlaveInglesa));
        }

        if (iconoMecanismo != null)
        {
            iconoMecanismo.color = mecListo ? colorActivo : colorPendiente;
            if (animarSiNuevo && mecListo && !mecanismoEstabaActivo)
                StartCoroutine(EfectoPulso(iconoMecanismo));
        }

        if (iconoGenerador != null)
        {
            iconoGenerador.color = genListo ? colorActivo : colorPendiente;
            if (animarSiNuevo && genListo && !generadorEstabaActivo)
                StartCoroutine(EfectoPulso(iconoGenerador));
        }

        tarjetaEstabaActiva = tarjetaActiva;
        llaveInglesaEstabaActiva = llaveInglesaActiva;
        mecanismoEstabaActivo = mecListo;
        generadorEstabaActivo = genListo;
    }
    private IEnumerator EfectoPulso(Image icono)
    {
        if (icono == null) yield break;

        Transform t = icono.transform;
        Vector3 baseScale = t.localScale;
        Vector3 peakScale = baseScale * 1.25f;

        float duracion = 0.14f;
        float tiempo = 0f;

        while (tiempo < duracion)
        {
            tiempo += Time.unscaledDeltaTime;
            t.localScale = Vector3.Lerp(baseScale, peakScale, tiempo / duracion);
            yield return null;
        }

        tiempo = 0f;
        while (tiempo < duracion)
        {
            tiempo += Time.unscaledDeltaTime;
            t.localScale = Vector3.Lerp(peakScale, baseScale, tiempo / duracion);
            yield return null;
        }

        t.localScale = baseScale;
    }

    public void GuardarAvance(string clave)
    {
        PlayerPrefs.SetInt(clave, 1);
        PlayerPrefs.Save();

        mecanismoReparado = PlayerPrefs.GetInt("mecanismoReparado", 0);
        generadorActivo = PlayerPrefs.GetInt("generadorActivo", 0);
        ActualizarTextoProgreso();
        ActualizarIconosEstado();
    }
    public void ReiniciarPorObstaculo()
    {
        if (!juegoTerminado)
        {
            StartCoroutine(ReiniciarCiclo("¡MORISTE! REINICIANDO..."));
        }
    }

    IEnumerator ReiniciarCiclo(string mensaje)
    {
        juegoTerminado = true;

        // Reproducir efecto de sonido
        if (AudioManager.Instancia != null)
        {
            if (tiempoRestante <= 0f)
            {
                AudioManager.Instancia.SonidoTiempoAgotado();
            }
            else
            {
                AudioManager.Instancia.SonidoMuerte();
            }
        }

        MovimientoJugador jugador = FindAnyObjectByType<MovimientoJugador>();
        if (jugador != null) jugador.Morir();

        tiempoRestante = 0;

        if (textoTiempo != null)
        {
            textoTiempo.text = "00:00.00";
            textoTiempo.color = Color.red;
            textoTiempo.transform.localScale = escalaTiempo;
        }

        ciclosJugados += 1;
        vidasRestantes = Mathf.Max(0, vidasRestantes - 1);

        bool sinVidas = vidasRestantes <= 0;

        vidasSesion = sinVidas ? -1 : vidasRestantes;
        ciclosSesion = sinVidas ? 1 : ciclosJugados;
        PlayerPrefs.SetInt("ciclos", ciclosJugados);
        PlayerPrefs.SetInt("vidasRestantes", sinVidas ? vidasIniciales : vidasRestantes);
        ReiniciarEstadoObjetosNivel();

        mecanismoReparado = 0;
        generadorActivo = 0;
        ActualizarTextoProgreso();
        ActualizarIconosEstado();

        string mensajeMostrar = sinVidas ? "¡SIN VIDAS! VOLVIENDO AL NIVEL 1..." : mensaje;

        if (textoAviso != null)
        {
            TextMeshProUGUI txt = textoAviso.GetComponent<TextMeshProUGUI>();
            if (txt != null) txt.text = mensajeMostrar;
            if (fondoCartel != null) fondoCartel.SetActive(true);
            textoAviso.SetActive(true);
        }

        yield return new WaitForSeconds(2f);

        if (sinVidas && !string.IsNullOrEmpty(escenaNivel1))
        {
            SceneManager.LoadScene(escenaNivel1);
        }
        else
        {
            SceneManager.LoadScene(SceneManager.GetActiveScene().name);
        }
    }
    public void CompletarNivel()
    {
        if (!juegoTerminado)
        {
            StartCoroutine(VictoriaRutina());
        }
    }
    IEnumerator VictoriaRutina()
    {
        juegoTerminado = true;
        ReiniciarEstadoObjetosNivel();

        bool esUltimoNivel = SceneManager.GetActiveScene().name == "Nivel3_Salida";

        if (AudioManager.Instancia != null)
        {
            if (esUltimoNivel) AudioManager.Instancia.SonidoVictoria();
            else AudioManager.Instancia.SonidoPuerta();
        }

        if (esUltimoNivel && cartelVictoria != null)
        {
            if (textoVictoria != null) textoVictoria.SetActive(false);
            if (fondoCartel != null) fondoCartel.SetActive(false);
            cartelVictoria.transform.SetAsLastSibling();
            yield return StartCoroutine(AnimarCartelVictoria());
        }
        else
        {
            if (textoVictoria != null)
            {
                TextMeshProUGUI txtVictoria = textoVictoria.GetComponent<TextMeshProUGUI>();
                if (txtVictoria != null && esUltimoNivel)
                    txtVictoria.text = "¡ESCAPASTE DEL LABORATORIO!";
                if (fondoCartel != null) fondoCartel.SetActive(true);
                textoVictoria.SetActive(true);
            }
            yield return new WaitForSeconds(2.5f);
        }

        if (esUltimoNivel)
        {
            ReiniciarSesion();
            SceneManager.LoadScene(escenaMenu);
        }
        else if (!string.IsNullOrEmpty(siguienteEscena))
            SceneManager.LoadScene(siguienteEscena);
    }
    private IEnumerator AnimarCartelVictoria()
    {
        Transform cartel = cartelVictoria.transform;
        Vector3 escalaBase = cartel.localScale;
        cartel.localScale = Vector3.zero;
        cartelVictoria.SetActive(true);
        float tiempo = 0f;
        while (tiempo < duracionVictoria)
        {
            float factor;
            if (tiempo < 0.4f)
                factor = Mathf.SmoothStep(0f, 1.15f, tiempo / 0.4f);
            else if (tiempo < 0.65f)
                factor = Mathf.SmoothStep(1.15f, 1f, (tiempo - 0.4f) / 0.25f);
            else
                factor = 1f + Mathf.Sin((tiempo - 0.65f) * 5f) * 0.035f;
            cartel.localScale = escalaBase * factor;
            tiempo += Time.unscaledDeltaTime;
            yield return null;
        }
        cartel.localScale = escalaBase;
    }

    private void CrearCorazones()
    {
        if (textoVidas == null) return;

        if (corazonActivo == null || corazonVacio == null)
        {
            Debug.LogWarning("Asigna ambos sprites de vidas en NivelManager.", this);
            return;
        }

        textoVidas.enabled = false;

        corazones = new Image[vidasIniciales];

        for (int i = 0; i < vidasIniciales; i++)
        {
            GameObject objeto = new GameObject(
                "Corazon_" + (i + 1),
                typeof(RectTransform),
                typeof(Image));

            objeto.transform.SetParent(
                textoVidas.transform, false);

            Image imagen = objeto.GetComponent<Image>();

            imagen.sprite = corazonActivo;
            imagen.preserveAspect = true;
            imagen.color = Color.white;
            imagen.raycastTarget = false;

            RectTransform rect = imagen.rectTransform;

            rect.anchorMin = new Vector2(0f, 0.5f);
            rect.anchorMax = new Vector2(0f, 0.5f);
            rect.pivot = new Vector2(0.5f, 0.5f);
            rect.sizeDelta = new Vector2(tamanoCorazon, tamanoCorazon);

            rect.anchoredPosition =
                new Vector2(tamanoCorazon / 2f + i * (tamanoCorazon + separacionCorazones), 0f);

            corazones[i] = imagen;
        }
    }
    private void ActualizarCorazones()
    {
        if (corazones == null)
        {
            if (textoVidas != null) textoVidas.text = "Vidas: " + vidasRestantes;
            return;
        }

        for (int i = 0; i < corazones.Length; i++)
        {
            bool activo = i < vidasRestantes;

            corazones[i].sprite = activo ? corazonActivo : corazonVacio;
            corazones[i].color = Color.white;

            if (ultimasVidas >= 0 &&
                i >= vidasRestantes &&
                i < ultimasVidas)
            {
                StartCoroutine(EfectoPulso(corazones[i]));
            }
        }
        ultimasVidas = vidasRestantes;
    }
}
