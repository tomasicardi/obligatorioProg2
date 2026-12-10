namespace Obligatorio_Presentacion
{
    
    internal class Opcion
    {
        public string Texto { get; set; }
        public object Valor { get; set; }

        public Opcion(string texto, object valor)
        {
            Texto = texto;
            Valor = valor;
        }

        public override string ToString() => Texto;
    }
}
