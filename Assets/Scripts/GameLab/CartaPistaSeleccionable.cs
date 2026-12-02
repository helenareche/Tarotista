
using UnityEngine;
using UnityEngine.EventSystems;

public class CartaPistaSeleccionable : MonoBehaviour, IPointerClickHandler
{
    private RepartoBoss repartoBoss;
    private int indice;

    public void Configurar(RepartoBoss reparto, int indiceCarta)
    {
        repartoBoss = reparto;
        indice = indiceCarta;
    }

    public void OnPointerClick(PointerEventData eventData)
    {
        if (repartoBoss == null)
            return;

        if (CombateManager.Instancia != null &&
            CombateManager.Instancia.IntentarAplicarTrucoDeManos(indice))
        {
            return;
        }

        BossData boss = GameManager.Instance != null
            ? GameManager.Instance.bossActual
            : null;

        if (boss != null && boss.regla == ReglaBoss.EleccionEnamorados)
        {
            repartoBoss.SeleccionarCartaEnamorados(indice);
            return;
        }

        repartoBoss.SeleccionarSegundaPista(indice);
    }
}
