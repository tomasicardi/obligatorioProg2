using Obligatorio_Entidades;
using Obligatorio_Negocio;

namespace Obligatorio_Presentacion
{
    // CU17: se eligen las unidades concretas (por código de serie) para cada tipo individualizado
    public partial class FrmAsignarUnidades : Form
    {
        private IContratacionServicio _contratacionServicio = new ContratacionServicio();
        private Contratacion _contratacion;

        public FrmAsignarUnidades(Contratacion contratacion)
        {
            InitializeComponent();
            _contratacion = contratacion;
            Text = $"Asignar unidades - contratación {contratacion.Id}";
            // Solo aparecen los tipos que se manejan por unidad
            cboTipo.DataSource = contratacion.Items.Where(i => i.Tipo.Individualizable).Select(i => i.Tipo).ToList();
        }

        private void CboTipo_SelectedIndexChanged(object sender, EventArgs e)
        {
            CargarUnidadesLibres();
        }

        private void CargarUnidadesLibres()
        {
            clbUnidades.Items.Clear();
            TipoEquipamiento tipo = cboTipo.SelectedItem as TipoEquipamiento;
            if (tipo == null)
                return;

            try
            {
                // Se vuelve a leer para tener las asignaciones al día
                _contratacion = _contratacionServicio.ObtenerPorId(_contratacion.Id);
                ItemContratacion item = _contratacion.Items.First(i => i.Tipo.Id == tipo.Id);
                lblFaltan.Text = $"Contratadas: {item.Cantidad} - Asignadas: {item.CantidadAsignada} - Faltan: {item.CantidadPendiente}";

                foreach (Unidad unidad in _contratacionServicio.ObtenerUnidadesLibres(_contratacion.Id, tipo.Id))
                    clbUnidades.Items.Add(unidad);
            }
            catch (Exception ex)
            {
                MensajeHelper.MostrarError(ex);
            }
        }

        private void BtnAsignar_Click(object sender, EventArgs e)
        {
            TipoEquipamiento tipo = cboTipo.SelectedItem as TipoEquipamiento;
            if (tipo == null)
                return;
            if (clbUnidades.CheckedItems.Count == 0)
            {
                MensajeHelper.MostrarInfo("Marque las unidades que quiere asignar.");
                return;
            }

            try
            {
                List<int> ids = clbUnidades.CheckedItems.Cast<Unidad>().Select(u => u.Id).ToList();
                _contratacionServicio.AsignarUnidades(_contratacion.Id, tipo.Id, ids);
                MensajeHelper.MostrarInfo($"Se asignaron {ids.Count} unidad(es). Quedaron Reservadas.");
                CargarUnidadesLibres();
            }
            catch (Exception ex)
            {
                MensajeHelper.MostrarError(ex);
            }
        }

        private void BtnCerrar_Click(object sender, EventArgs e)
        {
            Close();
        }
    }
}
