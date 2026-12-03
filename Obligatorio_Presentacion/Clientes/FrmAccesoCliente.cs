using Obligatorio_Entidades;
using Obligatorio_Negocio;

namespace Obligatorio_Presentacion
{
    // El administrador crea usuario y contraseña para un cliente que ya existe
    public partial class FrmAccesoCliente : Form
    {
        private IAutenticacionServicio _autenticacionServicio = new AutenticacionServicio();
        private Cliente _cliente;

        public FrmAccesoCliente(Cliente cliente)
        {
            InitializeComponent();
            _cliente = cliente;
            lblCliente.Text = $"Cliente: {cliente.Nombre} ({cliente.Identificacion})";
        }

        private void BtnCrear_Click(object sender, EventArgs e)
        {
            if (txtContrasena.Text != txtRepetir.Text)
            {
                MensajeHelper.MostrarInfo("Las contraseñas no coinciden.");
                return;
            }

            try
            {
                _autenticacionServicio.CrearAccesoCliente(_cliente.Id, txtUsuario.Text, txtContrasena.Text);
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
