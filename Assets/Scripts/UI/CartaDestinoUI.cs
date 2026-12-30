
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class CartaDestinoUI : MonoBehaviour
{
    public Button botonJugar;
    public Button botonSaltar;
    public Image fondo;

    public Color colorOculta = new Color(0.35f, 0.2f, 0.5f);
    public Color colorResuelta = new Color(0.3f, 0.3f, 0.3f);

    private Sprite spriteReverso;

    private void Awake()
    {
        if (fondo != null)
        {
            // Guardamos la imagen original del reverso.
            spriteReverso = fondo.sprite;
            fondo.preserveAspect = true;
        }
    }

    public void Configurar(
        int indice,
        BossData boss,
        bool resuelta,
        bool saltada,
        bool esFinal,
        bool bloqueada,
        System.Action<int> alJugar,
        System.Action<int> alSaltar)
    {
        botonJugar.onClick.RemoveAllListeners();
        botonSaltar.onClick.RemoveAllListeners();

        if (boss == null)
        {
            botonJugar.gameObject.SetActive(false);
            botonSaltar.gameObject.SetActive(false);
            return;
        }

        // Si has vencido al boss, mostramos su ilustración.
        if (resuelta && !saltada)
        {
            MostrarImagenBoss(boss);

            botonJugar.gameObject.SetActive(false);
            botonSaltar.gameObject.SetActive(false);

            return;
        }

        // Si has saltado la prueba, sigue apareciendo el reverso.
        if (resuelta && saltada)
        {
            MostrarReverso();

            fondo.color = colorResuelta;

            botonJugar.gameObject.SetActive(false);
            botonSaltar.gameObject.SetActive(false);

            return;
        }

        // Si todavía no has vencido al boss, mostramos el reverso.
        MostrarReverso();

        fondo.color = colorOculta;

        botonJugar.onClick.AddListener(() => alJugar(indice));
        botonSaltar.onClick.AddListener(() => alSaltar(indice));

        botonJugar.gameObject.SetActive(!bloqueada);
        botonSaltar.gameObject.SetActive(!bloqueada && !esFinal);
    }

    private void MostrarImagenBoss(BossData boss)
    {
        if (fondo == null)
            return;

        if (boss.imagenCarta == null)
        {
            Debug.LogWarning(
                "El boss " + boss.nombre +
                " no tiene una imagen asignada."
            );

            MostrarReverso();
            return;
        }

        fondo.sprite = boss.imagenCarta;
        fondo.color = Color.white;
        fondo.preserveAspect = true;
    }

    private void MostrarReverso()
    {
        if (fondo == null)
            return;

        fondo.sprite = spriteReverso;
        fondo.color = Color.white;
        fondo.preserveAspect = true;
    }
}
