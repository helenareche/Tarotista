
using System;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class RepartoBoss : MonoBehaviour
{
    [Header("Información en pantalla")]
    [SerializeField] private GameObject panelInfoBoss;
    [SerializeField] private TMP_Text textoInfoBoss;
    [SerializeField] private float segundosMensaje = 10f;

    private Coroutine ocultarMensajeCoroutine;
    private Coroutine pistaCoroutine;

    [Header("Prefab utilizado también por el mazo")]
    [SerializeField] private CartaVisual prefabCarta;

    [Header("Slots del boss")]
    [SerializeField] private Transform slotPasado;
    [SerializeField] private Transform slotPresente;
    [SerializeField] private Transform slotFuturo;

    [Header("Sistema de pista")]
    [SerializeField] private PistaBoss pistaBoss;
    [SerializeField] private float retrasoPista = 2f;

    [Header("Prueba temporal")]
    [SerializeField] private bool prepararAlEmpezar = true;

    private readonly List<Carta> cartasBoss = new List<Carta>();
    private readonly List<CartaVisual> visualesBoss = new List<CartaVisual>();
    private readonly List<Carta> mazoBoss = new List<Carta>();
    private readonly List<Carta> descartesBoss = new List<Carta>();
    private readonly List<Carta> manoBoss = new List<Carta>();
    private bool mazoInicializado = false;

public CartaVisual PrefabCarta => prefabCarta;
public int CantidadCartasEnMano => manoBoss.Count;

    private int indicePrimeraPista = -1;
    private bool primeraPistaRevelada = false;

    // Mecánica del boss Los Enamorados
    private int primeraCartaEnamorados = -1;
    private int segundaCartaEnamorados = -1;
    private int cartaDescartadaEnamorados = -1;
    private bool eleccionEnamoradosRealizada = false;


    public bool EleccionEnamoradosRealizada
    {
        get { return eleccionEnamoradosRealizada; }
    }

    public int CartaDescartadaEnamorados
    {
        get { return cartaDescartadaEnamorados; }
    }


    // Se conserva durante todas las rondas del mismo combate.
    private bool segundaPistaUsada = false;

    private HashSet<Carta> CartasDestruidas
    {
        get
        {
            if (GameManager.Instance == null)
                return null;

            return GameManager.Instance.cartasDestruidasBoss;
        }
    }

    private void Awake()
    {
        if (panelInfoBoss != null)
            panelInfoBoss.SetActive(false);
    }

    private void Start()
    {
        if (prepararAlEmpezar)
            PrepararRonda();
    }

    // Se llama una sola vez cuando comienza un combate nuevo.
    public void ReiniciarOjoLunar()
    {
        segundaPistaUsada = false;
    }

    public void PrepararRonda()
    {
        if (!ReferenciasAsignadas())
            return;

        LimpiarRonda();

        indicePrimeraPista = -1;
        primeraPistaRevelada = false;

        // IMPORTANTE:
        // No reiniciamos segundaPistaUsada aquí.
        // Así Ojo Lunar solo puede utilizarse una vez por combate.

        if (!GenerarTresCartas())
        {
            Debug.LogError("No quedan suficientes cartas disponibles para el boss.");
            return;
        }

        CrearVisualesBocaAbajo();

        if (visualesBoss.Count != 3)
        {
            Debug.LogError("No se han podido crear las tres cartas del boss.");
            return;
        }

        BossData bossActual = GameManager.Instance != null
            ? GameManager.Instance.bossActual
            : null;

        // Regla especial de Los Enamorados.
        if (bossActual != null &&
            bossActual.regla == ReglaBoss.EleccionEnamorados)
        {
            RevelarCartasEnamorados();
            return;
        }


        // La regla de El Sol revela las tres cartas al comenzar la ronda.
        if (bossActual != null &&
            bossActual.regla == ReglaBoss.LuzReveladora)
        {
            RevelarTodas();

            MostrarMensaje(
                bossActual.nombre +
                " revela sus tres cartas.\n" +
                "¡Observa las cartas antes de jugar!"
            );

            return;
        }

        // La regla de La Luna oculta todas las pistas.
        if (bossActual != null &&
            bossActual.regla == ReglaBoss.OcultaPista)
        {
            MostrarMensaje(
                bossActual.nombre +
                " oculta sus cartas.\n" +
                "Esta ronda no tendrás ninguna pista."
            );

            return;
        }
        // La regla de El Mago muestra el valor de sus tres cartas, pero oculta su afinidad.
        if (bossActual != null &&
            bossActual.regla == ReglaBoss.OcultaAfinidad)
        {
            MostrarSoloValorTodas();

            MostrarMensaje(
                bossActual.nombre +
                " revela el valor de sus tres cartas.\n" +
                "Sus afinidades permanecen ocultas."
            );

            return;
        }
        pistaCoroutine = StartCoroutine(RevelarPistaConRetraso());
    }

    private void RevelarCartasEnamorados()
    {
        if (visualesBoss.Count != 3)
            return;

        // Reiniciar la elección al comenzar cada ronda.
        primeraCartaEnamorados = -1;
        segundaCartaEnamorados = -1;
        cartaDescartadaEnamorados = -1;
        eleccionEnamoradosRealizada = false;

        // Elegir dos posiciones aleatorias distintas.
        primeraCartaEnamorados = UnityEngine.Random.Range(0, 3);

        do
        {
            segundaCartaEnamorados = UnityEngine.Random.Range(0, 3);
        }
        while (segundaCartaEnamorados == primeraCartaEnamorados);

        // Mostrar las dos cartas elegidas.
        visualesBoss[primeraCartaEnamorados].MostrarCara();
        visualesBoss[segundaCartaEnamorados].MostrarCara();

        MostrarMensaje(
            "Los Enamorados revelan dos cartas.\n" +
            "Elige cuál de las dos quieres descartar."
        );
    }

    public void SeleccionarCartaEnamorados(int indice)
    {
        BossData bossActual = GameManager.Instance != null
            ? GameManager.Instance.bossActual
            : null;

        // Solo funciona contra Los Enamorados.
        if (bossActual == null ||
            bossActual.regla != ReglaBoss.EleccionEnamorados)
            return;

        // Solo se puede elegir una vez por ronda.
        if (eleccionEnamoradosRealizada)
            return;

        // Solo se puede elegir una de las dos cartas reveladas.
        if (indice != primeraCartaEnamorados &&
            indice != segundaCartaEnamorados)
            return;

        cartaDescartadaEnamorados = indice;
        eleccionEnamoradosRealizada = true;

        // Oscurecer visualmente la carta descartada.
        CartaVisual cartaDescartada = visualesBoss[indice];

        if (cartaDescartada != null)
        {
            CanvasGroup grupo = cartaDescartada.GetComponent<CanvasGroup>();

            if (grupo == null)
                grupo = cartaDescartada.gameObject.AddComponent<CanvasGroup>();

            grupo.alpha = 0.4f;
        }

        MostrarMensaje(
            "Has elegido descartar la carta de " +
            NombrePosicion(indice) + "."
        );
    }


    private IEnumerator RevelarPistaConRetraso()
    {
        yield return new WaitForSeconds(retrasoPista);

        RevelarPista();

        pistaCoroutine = null;
    }

    private void InicializarMazoSiHaceFalta()
{
    if (mazoInicializado)
        return;

    mazoBoss.Clear();
    descartesBoss.Clear();
    manoBoss.Clear();

    HashSet<Carta> destruidas = CartasDestruidas;

    foreach (Palo palo in Enum.GetValues(typeof(Palo)))
    {
        for (int valor = 1; valor <= 14; valor++)
        {
            Carta carta = new Carta(palo, valor);

            if (destruidas == null || !destruidas.Contains(carta))
                mazoBoss.Add(carta);
        }
    }

    Barajar(mazoBoss);
    mazoInicializado = true;
}

private void Barajar(List<Carta> lista)
{
    for (int i = lista.Count - 1; i > 0; i--)
    {
        int j = UnityEngine.Random.Range(0, i + 1);
        Carta temp = lista[i];
        lista[i] = lista[j];
        lista[j] = temp;
    }
}

private Carta RobarCartaDelMazo()
{
    HashSet<Carta> destruidas = CartasDestruidas;

    while (true)
    {
        if (mazoBoss.Count == 0)
        {
            if (descartesBoss.Count == 0)
                return null;

            foreach (Carta c in descartesBoss)
            {
                if (destruidas == null || !destruidas.Contains(c))
                    mazoBoss.Add(c);
            }

            descartesBoss.Clear();

            if (mazoBoss.Count == 0)
                return null;

            Barajar(mazoBoss);
        }

        int ultimo = mazoBoss.Count - 1;
        Carta robada = mazoBoss[ultimo];
        mazoBoss.RemoveAt(ultimo);

        if (destruidas != null && destruidas.Contains(robada))
            continue;

        return robada;
    }
}

private bool GenerarTresCartas()
{
    InicializarMazoSiHaceFalta();

    HashSet<Carta> destruidas = CartasDestruidas;
    if (destruidas != null)
        manoBoss.RemoveAll(c => destruidas.Contains(c));

    // El boss roba hasta tener 5 cartas en mano (conserva las sobrantes de la ronda anterior).
    while (manoBoss.Count < 5)
    {
        Carta robada = RobarCartaDelMazo();
        if (robada == null)
            break;

        manoBoss.Add(robada);
    }

    if (manoBoss.Count < 3)
        return false;

    BossData bossActual = GameManager.Instance != null
        ? GameManager.Instance.bossActual
        : null;

    bool evitarRepetirAfinidad =
        bossActual != null &&
        bossActual.regla == ReglaBoss.AfinidadesDistintas;

    HashSet<Palo> palosUsados = new HashSet<Palo>();

    for (int i = 0; i < 3; i++)
    {
        Carta elegida;

        if (evitarRepetirAfinidad)
        {
            List<Carta> candidatas = manoBoss.FindAll(
                c => !palosUsados.Contains(c.Palo)
            );

            if (candidatas.Count > 0)
            {
                elegida = candidatas[UnityEngine.Random.Range(0, candidatas.Count)];
                manoBoss.Remove(elegida);
            }
            else
            {
                int indice = UnityEngine.Random.Range(0, manoBoss.Count);
                elegida = manoBoss[indice];
                manoBoss.RemoveAt(indice);
            }

            palosUsados.Add(elegida.Palo);
        }
        else
        {
            int indice = UnityEngine.Random.Range(0, manoBoss.Count);
            elegida = manoBoss[indice];
            manoBoss.RemoveAt(indice);
        }

        cartasBoss.Add(elegida);
    }

    // El Sol ordena sus 3 cartas de menor a mayor (Pasado -> Presente -> Futuro).
    if (bossActual != null && bossActual.regla == ReglaBoss.LuzReveladora)
        cartasBoss.Sort((a, b) => a.Valor.CompareTo(b.Valor));

    return true;
}

public Carta[] ObtenerManoBoss()
{
    return manoBoss.ToArray();
}

public Carta DescartarCartaDeMano(int indiceMano)
{
    if (indiceMano < 0 || indiceMano >= manoBoss.Count)
        return null;

    Carta descartada = manoBoss[indiceMano];
    manoBoss.RemoveAt(indiceMano);
    descartesBoss.Add(descartada);

    MostrarMensaje(
        "¡Iluminación!\nHas descartado " + descartada +
        " a la pila de descartes del boss."
    );

    return descartada;
}

    private void CrearVisualesBocaAbajo()
    {
        Transform[] slots =
        {
            slotPasado,
            slotPresente,
            slotFuturo
        };

        for (int i = 0; i < 3; i++)
        {
            CartaVisual visual = Instantiate(prefabCarta, slots[i]);

            RectTransform rect = visual.GetComponent<RectTransform>();

            if (rect != null)
            {
                rect.anchorMin = new Vector2(0.5f, 0.5f);
                rect.anchorMax = new Vector2(0.5f, 0.5f);
                rect.pivot = new Vector2(0.5f, 0.5f);
                rect.anchoredPosition = Vector2.zero;
                rect.localRotation = Quaternion.identity;
                rect.localScale = Vector3.one;
            }

            visual.Configurar(cartasBoss[i], false);

            DesactivarInteraccion(visual);

            CartaPistaSeleccionable seleccionable =
                visual.GetComponent<CartaPistaSeleccionable>();

            if (seleccionable == null)
            {
                seleccionable =
                    visual.gameObject.AddComponent<CartaPistaSeleccionable>();
            }

            seleccionable.Configurar(this, i);

            visualesBoss.Add(visual);
        }
    }

    private void DesactivarInteraccion(CartaVisual visual)
    {
        CartaArrastrable arrastrable =
            visual.GetComponent<CartaArrastrable>();

        if (arrastrable != null)
        {
            arrastrable.PuedeArrastrarse = false;
            arrastrable.enabled = false;
        }

        CartaSeleccionable seleccionable =
            visual.GetComponent<CartaSeleccionable>();

        if (seleccionable != null)
            seleccionable.enabled = false;

        CanvasGroup grupo = visual.GetComponent<CanvasGroup>();

        if (grupo != null)
        {
            grupo.blocksRaycasts = true;
            grupo.interactable = true;
        }
    }

    private void RevelarPista()
    {
        if (cartasBoss.Count != 3 || visualesBoss.Count != 3)
            return;

        pistaBoss.RevelarCartaAleatoria(cartasBoss);

        indicePrimeraPista = pistaBoss.IndiceRevelado;

        if (indicePrimeraPista < 0 ||
            indicePrimeraPista >= visualesBoss.Count)
            return;

        visualesBoss[indicePrimeraPista].MostrarCara();

        primeraPistaRevelada = true;

        bool tieneOjoLunar = HabilidadesJugador.Tiene(
            HabilidadesJugador.Actuales(),
            HabilidadesJugador.OjoLunar
        );

        string mensaje =
            "El boss revela una pista\n" +
            NombrePosicion(indicePrimeraPista) + ": " +
            cartasBoss[indicePrimeraPista];

        if (tieneOjoLunar && !segundaPistaUsada)
        {
            mensaje +=
                "\n\n¡Ojo Lunar! Selecciona otra carta del boss " +
                "para revelar una segunda pista.";
        }
        else if (tieneOjoLunar && segundaPistaUsada)
        {
            mensaje += "\n\nYa has utilizado Ojo Lunar en este combate.";
        }

        MostrarMensaje(mensaje);
    }

    public void SeleccionarSegundaPista(int indice)
    {
        if (!primeraPistaRevelada)
            return;

        if (segundaPistaUsada)
            return;

        if (indice < 0 || indice >= visualesBoss.Count)
            return;

        if (indice == indicePrimeraPista)
            return;

        if (visualesBoss[indice] == null)
            return;

        bool tieneOjoLunar = HabilidadesJugador.Tiene(
            HabilidadesJugador.Actuales(),
            HabilidadesJugador.OjoLunar
        );

        if (!tieneOjoLunar)
            return;

        BossData bossActual = GameManager.Instance != null
            ? GameManager.Instance.bossActual
            : null;

        // La regla de La Luna tiene prioridad.
        if (bossActual != null &&
            bossActual.regla == ReglaBoss.OcultaPista)
            return;

        // Se marca como usada para el resto del combate.
        segundaPistaUsada = true;

        visualesBoss[indice].MostrarCara();

        MostrarMensaje(
            "¡Ojo Lunar!\n" +
            "Segunda pista revelada.\n" +
            NombrePosicion(indice) + ": " +
            cartasBoss[indice]
        );
    }

    private string NombrePosicion(int indice)
    {
        switch (indice)
        {
            case 0: return "Pasado";
            case 1: return "Presente";
            case 2: return "Futuro";
            default: return "Posición desconocida";
        }
    }

    public Carta[] ObtenerCartas()
    {
        return cartasBoss.ToArray();
    }

    public void RevelarTodas()
    {
        foreach (CartaVisual visual in visualesBoss)
        {
            if (visual != null)
                visual.MostrarCara();
        }
    }
    public void MostrarSoloValorTodas()
    {
        foreach (CartaVisual visual in visualesBoss)
        {
            if (visual != null)
                visual.MostrarSoloValor();
        }
    }

    public Carta IntercambiarCarta(int indice, Carta nuevaCarta)
    {
        if (nuevaCarta == null ||
            indice < 0 ||
            indice >= cartasBoss.Count ||
            indice >= visualesBoss.Count)
            return null;

        Carta cartaAnterior = cartasBoss[indice];
        cartasBoss[indice] = nuevaCarta;

        CartaVisual visual = visualesBoss[indice];

        if (visual != null)
            visual.Configurar(nuevaCarta, true);

        return cartaAnterior;
    }

    public void DestruirCarta(int indice)
    {
        if (indice < 0 || indice >= cartasBoss.Count)
            return;

        Carta carta = cartasBoss[indice];

        if (carta != null)
        {
            HashSet<Carta> destruidas = CartasDestruidas;

            if (destruidas != null)
                destruidas.Add(carta);
            else
                Debug.LogWarning(
                    "RepartoBoss: no se ha podido registrar la carta destruida en GameManager."
                );
        }

        if (indice < visualesBoss.Count)
        {
            CartaVisual visual = visualesBoss[indice];

            if (visual != null)
                Destroy(visual.gameObject);

            visualesBoss[indice] = null;
        }
    }

    public void LimpiarRonda()
    {
        if (pistaCoroutine != null)
        {
            StopCoroutine(pistaCoroutine);
            pistaCoroutine = null;
        }

        foreach (CartaVisual visual in visualesBoss)
        {
            if (visual != null)
                Destroy(visual.gameObject);
        }

        visualesBoss.Clear();
        HashSet<Carta> destruidas = CartasDestruidas;

        foreach (Carta carta in cartasBoss)
        {
            if (carta != null && (destruidas == null || !destruidas.Contains(carta)))
                descartesBoss.Add(carta);
        }

visualesBoss.Clear();
cartasBoss.Clear();
        cartasBoss.Clear();

        indicePrimeraPista = -1;
        primeraPistaRevelada = false;

        // No reiniciamos segundaPistaUsada aquí.

        if (pistaBoss != null)
            pistaBoss.OcultarPista();
    }

    private bool ReferenciasAsignadas()
    {
        if (prefabCarta == null)
        {
            Debug.LogError("RepartoBoss: falta Prefab Carta.");
            return false;
        }

        if (slotPasado == null ||
            slotPresente == null ||
            slotFuturo == null)
        {
            Debug.LogError("RepartoBoss: faltan slots del boss.");
            return false;
        }

        if (pistaBoss == null)
        {
            Debug.LogError("RepartoBoss: falta PistaBoss.");
            return false;
        }

        return true;
    }

    public void MostrarMensaje(string mensaje)
    {
        Debug.Log(mensaje);

        if (textoInfoBoss == null)
        {
            Debug.LogWarning("RepartoBoss: falta Texto Info Boss.");
            return;
        }

        if (panelInfoBoss != null)
            panelInfoBoss.SetActive(true);

        textoInfoBoss.text = mensaje;

        if (ocultarMensajeCoroutine != null)
            StopCoroutine(ocultarMensajeCoroutine);

        ocultarMensajeCoroutine =
            StartCoroutine(OcultarMensajeTrasEspera());
    }

    private IEnumerator OcultarMensajeTrasEspera()
    {
        yield return new WaitForSeconds(segundosMensaje);

        if (panelInfoBoss != null)
            panelInfoBoss.SetActive(false);

        ocultarMensajeCoroutine = null;
    }

    //Acceder a carta visual sin cambiar como funciona su reparto
    public CartaVisual ObtenerVisualCarta(int indice)
    {
        if (indice < 0 || indice >= visualesBoss.Count)
            return null;

        return visualesBoss[indice];
    }
}
