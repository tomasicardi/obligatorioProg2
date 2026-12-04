using Obligatorio_Entidades;
using Obligatorio_Negocio;

namespace Obligatorio_Presentacion
{
    // Alta y modificación de una solicitud (CU10 y CU11).
    // Si la solicitud ya fue resuelta (aceptada, rechazada o cancelada) se muestra solo para consultar.
    public partial class FrmSolicitud : Form
    {
        private ISolicitudServicio _solicitudServicio = new SolicitudServicio();
        private IClienteServicio _clienteServicio = new ClienteServicio();
        private ITipoEquipamientoServicio _tipoServicio = new TipoEquipamientoServicio();
        private ICatalogoServicio<TipoEvento> _eventoServicio = new TipoEventoServicio();
        private IDisponibilidadServicio _disponibilidadServicio = new DisponibilidadServicio();
        private Usuario _usuario;
        private Solicitud _solicitud;
        private List<ItemSolicitud> _items = new List<ItemSolicitud>();

        public FrmSolicitud(Usuario usuario, Solicitud solicitud)
        {
            InitializeComponent();
            _usuario = usuario;
            _solicitud = solicitud;
            dtpHoraInicio.CustomFormat = "HH:mm";
            dtpHoraInicio.Format = DateTimePickerFormat.Custom;
            dtpHoraFin.CustomFormat = "HH:mm";
            dtpHoraFin.Format = DateTimePickerFormat.Custom;
            CargarCombos();

            if (_solicitud == null)
            {
                Text = "Nueva solicitud";
                dtpFechaEvento.Value = DateTime.Today.AddDays(7);
                dtpHoraInicio.Value = DateTime.Today.AddHours(20);
                dtpHoraFin.Value = DateTime.Today.AddHours(23);
            }
            else
            {
                CargarDatos();
                if (!_solicitud.PuedeModificarse)
                    SoloLectura();
                else
                    Text = $"Modificar solicitud {_solicitud.Id}";
            }
            MostrarItems();
        }

        private void CargarCombos()
        {
            try
            {
                if (_usuario.EsAdministrador)
                {
                    cboCliente.DataSource = _clienteServicio.Buscar("").Where(c => c.Activo).ToList();
                }
                else
                {
                    // El cliente solo puede pedir para sí mismo
                    cboCliente.DataSource = new List<Cliente> { _usuario.Cliente };
                    cboCliente.Enabled = false;
                }
                cboTipoEvento.DataSource = _eventoServicio.ObtenerTodos();
                cboTipoEquipo.DataSource = _tipoServicio.ObtenerTodos();
            }
            catch (Exception ex)
            {
                MensajeHelper.MostrarError(ex);
            }
        }

        private void CargarDatos()
        {
            SeleccionarPorId(cboCliente, _solicitud.Cliente.Id);
            SeleccionarPorId(cboTipoEvento, _solicitud.TipoEvento.Id);
            dtpFechaEvento.Value = _solicitud.FechaEvento;
            dtpHoraInicio.Value = DateTime.Today.Add(_solicitud.HoraInicio);
            dtpHoraFin.Value = DateTime.Today.Add(_solicitud.HoraFin);
            txtUbicacion.Text = _solicitud.Ubicacion;
            nudAsistentes.Value = Math.Max(1, _solicitud.AsistentesEstimados);
            _items = _solicitud.Items.ToList();
        }

        // Busca en el combo el elemento con ese Id (sirve para clientes y tipos de evento)
        private void SeleccionarPorId(ComboBox combo, int id)
        {
            foreach (object item in combo.Items)
            {
                if ((item is Cliente c && c.Id == id) || (item is ItemCatalogo i && i.Id == id))
                {
                    combo.SelectedItem = item;
                    return;
                }
            }
            // Si el cliente ya no está en la lista (por ejemplo, se desactivó) se agrega para mostrarlo
            if (combo == cboCliente)
            {
                List<Cliente> lista = ((List<Cliente>)cboCliente.DataSource).ToList();
                lista.Add(_solicitud.Cliente);
                cboCliente.DataSource = lista;
                cboCliente.SelectedItem = _solicitud.Cliente;
            }
        }

