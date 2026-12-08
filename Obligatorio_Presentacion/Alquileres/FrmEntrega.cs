using Obligatorio_Entidades;
using Obligatorio_Negocio;

namespace Obligatorio_Presentacion
{
    // CU29: registra la entrega; las unidades asignadas pasan a Alquilado
    public partial class FrmEntrega : Form
    {
        private IContratacionServicio _contratacionServicio = new ContratacionServicio();
        private ICatalogoServicio<Modalidad> _modalidadServicio = new ModalidadServicio();
        private Contratacion _contratacion;

        public FrmEntrega(Contratacion contratacion)
        {
            InitializeComponent();
            _contratacion = contratacion;
            Text = $"Registrar entrega - contratación {contratacion.Id}";
            dtpFecha.Value = DateTime.Now;
            try
            {
                cboModalidad.DataSource = _modalidadServicio.ObtenerTodos();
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
                Entrega entrega = new Entrega
                {
                    Fecha = dtpFecha.Value,
                    Modalidad = cboModalidad.SelectedItem as Modalidad,
                    Observaciones = txtObservaciones.Text.Trim()
                };
                _contratacionServicio.RegistrarEntrega(_contratacion.Id, entrega);
                MensajeHelper.MostrarInfo("La entrega fue registrada. Las unidades pasaron a Alquilado.");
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
