using System;

namespace MindHero.Domain
{
    public class RetoFactory : IRetoFactory
    {
        public RetoCognitivo CrearReto(TipoReto tipo, string dificultad)
        {
            return tipo switch
            {
                TipoReto.Memoria => new RetoMemoria(dificultad),
                TipoReto.Atencion => new RetoAtencion(dificultad),
                _ => throw new ArgumentOutOfRangeException(nameof(tipo), tipo, "Tipo de reto no soportado")
            };
        }
    }
}
