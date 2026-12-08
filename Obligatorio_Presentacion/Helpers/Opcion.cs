namespace Obligatorio_Presentacion
{
    // Elemento para un ComboBox: lo que se muestra (Texto) y lo que se usa (Valor).
    // Sirve para opciones como "(Todos)", que no son un objeto de la base.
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
