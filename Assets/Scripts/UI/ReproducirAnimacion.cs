
using UnityEngine;
using UnityEngine.Video;
using UnityEngine.SceneManagement;
using UnityEngine.InputSystem;

public class ReproducirCinematica : MonoBehaviour
{
    public VideoPlayer video;

    private bool cinematicaTerminada = false;

    void Start()
    {
        video.loopPointReached += TerminarCinematica;
        video.Play();
    }

    void Update()
    {
        if (Keyboard.current != null &&
            Keyboard.current.sKey.wasPressedThisFrame)
        {
            video.Stop();
            SceneManager.LoadScene("02_Tablero");
        }
    }

    void TerminarCinematica(VideoPlayer vp)
    {
        if (cinematicaTerminada) return;

        cinematicaTerminada = true;

        video.loopPointReached -= TerminarCinematica;
        video.Stop();

        SceneManager.LoadScene("02_Tablero");
    }

    void OnDestroy()
    {
        if (video != null)
        {
            video.loopPointReached -= TerminarCinematica;
        }
    }
}
