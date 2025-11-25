namespace MindHero.Domain
{
    public abstract class RetoCognitivo
    {
        public string Nombre { get; }
        public string Dificultad { get; }
        public int XPBase { get; }

        protected RetoCognitivo(string nombre, string dificultad, int xpBase)
        {
            Nombre = nombre;
            Dificultad = dificultad;
            XPBase = xpBase;
        }

        public abstract int CalcularXP(int intentosRestantes);
    }
}
