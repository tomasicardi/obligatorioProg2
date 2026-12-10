using Obligatorio_Entidades;
using Obligatorio_Negocio;

namespace Obligatorio_Presentacion
{
    // CU16 a CU22 y CU29: desde acá se sigue todo el alquiler.
    // Asignar unidades -> Iniciar preparación -> Entrega -> Devolución, y los pagos en cualquier momento.
    // El cliente solo ve sus contrataciones y sus pagos (sin botones de acción).
    public partial class FrmContrataciones : Form
    {
        private IContratacionServicio _contratacionServicio = new ContratacionServicio();
        private IClienteServicio _clienteServicio = new ClienteServicio();
        private Usuario _usuario;
        private Contratacion _seleccionada;

        public FrmContrataciones(Usuario usuario)
        {
            InitializeComponent();
            _usuario = usuario;

            if (_usuario.EsAdministrador)
            {
                CargarClientes();
            }
            else
            {
                Text = "Mis contrataciones";
                lblCliente.Visible = false;
                cboCliente.Visible = false;
                btnBuscar.Visible = false;
                btnAsignar.Visible = false;
                btnPreparar.Visible = false;
                btnSustituir.Visible = false;
                btnEntrega.Visible = false;
                btnDevolucion.Visible = false;
                btnPagos.Location = btnAsignar.Location;
                btnPagos.Text = "Ver pagos";
            }
            CargarContrataciones();
        }

        private void CargarClientes()
        {
            try
            {
                List<Opcion> clientes = new List<Opcion> { new Opcion("(Todos)", null) };
                clientes.AddRange(_clienteServicio.Buscar("").Select(c => new Opcion(c.Nombre, c.Id)));
                cboCliente.DataSource = clientes;
            }
            catch (Exception ex)
            {
                MensajeHelper.MostrarError(ex);
            }
        }

        private void CargarContrataciones()
        {
            try
            {
                int? idAnterior = _seleccionada?.Id;
                int? clienteId = _usuario.EsAdministrador
                    ? (int?)((Opcion)cboCliente.SelectedItem)?.Valor
                    : _usuario.Cliente.Id;

                dgvContrataciones.DataSource = _contratacionServicio.Buscar(clienteId)
                    .Select(c => new
                    {
                        c.Id,
                        c.Cliente,
                        Desde = c.FechaDesde.ToShortDateString(),
                        Hasta = c.FechaHasta.ToShortDateString(),
                        Estado = TextoHelper.Estado(c.Estado),
                        Total = TextoHelper.Pesos(c.CalcularTotal()),
                        Saldo = TextoHelper.Pesos(c.CalcularSaldo())
                    }).ToList();

                // Se vuelve a seleccionar la que estaba elegida antes de recargar
                if (idAnterior.HasValue)
                {
                    foreach (DataGridViewRow fila in dgvContrataciones.Rows)
                    {
                        if ((int)fila.Cells["Id"].Value == idAnterior.Value)
                        {
                            dgvContrataciones.CurrentCell = fila.Cells["Cliente"];
                            break;
                        }
                    }
                }
                MostrarDetalle();
            }
            catch (Exception ex)
            {
                MensajeHelper.MostrarError(ex);
            }
        }

        private void DgvContrataciones_SelectionChanged(object sender, EventArgs e)
        {
            MostrarDetalle();
        }

