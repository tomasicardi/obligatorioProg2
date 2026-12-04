using Obligatorio_Entidades;
using Obligatorio_Negocio;

namespace Obligatorio_Presentacion
{
    // CU10 a CU15. El administrador ve todas; el cliente solo las suyas y no puede aceptar ni rechazar.
    public partial class FrmSolicitudes : Form
    {
        private ISolicitudServicio _solicitudServicio = new SolicitudServicio();
        private IClienteServicio _clienteServicio = new ClienteServicio();
        private Usuario _usuario;

        public FrmSolicitudes(Usuario usuario)
        {
            InitializeComponent();
            _usuario = usuario;

            List<Opcion> estados = new List<Opcion> { new Opcion("(Todos)", null) };
            foreach (EstadoSolicitud estado in Enum.GetValues(typeof(EstadoSolicitud)))
                estados.Add(new Opcion(estado.ToString(), estado));
            cboEstado.DataSource = estados;

            if (_usuario.EsAdministrador)
            {
                CargarClientes();
            }
            else
            {
                Text = "Mis solicitudes";
                lblCliente.Visible = false;
                cboCliente.Visible = false;
                btnAceptar.Visible = false;
                btnRechazar.Visible = false;
            }
            CargarSolicitudes();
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

        private void CargarSolicitudes()
        {
            try
            {
                int? clienteId = _usuario.EsAdministrador
                    ? (int?)((Opcion)cboCliente.SelectedItem)?.Valor
                    : _usuario.Cliente.Id;
                EstadoSolicitud? estado = (EstadoSolicitud?)((Opcion)cboEstado.SelectedItem)?.Valor;

                dgvSolicitudes.DataSource = _solicitudServicio.Buscar(clienteId, estado)
                    .Select(s => new
                    {
                        s.Id,
                        Evento = s.FechaEvento.ToShortDateString(),
                        Cliente = s.Cliente.Nombre,
                        Tipo = s.TipoEvento.Nombre,
                        s.Ubicacion,
                        Horario = $"{TextoHelper.Hora(s.HoraInicio)} a {TextoHelper.Hora(s.HoraFin)}",
                        Asistentes = s.AsistentesEstimados,
                        Equipamiento = string.Join(", ", s.Items.Select(i => $"{i.Cantidad} {i.Tipo.Nombre}")),
                        s.Estado
                    }).ToList();
                GrillaHelper.CambiarTitulo(dgvSolicitudes, "Evento", "Fecha evento");
                GrillaHelper.CambiarTitulo(dgvSolicitudes, "Tipo", "Tipo de evento");
                GrillaHelper.CambiarTitulo(dgvSolicitudes, "Ubicacion", "Ubicación");
            }
            catch (Exception ex)
            {
                MensajeHelper.MostrarError(ex);
            }
        }

        private Solicitud ObtenerSeleccionada()
        {
            int? id = GrillaHelper.ObtenerIdSeleccionado(dgvSolicitudes);
            if (id == null)
            {
                MensajeHelper.MostrarInfo("Seleccione una solicitud de la lista.");
                return null;
            }
            return _solicitudServicio.ObtenerPorId(id.Value);
        }

        private void BtnBuscar_Click(object sender, EventArgs e)
        {
            CargarSolicitudes();
        }

        private void BtnNueva_Click(object sender, EventArgs e)
        {
            FrmSolicitud frm = new FrmSolicitud(_usuario, null);
            if (frm.ShowDialog() == DialogResult.OK)
                CargarSolicitudes();
        }

        private void BtnModificar_Click(object sender, EventArgs e)
        {
            AbrirSeleccionada();
        }

        private void DgvSolicitudes_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
                AbrirSeleccionada();
        }

        // Si todavía se puede modificar se abre para editar; si no, solo para ver
        private void AbrirSeleccionada()
        {
            try
            {
                Solicitud solicitud = ObtenerSeleccionada();
                if (solicitud == null)
                    return;
                FrmSolicitud frm = new FrmSolicitud(_usuario, solicitud);
                if (frm.ShowDialog() == DialogResult.OK)
                    CargarSolicitudes();
            }
            catch (Exception ex)
            {
                MensajeHelper.MostrarError(ex);
            }
        }

        private void BtnAceptar_Click(object sender, EventArgs e)
        {
            try
            {
                Solicitud solicitud = ObtenerSeleccionada();
                if (solicitud == null)
                    return;
                if (!solicitud.PuedeModificarse)
                {
                    MensajeHelper.MostrarInfo($"La solicitud está {solicitud.Estado}: no se puede aceptar.");
                    return;
                }
                FrmAceptarSolicitud frm = new FrmAceptarSolicitud(solicitud);
                if (frm.ShowDialog() == DialogResult.OK)
                    CargarSolicitudes();
            }
            catch (Exception ex)
            {
                MensajeHelper.MostrarError(ex);
            }
        }

        private void BtnRechazar_Click(object sender, EventArgs e)
        {
            CambiarEstado(false);
        }

        private void BtnCancelarSolicitud_Click(object sender, EventArgs e)
        {
            CambiarEstado(true);
        }

        private void CambiarEstado(bool cancelar)
        {
            try
            {
                Solicitud solicitud = ObtenerSeleccionada();
                if (solicitud == null)
                    return;
                string accion = cancelar ? "cancelar" : "rechazar";
                if (!MensajeHelper.Confirmar($"¿Desea {accion} la solicitud {solicitud.Id} de {solicitud.Cliente.Nombre}?"))
                    return;

                if (cancelar)
                    _solicitudServicio.Cancelar(solicitud.Id);
                else
                    _solicitudServicio.Rechazar(solicitud.Id);

                MensajeHelper.MostrarInfo(cancelar ? "La solicitud fue cancelada." : "La solicitud fue rechazada.");
                CargarSolicitudes();
            }
            catch (Exception ex)
            {
                MensajeHelper.MostrarError(ex);
            }
        }
    }
}
