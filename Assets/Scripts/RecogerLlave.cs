using UnityEngine;
public class RecogerLlave : MonoBehaviour
{
    public string clavePlayerPrefs = "tieneLlaveInglesa";

    private bool recogida = false;

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (recogida) return;

        if (collision.CompareTag("Player"))
        {
            recogida = true;
            if (AudioManager.Instancia != null)
            {
                AudioManager.Instancia.SonidoRecoleccion();
            }

            PlayerPrefs.SetInt(clavePlayerPrefs, 1);
            PlayerPrefs.Save();

            NivelManager manager = FindAnyObjectByType<NivelManager>();
            if (manager != null)
            {
                manager.ActualizarIconosEstado();
            }

            Destroy(gameObject);
        }
    }
}