        // Muestra a la derecha los ítems y las unidades asignadas de la contratación elegida
        private void MostrarDetalle()
        {
            int? id = GrillaHelper.ObtenerIdSeleccionado(dgvContrataciones);
            if (id == null)
            {
                _seleccionada = null;
                lblDetalle.Text = "Seleccione una contratación.";
                dgvItems.DataSource = null;
                dgvAsignaciones.DataSource = null;
                return;
            }

            try
            {
                _seleccionada = _contratacionServicio.ObtenerPorId(id.Value);
                Solicitud solicitud = _seleccionada.Solicitud;
                string entrega = _seleccionada.Entrega != null ? $"Entregada el {_seleccionada.Entrega.Fecha:g}. " : "";
                string devolucion = _seleccionada.Devolucion != null ? $"Devuelta el {_seleccionada.Devolucion.Fecha:g}." : "";
                lblDetalle.Text = $"Contratación {_seleccionada.Id} - {_seleccionada.Cliente} - {TextoHelper.Estado(_seleccionada.Estado)}" + Environment.NewLine +
                                  $"{solicitud.TipoEvento.Nombre} en {solicitud.Ubicacion}, {_seleccionada.Dias} día(s)" + Environment.NewLine +
                                  entrega + devolucion;

                dgvItems.DataSource = _seleccionada.Items.Select(i => new
                {
                    Tipo = i.Tipo.Nombre,
                    i.Cantidad,
                    Precio = TextoHelper.Pesos(i.PrecioDiario),
                    Importe = TextoHelper.Pesos(i.CalcularImporte(_seleccionada.Dias)),
                    Asignadas = i.Tipo.Individualizable ? $"{i.CantidadAsignada} de {i.Cantidad}" : "(por cantidad)"
                }).ToList();
                GrillaHelper.CambiarTitulo(dgvItems, "Precio", "Precio diario");

                dgvAsignaciones.DataSource = _seleccionada.Items
                    .SelectMany(i => i.Asignaciones)
                    .Select(a => new
                    {
                        Unidad = a.Unidad.ToString(),
                        Estado = TextoHelper.Estado(a.Unidad.Estado),
                        Asignada = a.Fecha.ToShortDateString(),
                        Vigente = a.Vigente ? "Sí" : "No (sustituida)",
                        Motivo = a.MotivoSustitucion
                    }).ToList();

                ActualizarBotones();
            }
            catch (Exception ex)
            {
                MensajeHelper.MostrarError(ex);
            }
        }

        // Cada botón se habilita solo en la etapa del alquiler en la que tiene sentido
        private void ActualizarBotones()
        {
            bool pendiente = _seleccionada.Estado == EstadoContratacion.PendienteDeEntrega;
            btnAsignar.Enabled = pendiente;
            btnPreparar.Enabled = pendiente;
            btnSustituir.Enabled = pendiente && _seleccionada.AsignacionesVigentes().Count > 0;
            btnEntrega.Enabled = pendiente;
            btnDevolucion.Enabled = _seleccionada.Estado == EstadoContratacion.Entregada;
            btnPagos.Enabled = true;
        }

        private bool HaySeleccionada()
        {
            if (_seleccionada == null)
            {
                MensajeHelper.MostrarInfo("Seleccione una contratación de la lista.");
                return false;
            }
            return true;
        }

        private void BtnBuscar_Click(object sender, EventArgs e)
        {
            CargarContrataciones();
        }

        private void BtnAsignar_Click(object sender, EventArgs e)
        {
            if (!HaySeleccionada())
                return;
            new FrmAsignarUnidades(_seleccionada).ShowDialog();
            CargarContrataciones(); // aunque se cierre con "Cerrar" pudo haber asignado algunas
        }

        private void BtnPreparar_Click(object sender, EventArgs e)
        {
            if (!HaySeleccionada())
                return;
            try
            {
                _contratacionServicio.IniciarPreparacion(_seleccionada.Id);
                MensajeHelper.MostrarInfo("Las unidades asignadas pasaron a En preparación.");
                CargarContrataciones();
            }
            catch (Exception ex)
            {
                MensajeHelper.MostrarError(ex);
            }
        }

        private void BtnSustituir_Click(object sender, EventArgs e)
        {
            if (!HaySeleccionada())
                return;
            if (new FrmSustituirUnidad(_seleccionada).ShowDialog() == DialogResult.OK)
                CargarContrataciones();
        }

        private void BtnEntrega_Click(object sender, EventArgs e)
        {
            if (!HaySeleccionada())
                return;
            if (new FrmEntrega(_seleccionada).ShowDialog() == DialogResult.OK)
                CargarContrataciones();
        }

        private void BtnDevolucion_Click(object sender, EventArgs e)
        {
            if (!HaySeleccionada())
                return;
            if (new FrmDevolucion(_seleccionada).ShowDialog() == DialogResult.OK)
                CargarContrataciones();
        }

        private void BtnPagos_Click(object sender, EventArgs e)
        {
            if (!HaySeleccionada())
                return;
            new FrmPagos(_seleccionada, !_usuario.EsAdministrador).ShowDialog();
            CargarContrataciones();
        }
    }
}
