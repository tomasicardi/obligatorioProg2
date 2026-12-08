using Obligatorio_Entidades;
using Obligatorio_Negocio;

namespace Obligatorio_Presentacion
{
    // Catálogo de características (Potencia, Luminosidad, Largo, etc.)
    public partial class FrmCaracteristicas : Form
    {
        private ICatalogoServicio<Caracteristica> _caracteristicaServicio = new CaracteristicaServicio();
        private Caracteristica _caracteristicaEnEdicion; // null = nueva

        public FrmCaracteristicas()
        {
            InitializeComponent();
            CargarCaracteristicas();
            LimpiarFormulario();
        }

        private void CargarCaracteristicas()
        {
            try
            {
                dgvCaracteristicas.DataSource = null;
                dgvCaracteristicas.DataSource = _caracteristicaServicio.ObtenerTodos();
                // La columna Unidad aparece primero (es de la clase hija); se ordenan: Id, Nombre, Unidad
                if (dgvCaracteristicas.Columns.Contains("Unidad"))
                {
                    dgvCaracteristicas.Columns["Id"].DisplayIndex = 0;
                    dgvCaracteristicas.Columns["Nombre"].DisplayIndex = 1;
                    dgvCaracteristicas.Columns["Unidad"].DisplayIndex = 2;
                    dgvCaracteristicas.Columns["Unidad"].HeaderText = "Unidad de medida";
                }
            }
            catch (Exception ex)
            {
                MensajeHelper.MostrarError(ex);
            }
        }

        private void LimpiarFormulario()
        {
            _caracteristicaEnEdicion = null;
            txtNombre.Text = string.Empty;
            txtUnidad.Text = string.Empty;
            grpDatos.Text = "Nueva característica";
        }

        private void DgvCaracteristicas_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0)
                return;

            _caracteristicaEnEdicion = (Caracteristica)dgvCaracteristicas.Rows[e.RowIndex].DataBoundItem;
            txtNombre.Text = _caracteristicaEnEdicion.Nombre;
            txtUnidad.Text = _caracteristicaEnEdicion.Unidad;
            grpDatos.Text = "Modificar característica";
        }

        private void BtnNuevo_Click(object sender, EventArgs e)
        {
            LimpiarFormulario();
        }

        private void BtnGuardar_Click(object sender, EventArgs e)
        {
            try
            {
                Caracteristica caracteristica = new Caracteristica { Nombre = txtNombre.Text, Unidad = txtUnidad.Text };

                if (_caracteristicaEnEdicion == null)
                {
                    _caracteristicaServicio.Alta(caracteristica);
                }
                else
                {
                    caracteristica.Id = _caracteristicaEnEdicion.Id;
                    _caracteristicaServicio.Modificar(caracteristica);
                }

                MensajeHelper.MostrarInfo("La característica fue guardada correctamente.");
                CargarCaracteristicas();
                LimpiarFormulario();
            }
            catch (Exception ex)
            {
                MensajeHelper.MostrarError(ex);
            }
        }

        private void BtnEliminar_Click(object sender, EventArgs e)
        {
            Caracteristica seleccionada = GrillaHelper.ObtenerSeleccionado<Caracteristica>(dgvCaracteristicas);
            if (seleccionada == null)
            {
                MensajeHelper.MostrarInfo("Seleccione una característica de la lista.");
                return;
            }

            if (!MensajeHelper.Confirmar($"¿Desea eliminar la característica {seleccionada.Nombre}?"))
                return;

            try
            {
                _caracteristicaServicio.Baja(seleccionada.Id);
                MensajeHelper.MostrarInfo("La característica fue eliminada.");
                CargarCaracteristicas();
                LimpiarFormulario();
            }
            catch (Exception ex)
            {
                MensajeHelper.MostrarError(ex);
            }
        }
    }
}
