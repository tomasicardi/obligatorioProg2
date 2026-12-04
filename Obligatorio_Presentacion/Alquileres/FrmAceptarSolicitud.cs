using Obligatorio_Entidades;
using Obligatorio_Negocio;

namespace Obligatorio_Presentacion
{
    // CU13 y CU16: se elige el período del alquiler, se verifica la disponibilidad y se genera la contratación
    public partial class FrmAceptarSolicitud : Form
    {
        private ISolicitudServicio _solicitudServicio = new SolicitudServicio();
        private IDisponibilidadServicio _disponibilidadServicio = new DisponibilidadServicio();
        private Solicitud _solicitud;

        public FrmAceptarSolicitud(Solicitud solicitud)
        {
            InitializeComponent();
            _solicitud = solicitud;
            lblResumen.Text = $"Solicitud {solicitud.Id} - {solicitud.Cliente.Nombre}" + Environment.NewLine +
                              $"{solicitud.TipoEvento.Nombre} el {solicitud.FechaEvento.ToShortDateString()} en {solicitud.Ubicacion}" + Environment.NewLine +
                              "Pide: " + string.Join(", ", solicitud.Items.Select(i => $"{i.Cantidad} {i.Tipo.Nombre}"));
            // Por defecto se alquila solo el día del evento; se puede ampliar para preparar o devolver
            dtpDesde.Value = solicitud.FechaEvento < DateTime.Today ? DateTime.Today : solicitud.FechaEvento;
            dtpHasta.Value = solicitud.FechaEvento;
            Verificar();
        }

        private void BtnVerificar_Click(object sender, EventArgs e)
        {
            Verificar();
        }

        private bool Verificar()
        {
            try
            {
                ResultadoDisponibilidad resultado = _disponibilidadServicio.Verificar(_solicitud.Items, dtpDesde.Value.Date, dtpHasta.Value.Date);
                dgvDisponibilidad.DataSource = resultado.Detalle
                    .Select(d => new { Tipo = d.Tipo.Nombre, Pedido = d.Solicitada, Disponible = d.Disponible, Alcanza = d.Alcanza ? "Sí" : "NO" })
                    .ToList();
                lblResultado.Text = resultado.Disponible
                    ? "Hay disponibilidad para todo lo pedido. Puede aceptar."
                    : "No hay disponibilidad suficiente para esas fechas.";
                lblResultado.ForeColor = resultado.Disponible ? Color.DarkGreen : Color.DarkRed;
                return resultado.Disponible;
            }
            catch (Exception ex)
            {
                MensajeHelper.MostrarError(ex);
                return false;
            }
        }

        private void BtnAceptar_Click(object sender, EventArgs e)
        {
            try
            {
                Contratacion contratacion = _solicitudServicio.Aceptar(_solicitud.Id, dtpDesde.Value.Date, dtpHasta.Value.Date);
                MensajeHelper.MostrarInfo($"Solicitud aceptada. Se generó la contratación {contratacion.Id} " +
                                          $"por {contratacion.Dias} día(s), con un importe de {TextoHelper.Pesos(contratacion.CalcularImporteItems())}.");
                DialogResult = DialogResult.OK;
                Close();
            }
            catch (Exception ex)
            {
                MensajeHelper.MostrarError(ex);
                Verificar();
            }
        }

        private void BtnCancelar_Click(object sender, EventArgs e)
        {
            DialogResult = DialogResult.Cancel;
            Close();
        }
    }
}
