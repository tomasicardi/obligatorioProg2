using Obligatorio_Entidades;
using Obligatorio_Negocio;

namespace Obligatorio_Presentacion
{
    // CU31: tipos de evento, modalidades de entrega/devolución y tipos de incidencia.
    // (Las características tienen su propia pantalla porque además tienen unidad de medida.)
    public partial class FrmCatalogos : Form
    {
        private ICatalogoServicio<TipoEvento> _eventoServicio = new TipoEventoServicio();
        private ICatalogoServicio<Modalidad> _modalidadServicio = new ModalidadServicio();
        private ICatalogoServicio<TipoIncidencia> _incidenciaServicio = new TipoIncidenciaServicio();
        private ItemCatalogo _itemEnEdicion; // null = nuevo

        public FrmCatalogos()
        {
            InitializeComponent();
            cboCatalogo.Items.Add("Tipos de evento");
            cboCatalogo.Items.Add("Modalidades de entrega y devolución");
            cboCatalogo.Items.Add("Tipos de incidencia");
            cboCatalogo.SelectedIndex = 0;
        }

        private void CargarItems()
        {
            try
            {
                dgvItems.DataSource = null;
                switch (cboCatalogo.SelectedIndex)
                {
                    case 0: dgvItems.DataSource = _eventoServicio.ObtenerTodos(); break;
                    case 1: dgvItems.DataSource = _modalidadServicio.ObtenerTodos(); break;
                    default: dgvItems.DataSource = _incidenciaServicio.ObtenerTodos(); break;
                }
            }
            catch (Exception ex)
            {
                MensajeHelper.MostrarError(ex);
            }
        }

        private void LimpiarFormulario()
        {
            _itemEnEdicion = null;
            txtNombre.Text = string.Empty;
            grpDatos.Text = "Nuevo";
        }

        private void CboCatalogo_SelectedIndexChanged(object sender, EventArgs e)
        {
            CargarItems();
            LimpiarFormulario();
        }

        private void DgvItems_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0)
                return;
            _itemEnEdicion = (ItemCatalogo)dgvItems.Rows[e.RowIndex].DataBoundItem;
            txtNombre.Text = _itemEnEdicion.Nombre;
            grpDatos.Text = "Modificar";
        }

        private void BtnNuevo_Click(object sender, EventArgs e)
        {
            LimpiarFormulario();
        }

        private void BtnGuardar_Click(object sender, EventArgs e)
        {
            try
            {
                int id = _itemEnEdicion?.Id ?? 0;
                switch (cboCatalogo.SelectedIndex)
                {
                    case 0: Guardar(_eventoServicio, new TipoEvento { Id = id, Nombre = txtNombre.Text }); break;
                    case 1: Guardar(_modalidadServicio, new Modalidad { Id = id, Nombre = txtNombre.Text }); break;
                    default: Guardar(_incidenciaServicio, new TipoIncidencia { Id = id, Nombre = txtNombre.Text }); break;
                }
                MensajeHelper.MostrarInfo("Se guardó correctamente.");
                CargarItems();
                LimpiarFormulario();
            }
            catch (Exception ex)
            {
                MensajeHelper.MostrarError(ex);
            }
        }

        // Alta si es nuevo (Id = 0), modificación si ya existe
        private void Guardar<T>(ICatalogoServicio<T> servicio, T item) where T : ItemCatalogo
        {
            if (item.Id == 0)
                servicio.Alta(item);
            else
                servicio.Modificar(item);
        }

        private void BtnEliminar_Click(object sender, EventArgs e)
        {
            ItemCatalogo seleccionado = GrillaHelper.ObtenerSeleccionado<ItemCatalogo>(dgvItems);
            if (seleccionado == null)
            {
                MensajeHelper.MostrarInfo("Seleccione un elemento de la lista.");
                return;
            }
            if (!MensajeHelper.Confirmar($"¿Desea eliminar {seleccionado.Nombre}?"))
                return;

            try
            {
                switch (cboCatalogo.SelectedIndex)
                {
                    case 0: _eventoServicio.Baja(seleccionado.Id); break;
                    case 1: _modalidadServicio.Baja(seleccionado.Id); break;
                    default: _incidenciaServicio.Baja(seleccionado.Id); break;
                }
                MensajeHelper.MostrarInfo("Se eliminó correctamente.");
                CargarItems();
                LimpiarFormulario();
            }
            catch (Exception ex)
            {
                MensajeHelper.MostrarError(ex);
            }
        }
    }
}
