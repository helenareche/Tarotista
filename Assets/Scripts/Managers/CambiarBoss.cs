using UnityEngine;
using System.Collections;

[RequireComponent(typeof(SpriteRenderer))]
public class CambiarBoss : MonoBehaviour
{
    private float altura;

    private void Awake()
    {
        SpriteRenderer sr = GetComponent<SpriteRenderer>();

        // Guarda el tamaño que le diste en el editor
        altura = sr.sprite != null
            ? sr.sprite.bounds.size.y * transform.localScale.y
            : 3.3f;
    }

    public void Mostrar(Sprite imagen)
    {
        if (imagen == null)
        {
            Debug.LogWarning("Este boss no tiene imagen asignada.");
            return;
        }

        GetComponent<SpriteRenderer>().sprite = imagen;

        float escala = altura / imagen.bounds.size.y;
        transform.localScale = new Vector3(escala, escala, 1f);
    }

    public IEnumerator Revelar(Sprite carta, float duracion = 0.6f)
    {
        if (carta == null)
            yield break;

        // Se estrecha hasta quedar de canto
        yield return Girar(transform.localScale.x, 0f, duracion / 2f);

        Mostrar(carta);

        // Se abre ya con la carta
        yield return Girar(0f, transform.localScale.x, duracion / 2f);
    }

    private IEnumerator Girar(float desde, float hasta, float duracion)
    {
        Vector3 escala = transform.localScale;

        for (float t = 0f; t < duracion; t += Time.deltaTime)
        {
            escala.x = Mathf.Lerp(desde, hasta, t / duracion);
            transform.localScale = escala;
            yield return null;
        }

        escala.x = hasta;
        transform.localScale = escala;
    }   
}