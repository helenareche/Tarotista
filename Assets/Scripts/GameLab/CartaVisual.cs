using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class CartaVisual : MonoBehaviour
{
    public TMP_Text texto;
    public Image fondo;

    [SerializeField] private BancoSprites banco;
    [SerializeField] private bool mostrarTextoSobreImagen = false;

    public Carta Carta { get; private set; }
    public Carta CartaOriginal { get; private set; }
    public bool BocaArriba { get; private set; }
    public bool SoloValor { get; private set; }

    private void Awake()
    {
        if (texto != null) texto.raycastTarget = false;
        if (fondo != null)
        {
            fondo.raycastTarget = true;
            fondo.preserveAspect = true;
        }
    }

    public void Configurar(Carta carta, bool bocaArriba)
    {
        Carta = carta;
        CartaOriginal = carta;
        BocaArriba = bocaArriba;
        SoloValor = false;
        Actualizar();
    }

    public void CambiarCartaTemporal(Carta nuevaCarta)
    {
        Carta = nuevaCarta;
        Actualizar();
    }

    public void RestaurarCartaOriginal()
    {
        Carta = CartaOriginal;
        Actualizar();
    }

    public void MostrarCara()      { BocaArriba = true;  SoloValor = false; Actualizar(); }
    public void MostrarReverso()   { BocaArriba = false; SoloValor = false; Actualizar(); }
    public void MostrarSoloValor() { BocaArriba = false; SoloValor = true;  Actualizar(); }
    public void Voltear()          { BocaArriba = !BocaArriba; SoloValor = false; Actualizar(); }
    private void Actualizar()
    {
        if (Carta == null) return;
        if (SoloValor)
        {
            Sprite reverso = banco != null ? banco.reverso : null;
            fondo.sprite = reverso;
            fondo.color = reverso != null ? new Color(0.75f, 0.75f, 0.75f) : Color.gray;

            if (texto != null)
            {
                texto.text = Carta.NombreValor + "\n?";
                texto.gameObject.SetActive(true);
            }
            return;
        }

        if (banco == null)
            Debug.LogWarning("CartaVisual sin BancoSprites asignado en " + name);

        Sprite sprite = null;
        if (banco != null)
            sprite = BocaArriba ? banco.Menor(Carta.Palo, Carta.Valor) : banco.reverso;

        if (sprite != null)
        {
            fondo.sprite = sprite;
            fondo.color = Color.white;
            if (texto != null)
            {
                texto.text = BocaArriba ? Carta.NombreValor + "\n" + Carta.Palo : "?";
                texto.gameObject.SetActive(mostrarTextoSobreImagen);
            }
            return;
        }

        // Plan B si falta la imagen
        fondo.sprite = null;
        if (texto != null) texto.gameObject.SetActive(true);

        if (BocaArriba)
        {
            texto.text = Carta.NombreValor + "\n" + Carta.Palo;
            fondo.color = ColorDelPalo(Carta.Palo);
        }
        else
        {
            texto.text = "?";
            fondo.color = Color.gray;
        }
    }

    private Color ColorDelPalo(Palo palo)
    {
        switch (palo)
        {
            case Palo.Llama: return new Color(1f, 0.5f, 0.3f);
            case Palo.Velo:  return new Color(0.6f, 0.7f, 1f);
            case Palo.Raiz:  return new Color(0.5f, 0.8f, 0.4f);
            default:         return new Color(0.7f, 0.5f, 0.8f);
        }
    }
}