using UnityEngine;

public class GerenciadorDeJogo : MonoBehaviour
{
    public static GerenciadorDeJogo Instancia;

    public AudioClip somDeAcerto;
    public AudioClip somDeErro;
    private AudioSource fonteDeAudio;

    void Awake()
    {
        Instancia = this;
        fonteDeAudio = GetComponent<AudioSource>();
    }

    public void TocarSomDeAcerto()
    {
        fonteDeAudio.PlayOneShot(somDeAcerto);
    }

    public void TocarSomDeErro()
    {
        fonteDeAudio.PlayOneShot(somDeErro);
    }
}
