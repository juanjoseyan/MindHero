namespace MindHero.Domain
{
    public class RetoMemoria : RetoCognitivo
    {
        public RetoMemoria(string dificultad) : base("Memoria", dificultad, xpBase: 10) { }

        public override int CalcularXP(int intentosRestantes)
        {
            var multiplicador = Dificultad switch
            {
                "Facil" => 1,
                "Medio" => 2,
                _ => 3
            };

            return XPBase * multiplicador + (intentosRestantes * 2);
        }
    }
}