        private void SoloLectura()
        {
            Text = $"Solicitud {_solicitud.Id} ({_solicitud.Estado}) - solo consulta";
            foreach (Control control in Controls)
                control.Enabled = false;
            grpEquipamiento.Enabled = true;
            foreach (Control control in grpEquipamiento.Controls)
                control.Enabled = control == dgvItems;
            btnCancelar.Enabled = true;
            btnCancelar.Text = "Cerrar";
        }

        private void MostrarItems()
        {
            dgvItems.DataSource = _items.Select(i => new { Tipo = i.Tipo.Nombre, i.Cantidad }).ToList();
        }

        private void BtnAgregar_Click(object sender, EventArgs e)
        {
            TipoEquipamiento tipo = cboTipoEquipo.SelectedItem as TipoEquipamiento;
            if (tipo == null)
                return;
            ItemSolicitud existente = _items.FirstOrDefault(i => i.Tipo.Id == tipo.Id);
            if (existente != null)
                existente.Cantidad = (int)nudCantidad.Value; // si ya estaba, se actualiza la cantidad
            else
                _items.Add(new ItemSolicitud { Tipo = tipo, Cantidad = (int)nudCantidad.Value });
            MostrarItems();
        }

        private void BtnQuitar_Click(object sender, EventArgs e)
        {
            if (dgvItems.CurrentRow == null)
                return;
            _items.RemoveAt(dgvItems.CurrentRow.Index);
            MostrarItems();
        }

        // Verifica para la fecha del evento (al aceptar se puede elegir un período más largo)
        private void BtnVerificar_Click(object sender, EventArgs e)
        {
            try
            {
                if (_items.Count == 0)
                {
                    MensajeHelper.MostrarInfo("Agregue al menos un tipo de equipamiento.");
                    return;
                }
                DateTime fecha = dtpFechaEvento.Value.Date;
                ResultadoDisponibilidad resultado = _disponibilidadServicio.Verificar(_items, fecha, fecha);
                string detalle = string.Join(Environment.NewLine,
                    resultado.Detalle.Select(d => $"{d.Tipo.Nombre}: pide {d.Solicitada}, hay {d.Disponible} {(d.Alcanza ? "(OK)" : "(NO ALCANZA)")}"));
                MensajeHelper.MostrarInfo((resultado.Disponible ? "Hay disponibilidad para el " : "No alcanza el equipamiento para el ")
                    + fecha.ToShortDateString() + ":" + Environment.NewLine + Environment.NewLine + detalle);
            }
            catch (Exception ex)
            {
                MensajeHelper.MostrarError(ex);
            }
        }

        private void BtnGuardar_Click(object sender, EventArgs e)
        {
            try
            {
                Solicitud solicitud = new Solicitud
                {
                    Cliente = cboCliente.SelectedItem as Cliente,
                    TipoEvento = cboTipoEvento.SelectedItem as TipoEvento,
                    FechaEvento = dtpFechaEvento.Value.Date,
                    HoraInicio = new TimeSpan(dtpHoraInicio.Value.Hour, dtpHoraInicio.Value.Minute, 0),
                    HoraFin = new TimeSpan(dtpHoraFin.Value.Hour, dtpHoraFin.Value.Minute, 0),
                    Ubicacion = txtUbicacion.Text.Trim(),
                    AsistentesEstimados = (int)nudAsistentes.Value,
                    Items = _items.ToList()
                };

                if (_solicitud == null)
                {
                    int id = _solicitudServicio.Registrar(solicitud);
                    MensajeHelper.MostrarInfo($"La solicitud {id} fue registrada. Queda pendiente hasta que la empresa la acepte.");
                }
                else
                {
                    solicitud.Id = _solicitud.Id;
                    ResultadoDisponibilidad resultado = _solicitudServicio.Modificar(solicitud);
                    string aviso = resultado.Disponible
                        ? "Hay disponibilidad para la fecha del evento."
                        : "Atención: para la fecha del evento no alcanza:" + Environment.NewLine + resultado.ObtenerFaltantes();
                    MensajeHelper.MostrarInfo("La solicitud fue modificada." + Environment.NewLine + aviso);
                }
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
