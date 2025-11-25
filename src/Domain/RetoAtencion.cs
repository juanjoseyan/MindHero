namespace MindHero.Domain
{
    public class RetoAtencion : RetoCognitivo
    {
        public RetoAtencion(string dificultad) : base("Atención", dificultad, xpBase: 12) { }

        public override int CalcularXP(int intentosRestantes)
        {
            var penalizacion = intentosRestantes <= 1 ? 3 : 0;
            var multiplicador = Dificultad switch
            {
                "Facil" => 1,
                "Medio" => 2,
                _ => 4
            };

            return (XPBase * multiplicador) - penalizacion;
        }
    }
}
