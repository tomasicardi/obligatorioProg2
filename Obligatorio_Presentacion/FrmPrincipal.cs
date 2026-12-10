using Obligatorio_Entidades;
using Obligatorio_Negocio;

namespace Obligatorio_Presentacion
{
    public partial class FrmPrincipal : Form
    {
        private Usuario _usuario;
        private IAutenticacionServicio _autenticacionServicio = new AutenticacionServicio();

        public FrmPrincipal(Usuario usuario)
        {
            InitializeComponent();
            _usuario = usuario;
            ConfigurarMenuSegunRol();
        }

        // El administrador ve todo. El cliente solo ve sus solicitudes y sus contrataciones.
        private void ConfigurarMenuSegunRol()
        {
            RolUsuario rol = _usuario.Rol;
            bool esAdmin = _usuario.EsAdministrador;

            mnuClientes.Visible = _autenticacionServicio.TienePermiso(rol, Funcionalidad.Clientes);
            mnuEquipamiento.Visible = _autenticacionServicio.TienePermiso(rol, Funcionalidad.Equipamiento);
            mnuAlquileres.Visible = esAdmin;
            mnuReportes.Visible = _autenticacionServicio.TienePermiso(rol, Funcionalidad.Reportes);
            mnuConfiguracion.Visible = _autenticacionServicio.TienePermiso(rol, Funcionalidad.Configuracion);
            mnuMisSolicitudes.Visible = !esAdmin;
            mnuMisContrataciones.Visible = !esAdmin;

            string nombre = esAdmin ? _usuario.NombreUsuario : _usuario.Cliente.Nombre;
            lblUsuarioActual.Text = $"Usuario: {nombre} ({(esAdmin ? "Administrador" : "Cliente")})";
            Text = "Alquiler de Equipamiento Audiovisual - " + nombre;
        }

        // Abre una pantalla dentro de la ventana principal. Si ya estaba abierta, la trae al frente.
        private void AbrirFormulario(Form formulario)
        {
            foreach (Form abierto in MdiChildren)
            {
                if (abierto.GetType() == formulario.GetType())
                {
                    abierto.Activate();
                    formulario.Dispose();
                    return;
                }
            }
            formulario.MdiParent = this;
            formulario.Show();
        }

        private void MnuClientes_Click(object sender, EventArgs e) => AbrirFormulario(new FrmClientes());
        private void MnuDepositos_Click(object sender, EventArgs e) => AbrirFormulario(new FrmDepositos());
        private void MnuCaracteristicas_Click(object sender, EventArgs e) => AbrirFormulario(new FrmCaracteristicas());
        private void MnuTiposEquipamiento_Click(object sender, EventArgs e) => AbrirFormulario(new FrmTiposEquipamiento());
        private void MnuUnidades_Click(object sender, EventArgs e) => AbrirFormulario(new FrmUnidades());
        private void MnuStock_Click(object sender, EventArgs e) => AbrirFormulario(new FrmStock());
        private void MnuMantenimientos_Click(object sender, EventArgs e) => AbrirFormulario(new FrmMantenimientos());
        private void MnuSolicitudes_Click(object sender, EventArgs e) => AbrirFormulario(new FrmSolicitudes(_usuario));
        private void MnuContrataciones_Click(object sender, EventArgs e) => AbrirFormulario(new FrmContrataciones(_usuario));
        private void MnuMisSolicitudes_Click(object sender, EventArgs e) => AbrirFormulario(new FrmSolicitudes(_usuario));
        private void MnuMisContrataciones_Click(object sender, EventArgs e) => AbrirFormulario(new FrmContrataciones(_usuario));
        private void MnuReportes_Click(object sender, EventArgs e) => AbrirFormulario(new FrmReportes());
        private void MnuTarifas_Click(object sender, EventArgs e) => AbrirFormulario(new FrmTarifas());
        private void MnuCatalogos_Click(object sender, EventArgs e) => AbrirFormulario(new FrmCatalogos());

        private void MnuCerrarSesion_Click(object sender, EventArgs e)
        {
            DialogResult = DialogResult.Cancel;
            Close();
        }

        private void MnuSalir_Click(object sender, EventArgs e)
        {
            DialogResult = DialogResult.Abort;
            Close();
        }
    }
}
