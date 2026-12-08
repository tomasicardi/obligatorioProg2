using Obligatorio_Entidades;
using Obligatorio_Negocio;

namespace Obligatorio_Presentacion
{
    // CU30: la unidad entra en mantenimiento y al finalizarlo vuelve a Disponible o queda Fuera de servicio
    public partial class FrmMantenimientos : Form
    {
        private IEquipamientoServicio _equipamientoServicio = new EquipamientoServicio();

        public FrmMantenimientos()
        {
            InitializeComponent();
            cboTipo.DataSource = Enum.GetValues(typeof(TipoMantenimiento));
            CargarUnidades();
            CargarMantenimientos();
        }

        // Se puede mandar a mantenimiento una unidad Disponible o Fuera de servicio
        private void CargarUnidades()
        {
            try
            {
                List<Unidad> unidades = _equipamientoServicio.BuscarUnidades(null, null, EstadoUnidad.Disponible);
                unidades.AddRange(_equipamientoServicio.BuscarUnidades(null, null, EstadoUnidad.FueraDeServicio));
                cboUnidad.DataSource = unidades.OrderBy(u => u.CodigoSerie).ToList();
            }
            catch (Exception ex)
            {
                MensajeHelper.MostrarError(ex);
            }
        }

        private void CargarMantenimientos()
        {
            try
            {
                dgvMantenimientos.DataSource = _equipamientoServicio.BuscarMantenimientos(null, chkSoloAbiertos.Checked)
                    .Select(m => new
                    {
                        m.Id,
                        Unidad = m.Unidad.ToString(),
                        m.Tipo,
                        Inicio = m.FechaInicio.ToShortDateString(),
                        Fin = m.FechaFin.HasValue ? m.FechaFin.Value.ToShortDateString() : "(abierto)",
                        m.Motivo,
                        m.Resultado,
                        Costo = m.Costo.HasValue ? TextoHelper.Pesos(m.Costo.Value) : ""
                    }).ToList();
            }
            catch (Exception ex)
            {
                MensajeHelper.MostrarError(ex);
            }
        }

        private void ChkSoloAbiertos_CheckedChanged(object sender, EventArgs e)
        {
            CargarMantenimientos();
        }

        private void BtnRegistrar_Click(object sender, EventArgs e)
        {
            try
            {
                Mantenimiento mantenimiento = new Mantenimiento
                {
                    Unidad = cboUnidad.SelectedItem as Unidad,
                    Tipo = (TipoMantenimiento)cboTipo.SelectedItem,
                    FechaInicio = dtpFecha.Value.Date,
                    Motivo = txtMotivo.Text
                };
                _equipamientoServicio.RegistrarMantenimiento(mantenimiento);
                MensajeHelper.MostrarInfo("El mantenimiento fue registrado y la unidad pasó a En mantenimiento.");
                txtMotivo.Text = string.Empty;
                CargarUnidades();
                CargarMantenimientos();
            }
            catch (Exception ex)
            {
                MensajeHelper.MostrarError(ex);
            }
        }

        private void BtnFinalizar_Click(object sender, EventArgs e)
        {
            int? id = GrillaHelper.ObtenerIdSeleccionado(dgvMantenimientos);
            if (id == null)
            {
                MensajeHelper.MostrarInfo("Seleccione un mantenimiento de la lista.");
                return;
            }

            try
            {
                _equipamientoServicio.FinalizarMantenimiento(id.Value, dtpFin.Value.Date, txtTrabajo.Text, txtResultado.Text,
                                                             nudCosto.Value, chkOperativa.Checked);
                MensajeHelper.MostrarInfo(chkOperativa.Checked
                    ? "Mantenimiento finalizado. La unidad volvió a Disponible."
                    : "Mantenimiento finalizado. La unidad quedó Fuera de servicio.");
                txtTrabajo.Text = string.Empty;
                txtResultado.Text = string.Empty;
                nudCosto.Value = 0;
                CargarUnidades();
                CargarMantenimientos();
            }
            catch (Exception ex)
            {
                MensajeHelper.MostrarError(ex);
            }
        }
    }
}
