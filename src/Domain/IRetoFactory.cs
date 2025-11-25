namespace MindHero.Domain
{
    public interface IRetoFactory
    {
        RetoCognitivo CrearReto(TipoReto tipo, string dificultad);
    }
}
