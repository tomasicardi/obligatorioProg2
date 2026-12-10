using Obligatorio_Entidades;
using Obligatorio_Negocio;

namespace Obligatorio_Presentacion
{
    // CU21 y CU22: pagos parciales o totales y saldo pendiente.
    // El cliente lo abre en modo solo lectura (ve sus pagos y su saldo, no registra).
    public partial class FrmPagos : Form
    {
        private IPagoServicio _pagoServicio = new PagoServicio();
        private IContratacionServicio _contratacionServicio = new ContratacionServicio();
        private int _contratacionId;

        public FrmPagos(Contratacion contratacion, bool soloLectura)
        {
            InitializeComponent();
            _contratacionId = contratacion.Id;
            Text = $"Pagos - contratación {contratacion.Id}";
            dtpFecha.Value = DateTime.Today;

            if (soloLectura)
            {
                grpNuevo.Visible = false;
                btnCerrar.Location = new Point(btnCerrar.Left, grpNuevo.Top);
                ClientSize = new Size(ClientSize.Width, btnCerrar.Bottom + 10);
            }
            CargarDatos();
        }

        private void CargarDatos()
        {
            try
            {
                Contratacion contratacion = _contratacionServicio.ObtenerPorId(_contratacionId);
                decimal saldo = contratacion.CalcularSaldo();
                lblResumen.Text = $"Cliente: {contratacion.Cliente}" + Environment.NewLine +
                                  $"Alquiler: {TextoHelper.Pesos(contratacion.CalcularImporteItems())}   " +
                                  $"Cargos adicionales: {TextoHelper.Pesos(contratacion.CalcularTotalCargos())}" + Environment.NewLine +
                                  $"Total: {TextoHelper.Pesos(contratacion.CalcularTotal())}   " +
                                  $"Pagado: {TextoHelper.Pesos(contratacion.CalcularTotalPagos())}" + Environment.NewLine +
                                  $"SALDO PENDIENTE: {TextoHelper.Pesos(saldo)}";

                dgvPagos.DataSource = _pagoServicio.ObtenerPagos(_contratacionId)
                    .Select(p => new { p.Id, Fecha = p.Fecha.ToShortDateString(), Monto = TextoHelper.Pesos(p.Monto) })
                    .ToList();

                // Se propone pagar el saldo completo; se puede cambiar por un pago parcial
                nudMonto.Value = Math.Min(nudMonto.Maximum, Math.Max(0, saldo));
            }
            catch (Exception ex)
            {
                MensajeHelper.MostrarError(ex);
            }
        }

        private void BtnRegistrar_Click(object sender, EventArgs e)
        {
            try
            {
                Pago pago = new Pago { Fecha = dtpFecha.Value.Date, Monto = nudMonto.Value };
                _pagoServicio.Registrar(_contratacionId, pago);
                decimal saldo = _pagoServicio.ConsultarSaldo(_contratacionId);
                MensajeHelper.MostrarInfo(saldo == 0
                    ? "Pago registrado. La contratación quedó saldada."
                    : $"Pago registrado. Saldo pendiente: {TextoHelper.Pesos(saldo)}.");
                CargarDatos();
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
