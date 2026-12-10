using Obligatorio_Entidades;
using Obligatorio_Negocio;

namespace Obligatorio_Presentacion
{
    // CU19 y CU20: devolución con sus incidencias (daño, faltante, requiere mantenimiento) y cargos adicionales.
    // Las unidades vuelven a Disponible, salvo las que tienen incidencia.
    public partial class FrmDevolucion : Form
    {
        private IDevolucionServicio _devolucionServicio = new DevolucionServicio();
        private ICatalogoServicio<Modalidad> _modalidadServicio = new ModalidadServicio();
        private ICatalogoServicio<TipoIncidencia> _tipoIncidenciaServicio = new TipoIncidenciaServicio();
        private Contratacion _contratacion;
        private List<TipoIncidencia> _tiposIncidencia = new List<TipoIncidencia>();
        private List<Incidencia> _incidencias = new List<Incidencia>();

        public FrmDevolucion(Contratacion contratacion)
        {
            InitializeComponent();
            _contratacion = contratacion;
            Text = $"Registrar devolución - contratación {contratacion.Id}";
            dtpFecha.Value = DateTime.Now;

            try
            {
                cboModalidad.DataSource = _modalidadServicio.ObtenerTodos();
                _tiposIncidencia = _tipoIncidenciaServicio.ObtenerTodos();
            }
            catch (Exception ex)
            {
                MensajeHelper.MostrarError(ex);
            }

            // En el combo "Equipo" va cada unidad asignada y cada tipo que se alquiló por cantidad.
            // El Valor de la opción es la Unidad o el TipoEquipamiento.
            List<Opcion> equipos = new List<Opcion>();
            foreach (Asignacion asignacion in contratacion.AsignacionesVigentes())
                equipos.Add(new Opcion(asignacion.Unidad.ToString(), asignacion.Unidad));
            foreach (ItemContratacion item in contratacion.Items.Where(i => !i.Tipo.Individualizable))
                equipos.Add(new Opcion($"{item.Tipo.Nombre} (se alquilaron {item.Cantidad})", item.Tipo));
            cboEquipo.DataSource = equipos;

            MostrarIncidencias();
        }

        // Para una unidad la cantidad es 1. "Requiere mantenimiento" solo aplica a unidades.
        private void CboEquipo_SelectedIndexChanged(object sender, EventArgs e)
        {
            Opcion opcion = cboEquipo.SelectedItem as Opcion;
            if (opcion == null)
                return;

            bool esUnidad = opcion.Valor is Unidad;
            nudCantidad.Value = 1;
            nudCantidad.Enabled = !esUnidad;
            cboTipoIncidencia.DataSource = _tiposIncidencia
                .Where(t => esUnidad || t.Id != TipoIncidencia.REQUIERE_MANTENIMIENTO)
                .ToList();
        }

        private void BtnAgregar_Click(object sender, EventArgs e)
        {
            Opcion opcion = cboEquipo.SelectedItem as Opcion;
            TipoIncidencia tipoIncidencia = cboTipoIncidencia.SelectedItem as TipoIncidencia;
            if (opcion == null || tipoIncidencia == null)
            {
                MensajeHelper.MostrarInfo("Elija el equipo y el tipo de incidencia.");
                return;
            }

            Incidencia incidencia = new Incidencia
            {
                TipoIncidencia = tipoIncidencia,
                Unidad = opcion.Valor as Unidad,
                Tipo = opcion.Valor as TipoEquipamiento,
                Cantidad = (int)nudCantidad.Value,
                Descripcion = txtDescripcion.Text.Trim()
            };
            if (nudCargo.Value > 0)
            {
                incidencia.Cargo = new CargoAdicional
                {
                    Monto = nudCargo.Value,
                    Concepto = txtConcepto.Text.Trim(),
                    Fecha = DateTime.Today
                };
            }

            _incidencias.Add(incidencia);
            MostrarIncidencias();
            txtDescripcion.Text = string.Empty;
            txtConcepto.Text = string.Empty;
            nudCargo.Value = 0;
        }

        private void BtnQuitar_Click(object sender, EventArgs e)
        {
            if (dgvIncidencias.CurrentRow == null)
                return;
            _incidencias.RemoveAt(dgvIncidencias.CurrentRow.Index);
            MostrarIncidencias();
        }

        private void MostrarIncidencias()
        {
            dgvIncidencias.DataSource = _incidencias.Select(i => new
            {
                i.Equipamiento,
                Tipo = i.TipoIncidencia.Nombre,
                i.Cantidad,
                Descripcion = i.Descripcion,
                Cargo = i.Cargo != null ? TextoHelper.Pesos(i.Cargo.Monto) : "-"
            }).ToList();
            GrillaHelper.CambiarTitulo(dgvIncidencias, "Descripcion", "Descripción");
        }

        private void BtnRegistrar_Click(object sender, EventArgs e)
        {
            string pregunta = _incidencias.Count == 0
                ? "¿Registrar la devolución sin incidencias? Todas las unidades vuelven a Disponible."
                : $"¿Registrar la devolución con {_incidencias.Count} incidencia(s)?";
            if (!MensajeHelper.Confirmar(pregunta))
                return;

            try
            {
                Devolucion devolucion = new Devolucion
                {
                    Fecha = dtpFecha.Value,
                    Modalidad = cboModalidad.SelectedItem as Modalidad,
                    Observaciones = txtObservaciones.Text.Trim(),
                    Incidencias = _incidencias
                };
                _devolucionServicio.Registrar(_contratacion.Id, devolucion);

                decimal cargos = _incidencias.Where(i => i.Cargo != null).Sum(i => i.Cargo.Monto);
                string mensaje = "La devolución fue registrada.";
                if (cargos > 0)
                    mensaje += $" Se agregaron cargos adicionales por {TextoHelper.Pesos(cargos)}.";
                MensajeHelper.MostrarInfo(mensaje);
                DialogResult = DialogResult.OK;
                Close();
            }
            catch (Exception ex)
            {
                MensajeHelper.MostrarError(ex);
            }
        }

        private void BtnCancelar_Click(object sender, EventArgs e)
        {
            DialogResult = DialogResult.Cancel;
            Close();
        }
    }
}
