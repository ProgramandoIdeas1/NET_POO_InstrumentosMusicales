namespace POOInstrumentosMusicales
{
    public abstract class Teclado : InstrumentosMusicales
    {
        private decimal precio;
        public Teclado(decimal precio)
        {
            this.precio = precio;
        }

        public override void HacerSonido()
        {
            Console.WriteLine($"El teclado hace un sonido melodioso, que me costo {precio} pesos.");
        }
    }
}
