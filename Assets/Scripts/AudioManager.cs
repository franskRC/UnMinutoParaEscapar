using UnityEngine;

[RequireComponent(typeof(AudioSource))]
public class AudioManager : MonoBehaviour
{
    public static AudioManager Instancia;

    [Header("Efectos de sonido")]
    public AudioClip danoElectrico;
    public AudioClip perderVida;
    public AudioClip recoleccion;
    public AudioClip cuentaRegresiva;
    public AudioClip tiempoAgotado;
    public AudioClip puerta;
    public AudioClip victoria;

    [Header("Configuracion")]
    [Range(0f, 1f)]
    public float volumen = 0.7f;
    private AudioSource fuenteAudio;

    void Awake()
    {
        if (Instancia != null && Instancia != this)
        {
            Destroy(gameObject);
            return;
        }

        Instancia = this;
        DontDestroyOnLoad(gameObject);

        fuenteAudio = GetComponent<AudioSource>();
        fuenteAudio.playOnAwake = false;
        fuenteAudio.loop = false;
        fuenteAudio.spatialBlend = 0f;
    }
    
    public void Reproducir(AudioClip sonido)
    {
        if (sonido != null)
            fuenteAudio.PlayOneShot(sonido, volumen);
    }

    public void SonidoElectrico()
    {
        Reproducir(danoElectrico);
    }

    public void SonidoMuerte()
    {
        Reproducir(perderVida);
    }

    public void SonidoRecoleccion()
    {
        Debug.Log("SONIDO DE RECOLECCION ACTIVADO\n"
            + System.Environment.StackTrace);

        Reproducir(recoleccion);
    }

    public void SonidoCuentaRegresiva()
    {
        Reproducir(cuentaRegresiva);
    }

    public void SonidoTiempoAgotado()
    {
        Reproducir(tiempoAgotado);
    }

    public void SonidoPuerta()
    {
        Reproducir(puerta);
    }

    public void SonidoVictoria()
    {
        Reproducir(victoria);
    }
}
