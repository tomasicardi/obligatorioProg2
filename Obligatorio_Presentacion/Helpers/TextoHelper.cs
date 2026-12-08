using Obligatorio_Entidades;

namespace Obligatorio_Presentacion
{
    // Textos para mostrar los estados en pantalla ("En preparación" en vez de "EnPreparacion")
    internal static class TextoHelper
    {
        public static string Estado(EstadoUnidad estado)
        {
            switch (estado)
            {
                case EstadoUnidad.EnPreparacion: return "En preparación";
                case EstadoUnidad.EnMantenimiento: return "En mantenimiento";
                case EstadoUnidad.FueraDeServicio: return "Fuera de servicio";
                default: return estado.ToString();
            }
        }

        public static string Estado(EstadoContratacion estado)
        {
            switch (estado)
            {
                case EstadoContratacion.PendienteDeEntrega: return "Pendiente de entrega";
                case EstadoContratacion.Entregada: return "Entregada";
                case EstadoContratacion.Finalizada: return "Finalizada (devuelta)";
                default: return "Cancelada";
            }
        }

        public static string Hora(TimeSpan hora)
        {
            return hora.ToString(@"hh\:mm");
        }

        public static string Pesos(decimal importe)
        {
            return "$ " + importe.ToString("N2");
        }

        // Opciones de estado de unidad para los ComboBox
        public static List<Opcion> OpcionesEstadoUnidad(bool conTodos)
        {
            List<Opcion> opciones = new List<Opcion>();
            if (conTodos)
                opciones.Add(new Opcion("(Todos)", null));
            foreach (EstadoUnidad estado in Enum.GetValues(typeof(EstadoUnidad)))
                opciones.Add(new Opcion(Estado(estado), estado));
            return opciones;
        }
    }
}
