namespace POOInstrumentosMusicales
{
    public abstract class InstrumentosMusicales
    {
        private string nombre;
        private string tipo;
        private string marca;
        
        public InstrumentosMusicales(string nombre, string tipo, string marca)
        {
            this.nombre = nombre;
            this.tipo = tipo;
            this.marca = marca;
        }
        public abstract void HacerSonido();

        public string GetNombre()
        {
            return nombre;
        }
        public string GetTipo()
        {
            return tipo;
        }
        public string GetMarca()
        {
            return marca;
        }
        public void Limpiar()
        {
            Console.WriteLine($"Limpiando el instrumento: {nombre}");
        }
    }
}
