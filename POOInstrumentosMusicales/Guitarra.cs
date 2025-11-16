namespace POOInstrumentosMusicales
{
    public class Guitarra : InstrumentosMusicales
    {
        private string marca;
        private int numeroCuerdas;
        public Guitarra(string marca, int numeroCuerdas)
        {
            this.marca = marca;
            this.numeroCuerdas = numeroCuerdas;
        }
        public override void HacerSonido()
        {
            Console.WriteLine($"La guitarra con marca {marca} y {numeroCuerdas} cuerdas hace un sonido vibrante.");
        }
    }
}
