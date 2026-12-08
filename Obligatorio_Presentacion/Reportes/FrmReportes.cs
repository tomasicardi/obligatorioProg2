using Obligatorio_Negocio;

namespace Obligatorio_Presentacion
{
    // CU23 a CU27: los cinco reportes que pide la letra
    public partial class FrmReportes : Form
    {
        private IReporteServicio _reporteServicio = new ReporteServicio();

        public FrmReportes()
        {
            InitializeComponent();
            dtpDesde.Value = new DateTime(DateTime.Today.Year, DateTime.Today.Month, 1).AddMonths(-2);
            dtpHasta.Value = DateTime.Today.AddMonths(1);
            cboReporte.Items.Add("Equipamiento más alquilado");
            cboReporte.Items.Add("Disponibilidad por depósito y tipo");
            cboReporte.Items.Add("Contrataciones por cliente");
            cboReporte.Items.Add("Cuentas por cobrar");
            cboReporte.Items.Add("Incidencias en devoluciones");
            cboReporte.SelectedIndex = 0;
        }

        // El reporte de cuentas por cobrar no usa fechas: muestra el saldo actual
        private void CboReporte_SelectedIndexChanged(object sender, EventArgs e)
        {
            bool esCuentas = cboReporte.SelectedIndex == 3;
            dtpDesde.Enabled = !esCuentas;
            dtpHasta.Enabled = !esCuentas;
            chkSoloConSaldo.Visible = esCuentas;
            dgvReporte.DataSource = null;
            lblPie.Text = string.Empty;
        }

        private void BtnGenerar_Click(object sender, EventArgs e)
        {
            DateTime desde = dtpDesde.Value.Date;
            DateTime hasta = dtpHasta.Value.Date;
            if (desde > hasta)
            {
                MensajeHelper.MostrarInfo("La fecha desde no puede ser posterior a la fecha hasta.");
                return;
            }

            try
            {
                switch (cboReporte.SelectedIndex)
                {
                    case 0:
                        var masAlquilado = _reporteServicio.MasAlquilado(desde, hasta);
                        dgvReporte.DataSource = masAlquilado;
                        GrillaHelper.CambiarTitulo(dgvReporte, "UnidadesAlquiladas", "Unidades alquiladas");
                        GrillaHelper.CambiarTitulo(dgvReporte, "CantidadContrataciones", "Contrataciones");
                        lblPie.Text = masAlquilado.Count > 0 ? $"El más alquilado en el período: {masAlquilado[0].Tipo}" : "No hubo alquileres en el período.";
                        break;
                    case 1:
                        dgvReporte.DataSource = _reporteServicio.Disponibilidad(desde, hasta);
                        GrillaHelper.CambiarTitulo(dgvReporte, "Deposito", "Depósito");
                        lblPie.Text = "Total = unidades operativas o stock. Comprometido = alquilado en el período. La fila TOTAL suma todos los depósitos.";
                        break;
                    case 2:
                        var clientes = _reporteServicio.ContratacionesPorCliente(desde, hasta);
                        dgvReporte.DataSource = clientes.Select(c => new
                        {
                            c.Cliente,
                            Contrataciones = c.CantidadContrataciones,
                            Importe = TextoHelper.Pesos(c.ImporteTotal),
                            Desde = c.Desde.ToShortDateString(),
                            Hasta = c.Hasta.ToShortDateString()
                        }).ToList();
                        GrillaHelper.CambiarTitulo(dgvReporte, "Desde", "Período desde");
                        GrillaHelper.CambiarTitulo(dgvReporte, "Hasta", "Período hasta");
                        lblPie.Text = $"Total facturado en el período: {TextoHelper.Pesos(clientes.Sum(c => c.ImporteTotal))}";
                        break;
                    case 3:
                        var cuentas = _reporteServicio.CuentasPorCobrar(chkSoloConSaldo.Checked);
                        dgvReporte.DataSource = cuentas.Select(c => new
                        {
                            Contratacion = c.ContratacionId,
                            c.Cliente,
                            Total = TextoHelper.Pesos(c.Total),
                            Pagado = TextoHelper.Pesos(c.Pagos),
                            Saldo = TextoHelper.Pesos(c.Saldo)
                        }).ToList();
                        GrillaHelper.CambiarTitulo(dgvReporte, "Contratacion", "Contratación");
                        lblPie.Text = $"Saldo total pendiente de cobro: {TextoHelper.Pesos(cuentas.Sum(c => c.Saldo))}";
                        break;
                    default:
                        var incidencias = _reporteServicio.IncidenciasDevoluciones(desde, hasta);
                        dgvReporte.DataSource = incidencias.Select(i => new
                        {
                            i.Equipamiento,
                            Tipo = i.TipoIncidencia,
                            Devoluciones = i.CantidadDevolucionesConIncidencias,
                            Cargos = TextoHelper.Pesos(i.CargosAdicionales)
                        }).ToList();
                        GrillaHelper.CambiarTitulo(dgvReporte, "Tipo", "Tipo de incidencia");
                        GrillaHelper.CambiarTitulo(dgvReporte, "Devoluciones", "Devoluciones con incidencia");
                        GrillaHelper.CambiarTitulo(dgvReporte, "Cargos", "Cargos adicionales");
                        lblPie.Text = $"Cargos adicionales del período: {TextoHelper.Pesos(incidencias.Sum(i => i.CargosAdicionales))}";
                        break;
                }
            }
            catch (Exception ex)
            {
                MensajeHelper.MostrarError(ex);
            }
        }
    }
}
