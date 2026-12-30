
using UnityEngine;
using UnityEngine.Video;
using UnityEngine.SceneManagement;

public class ReproducirCinematica : MonoBehaviour
{
    public VideoPlayer video;

    void Start()
    {
        video.loopPointReached += TerminarCinematica;
        video.Play();
    }

    void TerminarCinematica(VideoPlayer vp)
    {
        SceneManager.LoadScene("02_Tablero");
    }
}
