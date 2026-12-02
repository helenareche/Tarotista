using System.Collections;
using UnityEngine;
using UnityEngine.UI;

public class EfectoAmplitudMundo : MonoBehaviour
{
    [Header("Referencias")]
    [SerializeField] private CanvasScaler canvasScaler;
    [SerializeField] private Camera camaraCombate;

    [Header("Efecto de amplitud (Zoom Out)")]
    [Range(0.7f, 1f)] [SerializeField] private float factorEscalaUI = 0.84f;
    [Range(1f, 1.5f)] [SerializeField] private float factorZoomCamara = 1.18f;
    [SerializeField] private float duracionTransicion = 1.2f;

    [Header("Solo para probar en el Editor (desmarcar antes de hacer commit)")]
    [SerializeField] private bool forzarPruebaEnEditor = false;

    private float escalaInicialUI;
    private Vector2 resolucionInicialUI;
    private float tamanoInicialCamara;
    private bool camaraEraOrtografica;

    private void Awake()
    {
        if (canvasScaler == null)
            canvasScaler = GetComponentInParent<CanvasScaler>();

        if (camaraCombate == null)
            camaraCombate = Camera.main;

        if (canvasScaler != null)
        {
            escalaInicialUI = canvasScaler.scaleFactor;
            resolucionInicialUI = canvasScaler.referenceResolution;
        }

        if (camaraCombate != null)
        {
            camaraEraOrtografica = camaraCombate.orthographic;
            tamanoInicialCamara = camaraEraOrtografica
                ? camaraCombate.orthographicSize
                : camaraCombate.fieldOfView;
        }
    }

    private void Start()
    {
        if (!EsCombateContraElMundo() && !forzarPruebaEnEditor)
            return;

        StartCoroutine(AnimarAmplitud());
    }

    private IEnumerator AnimarAmplitud()
    {
        float escalaDestinoUI = escalaInicialUI * factorEscalaUI;
        Vector2 resolucionDestinoUI = resolucionInicialUI / factorEscalaUI;
        float tamanoDestinoCamara = tamanoInicialCamara * factorZoomCamara;

        float t = 0f;
        while (t < duracionTransicion)
        {
            t += Time.deltaTime;
            float progreso = Mathf.SmoothStep(0f, 1f, Mathf.Clamp01(t / duracionTransicion));

            AplicarEscalaUI(progreso, escalaDestinoUI, resolucionDestinoUI);
            AplicarZoomCamara(progreso, tamanoDestinoCamara);

            yield return null;
        }

        AplicarEscalaUI(1f, escalaDestinoUI, resolucionDestinoUI);
        AplicarZoomCamara(1f, tamanoDestinoCamara);
    }

    private void AplicarEscalaUI(float progreso, float escalaDestinoUI, Vector2 resolucionDestinoUI)
    {
        if (canvasScaler == null)
            return;

        if (canvasScaler.uiScaleMode == CanvasScaler.ScaleMode.ConstantPixelSize)
            canvasScaler.scaleFactor = Mathf.Lerp(escalaInicialUI, escalaDestinoUI, progreso);
        else if (canvasScaler.uiScaleMode == CanvasScaler.ScaleMode.ScaleWithScreenSize)
            canvasScaler.referenceResolution = Vector2.Lerp(resolucionInicialUI, resolucionDestinoUI, progreso);
    }

    private void AplicarZoomCamara(float progreso, float tamanoDestinoCamara)
    {
        if (camaraCombate == null)
            return;

        float valor = Mathf.Lerp(tamanoInicialCamara, tamanoDestinoCamara, progreso);
        if (camaraEraOrtografica)
            camaraCombate.orthographicSize = valor;
        else
            camaraCombate.fieldOfView = valor;
    }

    private bool EsCombateContraElMundo()
    {
        if (GameManager.Instance == null || GameManager.Instance.bossActual == null)
            return false;

        string nombreNormalizado = GameManager.Instance.bossActual.nombre
            .Replace(" ", "")
            .ToLowerInvariant();

        return nombreNormalizado == "elmundo";
    }
}