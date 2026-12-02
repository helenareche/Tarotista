using System.Collections;
using UnityEngine;
using UnityEngine.UI;

public class EfectoLuzSol : MonoBehaviour
{
    [Header("Referencia visual")]
    [SerializeField] private Image filtroLuz;

    [Header("Apariencia de la luz")]
    [SerializeField] private Color colorLuz = new Color(1f, 0.96f, 0.80f, 1f);
    [Range(0f, 1f)] [SerializeField] private float alphaDestello = 0.85f;
    [Range(0f, 1f)] [SerializeField] private float alphaMinAmbiente = 0.18f;
    [Range(0f, 1f)] [SerializeField] private float alphaMaxAmbiente = 0.30f;

    [Header("Tiempos")]
    [SerializeField] private float duracionSubida = 0.25f;
    [SerializeField] private float duracionBajada = 1.2f;
    [SerializeField] private float velocidadPulso = 1.8f;

    [Header("Solo para probar en el Editor (desmarcar antes de hacer commit)")]
    [SerializeField] private bool forzarPruebaEnEditor = false;

    private bool activo;
    private bool enDestello;
    private Coroutine rutinaDestello;

    private void Awake()
    {
        if (filtroLuz == null)
            filtroLuz = GetComponent<Image>();

        if (filtroLuz != null)
        {
            // Muy importante: que la luz nunca bloquee los clics en cartas ni botones.
            filtroLuz.raycastTarget = false;
            AplicarAlpha(0f);
        }
    }

    private void Start()
    {
        if (filtroLuz == null)
            return;

        bool esElSol = EsCombateContraElSol();

        if (!esElSol && !forzarPruebaEnEditor)
        {
            filtroLuz.gameObject.SetActive(false);
            return;
        }

        activo = true;
        filtroLuz.gameObject.SetActive(true);
        DispararDestello();
    }

    private void Update()
    {
        if (!activo || enDestello || filtroLuz == null)
            return;

        // Pulso luminoso constante mientras dure el combate contra El Sol.
        float t = (Mathf.Sin(Time.time * velocidadPulso) + 1f) * 0.5f;
        float alpha = Mathf.Lerp(alphaMinAmbiente, alphaMaxAmbiente, t);
        AplicarAlpha(alpha);
    }

    public void DispararDestello()
    {
        if (!activo || filtroLuz == null)
            return;

        if (rutinaDestello != null)
            StopCoroutine(rutinaDestello);

        rutinaDestello = StartCoroutine(SecuenciaDestello());
    }

    private IEnumerator SecuenciaDestello()
    {
        enDestello = true;

        float t = 0f;
        while (t < duracionSubida)
        {
            t += Time.deltaTime;
            float alpha = Mathf.Lerp(alphaMinAmbiente, alphaDestello, t / duracionSubida);
            AplicarAlpha(alpha);
            yield return null;
        }

        t = 0f;
        while (t < duracionBajada)
        {
            t += Time.deltaTime;
            float alpha = Mathf.Lerp(alphaDestello, alphaMinAmbiente, t / duracionBajada);
            AplicarAlpha(alpha);
            yield return null;
        }

        AplicarAlpha(alphaMinAmbiente);
        enDestello = false;
    }

    private bool EsCombateContraElSol()
    {
        if (GameManager.Instance == null || GameManager.Instance.bossActual == null)
            return false;

        return GameManager.Instance.bossActual.regla == ReglaBoss.LuzReveladora;
    }

    private void AplicarAlpha(float alpha)
    {
        Color c = colorLuz;
        c.a = alpha;
        filtroLuz.color = c;
    }
}