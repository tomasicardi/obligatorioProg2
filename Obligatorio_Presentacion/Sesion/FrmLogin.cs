using Obligatorio_Entidades;
using Obligatorio_Negocio;

namespace Obligatorio_Presentacion
{
    public partial class FrmLogin : Form
    {
        private IAutenticacionServicio _autenticacionServicio = new AutenticacionServicio();

        public FrmLogin()
        {
            InitializeComponent();
        }

        private void BtnIngresar_Click(object sender, EventArgs e)
        {
            try
            {
                Usuario usuario = _autenticacionServicio.IniciarSesion(txtUsuario.Text, txtContrasena.Text);
                FrmPrincipal principal = new FrmPrincipal(usuario);
                Hide();
                DialogResult resultado = principal.ShowDialog();

                // Cancel = cerró sesión: vuelve a esta pantalla. Abort = salir del programa.
                if (resultado == DialogResult.Abort)
                {
                    Close();
                    return;
                }
                LimpiarControles();
                Show();
            }
            catch (Exception ex)
            {
                MensajeHelper.MostrarError(ex);
            }
        }

        private void BtnSalir_Click(object sender, EventArgs e)
        {
            Close();
        }

        // El cliente se registra solo: carga sus datos y elige usuario y contraseña
        private void LnkRegistro_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            FrmCliente registro = new FrmCliente(null, true);
            if (registro.ShowDialog() == DialogResult.OK)
            {
                MensajeHelper.MostrarInfo("Se registró correctamente. Ya puede ingresar con su usuario y contraseña.");
                txtUsuario.Text = registro.UsuarioRegistrado;
                txtContrasena.Text = string.Empty;
                txtContrasena.Focus();
            }
        }

        private void LimpiarControles()
        {
            txtUsuario.Text = string.Empty;
            txtContrasena.Text = string.Empty;
            txtUsuario.Focus();
        }
    }
}
