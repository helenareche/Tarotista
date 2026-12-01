using System;
using UnityEngine;

public enum TipoPosicion
{
    Pasado,
    Presente,
    Futuro
}

[Serializable]
public class PosicionCombate
{
    [SerializeField] private TipoPosicion tipo;

    public TipoPosicion Tipo
    {
        get { return tipo; }
    }

    public int Danio
    {
        get
        {
            switch (tipo)
            {
                case TipoPosicion.Pasado:
                    return 1;

                case TipoPosicion.Presente:
                    return 2;

                case TipoPosicion.Futuro:
                    return 3;

                default:
                    throw new ArgumentOutOfRangeException();
            }
        }
    }

    public PosicionCombate(TipoPosicion tipo)
    {
        this.tipo = tipo;
    }

    public ResultadoPosicion Resolver(
        Carta cartaJugador,
        Carta cartaBoss,
        ReglaBoss regla = ReglaBoss.Ninguna,
        bool cicloInvertido = false,
        int bonoPoderBoss = 0,
        bool invertirPorHabilidad = false)
    {
        return ResolutorPosicion.Resolver(
            cartaJugador,
            cartaBoss,
            Danio,
            regla,
            cicloInvertido,
            bonoPoderBoss,
            invertirPorHabilidad
        );
    }
}