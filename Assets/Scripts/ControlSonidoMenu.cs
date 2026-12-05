using UnityEngine;
using UnityEngine.UI;

public class ControlSonidoMenu : MonoBehaviour
{
    public AudioSource musicaMenu;
    public Image imagenBoton;
    public Sprite sonidoActivado;
    public Sprite sonidoSilenciado;

    private bool silenciado = false;

    void Start()
    {
        silenciado = false;
        ActualizarSonido();
    }

    public void CambiarSonido()
    {
        silenciado = !silenciado;
        ActualizarSonido();
    }

    void ActualizarSonido()
    {
        musicaMenu.mute = silenciado;

        imagenBoton.sprite = silenciado
            ? sonidoSilenciado
            : sonidoActivado;
    }
}