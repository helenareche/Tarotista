using UnityEngine;
using UnityEngine.SceneManagement;

public class MenuPrincipal : MonoBehaviour
{
    public GameObject panelTutorial;

    public void Jugar()
    {
        GameManager.Instance.NuevaPartida();
        Debug.Log("BOTÓN JUGAR PULSADO");
        SceneManager.LoadScene("02_Animacion");
    }

    public void AbrirTutorial()  { panelTutorial.SetActive(true); }
    public void CerrarTutorial() { panelTutorial.SetActive(false); }

    public void Salir()
    {
        Application.Quit();
#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#endif
    }
}
