using Obligatorio_Entidades;
using Obligatorio_Negocio;

namespace Obligatorio_Presentacion
{
    // CU28: las tarifas no se modifican ni se borran; se cierra su vigencia y se carga una nueva
    public partial class FrmTarifas : Form
    {
        private ITarifaServicio _tarifaServicio = new TarifaServicio();
        private ITipoEquipamientoServicio _tipoServicio = new TipoEquipamientoServicio();
        private ICatalogoServicio<TipoEvento> _eventoServicio = new TipoEventoServicio();

        public FrmTarifas()
        {
            InitializeComponent();
            CargarCombos();
            CargarTarifas();
        }

        private void CargarCombos()
        {
            try
            {
                List<TipoEquipamiento> tipos = _tipoServicio.ObtenerTodos();

                List<Opcion> filtro = new List<Opcion> { new Opcion("(Todos)", null) };
                filtro.AddRange(tipos.Select(t => new Opcion(t.Nombre, t.Id)));
                cboFiltroTipo.DataSource = filtro;

                cboTipo.DataSource = tipos;

                cboTipoCliente.DataSource = new List<Opcion>
                {
                    new Opcion("(Todos los clientes)", null),
                    new Opcion("Particular", TipoCliente.Particular),
                    new Opcion("Empresa", TipoCliente.Empresa),
                    new Opcion("Organización", TipoCliente.Organizacion)
                };

                List<Opcion> eventos = new List<Opcion> { new Opcion("(Todos los eventos)", null) };
                eventos.AddRange(_eventoServicio.ObtenerTodos().Select(ev => new Opcion(ev.Nombre, ev)));
                cboEvento.DataSource = eventos;
            }
            catch (Exception ex)
            {
                MensajeHelper.MostrarError(ex);
            }
        }

        private void CargarTarifas()
        {
            try
            {
                int? tipoId = (int?)((Opcion)cboFiltroTipo.SelectedItem)?.Valor;
                dgvTarifas.DataSource = _tarifaServicio.Buscar(tipoId)
                    .Select(t => new
                    {
                        t.Id,
                        Tipo = t.Tipo.Nombre,
                        Precio = TextoHelper.Pesos(t.PrecioDiario),
                        Desde = t.VigenteDesde.ToShortDateString(),
                        Hasta = t.VigenteHasta.HasValue ? t.VigenteHasta.Value.ToShortDateString() : "(vigente)",
                        Dias = t.DiasHasta.HasValue ? $"{t.DiasDesde} a {t.DiasHasta}" : $"{t.DiasDesde} o más",
                        Cliente = t.TipoClienteAplica.HasValue ? t.TipoClienteAplica.Value.ToString() : "Todos",
                        Evento = t.TipoEvento != null ? t.TipoEvento.Nombre : "Todos"
                    }).ToList();
                GrillaHelper.CambiarTitulo(dgvTarifas, "Precio", "Precio diario");
                GrillaHelper.CambiarTitulo(dgvTarifas, "Dias", "Días");
            }
            catch (Exception ex)
            {
                MensajeHelper.MostrarError(ex);
            }
        }

        private void CboFiltroTipo_SelectedIndexChanged(object sender, EventArgs e)
        {
            CargarTarifas();
        }

        private void ChkDiasHasta_CheckedChanged(object sender, EventArgs e)
        {
            nudDiasHasta.Enabled = chkDiasHasta.Checked;
        }

        private void BtnGuardar_Click(object sender, EventArgs e)
        {
            try
            {
                Tarifa tarifa = new Tarifa
                {
                    Tipo = cboTipo.SelectedItem as TipoEquipamiento,
                    PrecioDiario = nudPrecio.Value,
                    VigenteDesde = dtpDesde.Value.Date,
                    DiasDesde = (int)nudDiasDesde.Value,
                    DiasHasta = chkDiasHasta.Checked ? (int)nudDiasHasta.Value : null,
                    TipoClienteAplica = (TipoCliente?)((Opcion)cboTipoCliente.SelectedItem).Valor,
                    TipoEvento = (TipoEvento)((Opcion)cboEvento.SelectedItem).Valor
                };
                _tarifaServicio.Alta(tarifa);
                MensajeHelper.MostrarInfo("La tarifa fue guardada.");
                CargarTarifas();
            }
            catch (Exception ex)
            {
                MensajeHelper.MostrarError(ex);
            }
        }

        private void BtnCerrar_Click(object sender, EventArgs e)
        {
            int? id = GrillaHelper.ObtenerIdSeleccionado(dgvTarifas);
            if (id == null)
            {
                MensajeHelper.MostrarInfo("Seleccione una tarifa de la lista.");
                return;
            }
            if (!MensajeHelper.Confirmar($"¿Cerrar la vigencia de la tarifa al {dtpHasta.Value.ToShortDateString()}?"))
                return;

            try
            {
                _tarifaServicio.CerrarVigencia(id.Value, dtpHasta.Value.Date);
                MensajeHelper.MostrarInfo("La vigencia de la tarifa fue cerrada.");
                CargarTarifas();
            }
            catch (Exception ex)
            {
                MensajeHelper.MostrarError(ex);
            }
        }
    }
}
