namespace Obligatorio_Presentacion
{
    internal static class GrillaHelper
    {
        public static void OcultarColumna(DataGridView grilla, string nombreColumna)
        {
            if (grilla.Columns.Contains(nombreColumna))
                grilla.Columns[nombreColumna].Visible = false;
        }

        public static void CambiarTitulo(DataGridView grilla, string nombreColumna, string titulo)
        {
            if (grilla.Columns.Contains(nombreColumna))
                grilla.Columns[nombreColumna].HeaderText = titulo;
        }

        public static T ObtenerSeleccionado<T>(DataGridView grilla) where T : class
        {
            if (grilla.SelectedRows.Count == 0)
                return null;
            return grilla.SelectedRows[0].DataBoundItem as T;
        }

        // Para las grillas que muestran una columna "Id": devuelve el Id de la fila seleccionada
        public static int? ObtenerIdSeleccionado(DataGridView grilla)
        {
            if (grilla.CurrentRow == null || !grilla.Columns.Contains("Id"))
                return null;
            object valor = grilla.CurrentRow.Cells["Id"].Value;
            return valor == null ? null : (int)valor;
        }
    }
}
