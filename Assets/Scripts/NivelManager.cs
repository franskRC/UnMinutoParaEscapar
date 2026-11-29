using UnityEngine;
using UnityEngine.UI;
using TMPro;
using UnityEngine.SceneManagement;
using System.Collections;

public class NivelManager : MonoBehaviour
{
    // UI Principal
    public TextMeshProUGUI textoTiempo;
    public TextMeshProUGUI textoProgreso;
    public TextMeshProUGUI textoVidas;
    public GameObject textoAviso;
    public GameObject textoVictoria;
    public GameObject fondoCartel;

    // Iconos Estado (Arriba a la Derecha)
    public Image iconoTarjeta;
    public Image iconoLlaveInglesa;
    public Image iconoMecanismo;
    public Image iconoGenerador;
    public Color colorActivo = new Color(0.2f, 1f, 0.45f, 1f);
    public Color colorPendiente = new Color(0.45f, 0.45f, 0.45f, 0.85f);

    // Configuracion del Nivel
    public float tiempoRestante = 60f;
    public int vidasIniciales = 3;
    public string escenaNivel1 = "Nivel1_Acceso";
    public string siguienteEscena = "Nivel2_Mantenimiento";
    public string escenaMenu = "Menu";

    private int ciclosJugados;
    private int vidasRestantes;
    private int mecanismoReparado;
    private int generadorActivo;
    private bool juegoTerminado = false;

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

        ciclosJugados = PlayerPrefs.GetInt("ciclos", 1);
        vidasRestantes = PlayerPrefs.GetInt("vidasRestantes", vidasIniciales);
        if (vidasRestantes <= 0)
        {
            vidasRestantes = vidasIniciales;
            PlayerPrefs.SetInt("vidasRestantes", vidasRestantes);
            PlayerPrefs.Save();
        }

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
        if (fondoCartel != null) fondoCartel.SetActive(false);

        ActualizarTextoProgreso();
        AplicarEstadoVisualIconos(tarjetaInicial, llaveInglesaInicial, mecInicial, genInicial, false);
    }

    void Update()
    {
        if (juegoTerminado) return;

        if (tiempoRestante > 0)
        {
            tiempoRestante -= Time.deltaTime;
            if (textoTiempo != null)
            {
                textoTiempo.text = "Tiempo: " + Mathf.CeilToInt(tiempoRestante).ToString();

                if (tiempoRestante <= 5f)
                {
                    textoTiempo.color = Color.red;
                }
            }
        }
        else
        {
            StartCoroutine(ReiniciarCiclo("¡TIEMPO AGOTADO!"));
        }
    }

    public void ActualizarTextoProgreso()
    {
        if (textoProgreso != null)
        {
            textoProgreso.text = "Ciclo: " + ciclosJugados + " | Mecanismo: " + mecanismoReparado + "/1 | Energia: " + generadorActivo + "/1";
        }

        if (textoVidas != null)
        {
            textoVidas.text = "Vidas: " + vidasRestantes;
        }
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
        Vector3 baseScale = Vector3.one;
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

        MovimientoJugador jugador = FindAnyObjectByType<MovimientoJugador>();
        if (jugador != null) jugador.Morir();
        tiempoRestante = 0;
        if (textoTiempo != null) textoTiempo.text = "Tiempo: 0";

        ciclosJugados += 1;
        vidasRestantes -= 1;

        bool sinVidas = vidasRestantes <= 0;
        if (sinVidas)
        {
            vidasRestantes = vidasIniciales;
        }

        PlayerPrefs.SetInt("ciclos", ciclosJugados);
        PlayerPrefs.SetInt("vidasRestantes", vidasRestantes);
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

        if (textoVictoria != null)
        {
            TextMeshProUGUI txtVictoria = textoVictoria.GetComponent<TextMeshProUGUI>();
            if (txtVictoria != null && esUltimoNivel)
            {
                txtVictoria.text = "¡ESCAPASTE DEL LABORATORIO!";
            }

            if (fondoCartel != null) fondoCartel.SetActive(true);
            textoVictoria.SetActive(true);
        }

        yield return new WaitForSeconds(2.5f);

        if (esUltimoNivel)
        {
            SceneManager.LoadScene(escenaMenu);
        }
        else if (!string.IsNullOrEmpty(siguienteEscena))
        {
            SceneManager.LoadScene(siguienteEscena);
        }
    }
}