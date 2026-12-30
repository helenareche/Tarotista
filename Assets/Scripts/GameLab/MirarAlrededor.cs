using UnityEngine;
#if ENABLE_INPUT_SYSTEM
using UnityEngine.InputSystem;
#endif

public class MirarAlrededor : MonoBehaviour
{
    public float limiteHorizontal = 15f; // grados a cada lado
    public float limiteVertical = 8f;    // grados arriba y abajo
    public float suavidad = 5f;

    private Vector3 rotacionInicial;
    private Quaternion objetivo;

    void Start()
    {
        rotacionInicial = transform.eulerAngles;
        objetivo = transform.rotation;
    }

    void Update()
    {
#if ENABLE_INPUT_SYSTEM
        if (Mouse.current == null) return;
        Vector2 raton = Mouse.current.position.ReadValue();
#else
        Vector2 raton = Input.mousePosition;
#endif
        // De -1 a 1, siendo 0 el centro de la pantalla
        float x = Mathf.Clamp(raton.x / Screen.width * 2f - 1f, -1f, 1f);
        float y = Mathf.Clamp(raton.y / Screen.height * 2f - 1f, -1f, 1f);

        objetivo = Quaternion.Euler(
            rotacionInicial.x - y * limiteVertical,
            rotacionInicial.y + x * limiteHorizontal,
            0f);

        transform.rotation = Quaternion.Slerp(transform.rotation, objetivo, suavidad * Time.deltaTime);
    }
}