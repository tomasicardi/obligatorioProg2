using System.ComponentModel;
using Obligatorio_Entidades;
using Obligatorio_Negocio;

namespace Obligatorio_Presentacion
{
    // Alta y modificación de un cliente.
    // Si se recibe null es un alta; si se recibe un cliente, es una modificación.
    // Con esRegistro = true lo usa el propio cliente para registrarse (pide usuario y contraseña).
    public partial class FrmCliente : Form
    {
        private IClienteServicio _clienteServicio = new ClienteServicio();
        private IAutenticacionServicio _autenticacionServicio = new AutenticacionServicio();
        private Cliente _cliente;
        private bool _esRegistro;

        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public string UsuarioRegistrado { get; private set; }

        public FrmCliente(Cliente cliente, bool esRegistro = false)
        {
            InitializeComponent();
            _cliente = cliente;
            _esRegistro = esRegistro;
            cboTipo.DataSource = Enum.GetValues(typeof(TipoCliente));

            if (_esRegistro)
            {
                Text = "Registrarme como cliente";
                btnGuardar.Text = "Registrarme";
                btnGuardar.Location = new Point(btnGuardar.Left, 405);
                btnCancelar.Location = new Point(btnCancelar.Left, 405);
                ClientSize = new Size(ClientSize.Width, 450);
            }
            else
            {
                grpAcceso.Visible = false;
                Text = _cliente == null ? "Nuevo cliente" : "Modificar cliente";
            }

            if (_cliente != null)
            {
                CargarDatos();
                cboTipo.Enabled = false; // el tipo de cliente no se cambia al modificar
            }
            ActualizarCamposSegunTipo();
        }

        private void CargarDatos()
        {
            cboTipo.SelectedItem = _cliente.ObtenerTipo();
            txtNombre.Text = _cliente.Nombre;
            txtTelefono.Text = _cliente.Telefono;
            txtEmail.Text = _cliente.Email;
            txtDireccion.Text = _cliente.Direccion;
            txtDocumento.Text = _cliente.Identificacion;

            if (_cliente is Organizacion organizacion)
                txtTipoOrganizacion.Text = organizacion.TipoOrganizacion;
        }

        private void CboTipo_SelectedIndexChanged(object sender, EventArgs e)
        {
            ActualizarCamposSegunTipo();
        }

        // Muestra "Cédula" o "RUT", y el tipo de organización solo cuando corresponde
        private void ActualizarCamposSegunTipo()
        {
            if (cboTipo.SelectedItem == null)
                return;

            TipoCliente tipo = (TipoCliente)cboTipo.SelectedItem;
            lblDocumento.Text = tipo == TipoCliente.Particular ? "Cédula (sin puntos):" : "RUT (12 números):";

            bool esOrganizacion = tipo == TipoCliente.Organizacion;
            lblTipoOrganizacion.Visible = esOrganizacion;
            txtTipoOrganizacion.Visible = esOrganizacion;
        }

        // Crea el objeto correcto según el tipo elegido (polimorfismo)
        private Cliente CrearClienteDesdeFormulario()
        {
            TipoCliente tipo = (TipoCliente)cboTipo.SelectedItem;
            Cliente cliente;

            switch (tipo)
            {
                case TipoCliente.Particular:
                    cliente = new Particular { Documento = txtDocumento.Text.Trim() };
                    break;
                case TipoCliente.Empresa:
                    cliente = new Empresa { Rut = txtDocumento.Text.Trim() };
                    break;
                default:
                    cliente = new Organizacion
                    {
                        Rut = txtDocumento.Text.Trim(),
                        TipoOrganizacion = txtTipoOrganizacion.Text.Trim()
                    };
                    break;
            }

            cliente.Nombre = txtNombre.Text.Trim();
            cliente.Telefono = txtTelefono.Text.Trim();
            cliente.Email = txtEmail.Text.Trim();
            cliente.Direccion = txtDireccion.Text.Trim();

            if (_cliente != null)
            {
                cliente.Id = _cliente.Id;
                cliente.Activo = _cliente.Activo;
            }
            return cliente;
        }

        private void BtnGuardar_Click(object sender, EventArgs e)
        {
            try
            {
                Cliente cliente = CrearClienteDesdeFormulario();

                if (_esRegistro)
                {
                    if (txtContrasena.Text != txtRepetir.Text)
                    {
                        MensajeHelper.MostrarInfo("Las contraseñas no coinciden.");
                        return;
                    }
                    _autenticacionServicio.RegistrarCliente(cliente, txtUsuario.Text, txtContrasena.Text);
                    UsuarioRegistrado = txtUsuario.Text.Trim();
                }
                else if (_cliente == null)
                {
                    _clienteServicio.Registrar(cliente);
                }
                else
                {
                    _clienteServicio.Modificar(cliente);
                }

                DialogResult = DialogResult.OK;
                Close();
            }
            catch (Exception ex)
            {
                // No cerramos el formulario, así el usuario puede corregir los datos
                MensajeHelper.MostrarError(ex);
            }
        }

        private void BtnCancelar_Click(object sender, EventArgs e)
        {
            DialogResult = DialogResult.Cancel;
            Close();
        }

        private void grpAcceso_Enter(object sender, EventArgs e)
        {

        }
    }
}
