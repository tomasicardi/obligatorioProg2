using Obligatorio_Entidades;
using Obligatorio_Negocio;

namespace Obligatorio_Presentacion
{
    // CU18: durante la preparación se cambia una unidad por otra libre del mismo tipo.
    // Se guarda el motivo y la unidad que se saca queda en el estado que se elija.
    public partial class FrmSustituirUnidad : Form
    {
        private IContratacionServicio _contratacionServicio = new ContratacionServicio();
        private Contratacion _contratacion;

        public FrmSustituirUnidad(Contratacion contratacion)
        {
            InitializeComponent();
            _contratacion = contratacion;
            Text = $"Sustituir unidad - contratación {contratacion.Id}";
            cboEstadoAnterior.DataSource = new List<Opcion>
            {
                new Opcion(TextoHelper.Estado(EstadoUnidad.EnMantenimiento), EstadoUnidad.EnMantenimiento),
                new Opcion(TextoHelper.Estado(EstadoUnidad.Disponible), EstadoUnidad.Disponible),
                new Opcion(TextoHelper.Estado(EstadoUnidad.FueraDeServicio), EstadoUnidad.FueraDeServicio)
            };
            cboActual.DataSource = contratacion.AsignacionesVigentes().Select(a => a.Unidad).ToList();
        }

        // Al elegir la unidad a sacar, se cargan las libres de su mismo tipo
        private void CboActual_SelectedIndexChanged(object sender, EventArgs e)
        {
            Unidad actual = cboActual.SelectedItem as Unidad;
            if (actual == null)
                return;
            try
            {
                cboNueva.DataSource = _contratacionServicio.ObtenerUnidadesLibres(_contratacion.Id, actual.Tipo.Id);
            }
            catch (Exception ex)
            {
                MensajeHelper.MostrarError(ex);
            }
        }

        private void BtnSustituir_Click(object sender, EventArgs e)
        {
            Unidad actual = cboActual.SelectedItem as Unidad;
            Unidad nueva = cboNueva.SelectedItem as Unidad;
            if (actual == null || nueva == null)
            {
                MensajeHelper.MostrarInfo("Elija la unidad a sustituir y la unidad nueva.");
                return;
            }

            try
            {
                EstadoUnidad estadoAnterior = (EstadoUnidad)((Opcion)cboEstadoAnterior.SelectedItem).Valor;
                _contratacionServicio.SustituirUnidad(_contratacion.Id, actual.Id, nueva.Id, txtMotivo.Text, estadoAnterior);
                MensajeHelper.MostrarInfo($"{actual.CodigoSerie} fue sustituida por {nueva.CodigoSerie}.");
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
