namespace Obligatorio_Presentacion
{
    partial class FrmPrincipal
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            mnuPrincipal = new MenuStrip();
            mnuClientes = new ToolStripMenuItem();
            mnuEquipamiento = new ToolStripMenuItem();
            mnuDepositos = new ToolStripMenuItem();
            mnuCaracteristicas = new ToolStripMenuItem();
            mnuTiposEquipamiento = new ToolStripMenuItem();
            mnuUnidades = new ToolStripMenuItem();
            mnuStock = new ToolStripMenuItem();
            mnuMantenimientos = new ToolStripMenuItem();
            mnuAlquileres = new ToolStripMenuItem();
            mnuSolicitudes = new ToolStripMenuItem();
            mnuContrataciones = new ToolStripMenuItem();
            mnuMisSolicitudes = new ToolStripMenuItem();
            mnuMisContrataciones = new ToolStripMenuItem();
            mnuReportes = new ToolStripMenuItem();
            mnuConfiguracion = new ToolStripMenuItem();
            mnuTarifas = new ToolStripMenuItem();
            mnuCatalogos = new ToolStripMenuItem();
            mnuSesion = new ToolStripMenuItem();
            mnuCerrarSesion = new ToolStripMenuItem();
            mnuSalir = new ToolStripMenuItem();
            stsEstado = new StatusStrip();
            lblUsuarioActual = new ToolStripStatusLabel();
            mnuPrincipal.SuspendLayout();
            stsEstado.SuspendLayout();
            SuspendLayout();
            // 
            // mnuPrincipal
            // 
            mnuPrincipal.Items.AddRange(new ToolStripItem[] { mnuClientes, mnuEquipamiento, mnuAlquileres, mnuMisSolicitudes, mnuMisContrataciones, mnuReportes, mnuConfiguracion, mnuSesion });
            mnuPrincipal.Location = new Point(0, 0);
            mnuPrincipal.Name = "mnuPrincipal";
            mnuPrincipal.Size = new Size(1100, 24);
            mnuPrincipal.TabIndex = 0;
            mnuPrincipal.Text = "menuStrip1";
            // 
            // mnuClientes
            // 
            mnuClientes.Name = "mnuClientes";
            mnuClientes.Size = new Size(68, 20);
            mnuClientes.Text = "Clientes";
            mnuClientes.Click += MnuClientes_Click;
            // 
            // mnuEquipamiento
            // 
            mnuEquipamiento.DropDownItems.AddRange(new ToolStripItem[] { mnuDepositos, mnuCaracteristicas, mnuTiposEquipamiento, mnuUnidades, mnuStock, mnuMantenimientos });
            mnuEquipamiento.Name = "mnuEquipamiento";
            mnuEquipamiento.Size = new Size(96, 20);
            mnuEquipamiento.Text = "Equipamiento";
            // 
            // mnuDepositos
            // 
            mnuDepositos.Name = "mnuDepositos";
            mnuDepositos.Size = new Size(230, 22);
            mnuDepositos.Text = "Depósitos";
            mnuDepositos.Click += MnuDepositos_Click;
            // 
            // mnuCaracteristicas
            // 
            mnuCaracteristicas.Name = "mnuCaracteristicas";
            mnuCaracteristicas.Size = new Size(230, 22);
            mnuCaracteristicas.Text = "Características";
            mnuCaracteristicas.Click += MnuCaracteristicas_Click;
            // 
            // mnuTiposEquipamiento
            // 
            mnuTiposEquipamiento.Name = "mnuTiposEquipamiento";
            mnuTiposEquipamiento.Size = new Size(230, 22);
            mnuTiposEquipamiento.Text = "Tipos de equipamiento";
            mnuTiposEquipamiento.Click += MnuTiposEquipamiento_Click;
            // 
            // mnuUnidades
            // 
            mnuUnidades.Name = "mnuUnidades";
            mnuUnidades.Size = new Size(230, 22);
            mnuUnidades.Text = "Unidades (individualizadas)";
            mnuUnidades.Click += MnuUnidades_Click;
            // 
            // mnuStock
            // 
            mnuStock.Name = "mnuStock";
            mnuStock.Size = new Size(230, 22);
            mnuStock.Text = "Stock (por cantidad)";
            mnuStock.Click += MnuStock_Click;
            // 
            // mnuMantenimientos
            // 
            mnuMantenimientos.Name = "mnuMantenimientos";
            mnuMantenimientos.Size = new Size(230, 22);
            mnuMantenimientos.Text = "Mantenimientos";
            mnuMantenimientos.Click += MnuMantenimientos_Click;
            // 
            // mnuAlquileres
            // 
            mnuAlquileres.DropDownItems.AddRange(new ToolStripItem[] { mnuSolicitudes, mnuContrataciones });
            mnuAlquileres.Name = "mnuAlquileres";
            mnuAlquileres.Size = new Size(82, 20);
            mnuAlquileres.Text = "Alquileres";
            // 
            // mnuSolicitudes
            // 
            mnuSolicitudes.Name = "mnuSolicitudes";
            mnuSolicitudes.Size = new Size(230, 22);
            mnuSolicitudes.Text = "Solicitudes";
            mnuSolicitudes.Click += MnuSolicitudes_Click;
            // 
            // mnuContrataciones
            // 
            mnuContrataciones.Name = "mnuContrataciones";
            mnuContrataciones.Size = new Size(230, 22);
            mnuContrataciones.Text = "Contrataciones";
            mnuContrataciones.Click += MnuContrataciones_Click;
            // 
            // mnuMisSolicitudes
            // 
            mnuMisSolicitudes.Name = "mnuMisSolicitudes";
            mnuMisSolicitudes.Size = new Size(117, 20);
            mnuMisSolicitudes.Text = "Mis solicitudes";
            mnuMisSolicitudes.Click += MnuMisSolicitudes_Click;
            // 
            // mnuMisContrataciones
            // 
            mnuMisContrataciones.Name = "mnuMisContrataciones";
            mnuMisContrataciones.Size = new Size(138, 20);
            mnuMisContrataciones.Text = "Mis contrataciones";
            mnuMisContrataciones.Click += MnuMisContrataciones_Click;
            // 
            // mnuReportes
            // 
            mnuReportes.Name = "mnuReportes";
            mnuReportes.Size = new Size(68, 20);
            mnuReportes.Text = "Reportes";
            mnuReportes.Click += MnuReportes_Click;
            // 
            // mnuConfiguracion
            // 
            mnuConfiguracion.DropDownItems.AddRange(new ToolStripItem[] { mnuTarifas, mnuCatalogos });
            mnuConfiguracion.Name = "mnuConfiguracion";
            mnuConfiguracion.Size = new Size(103, 20);
            mnuConfiguracion.Text = "Configuración";
            // 
            // mnuTarifas
            // 
            mnuTarifas.Name = "mnuTarifas";
            mnuTarifas.Size = new Size(230, 22);
            mnuTarifas.Text = "Tarifas";
            mnuTarifas.Click += MnuTarifas_Click;
            // 
            // mnuCatalogos
            // 
            mnuCatalogos.Name = "mnuCatalogos";
            mnuCatalogos.Size = new Size(230, 22);
            mnuCatalogos.Text = "Catálogos";
            mnuCatalogos.Click += MnuCatalogos_Click;
            // 
            // mnuSesion
            // 
            mnuSesion.DropDownItems.AddRange(new ToolStripItem[] { mnuCerrarSesion, mnuSalir });
            mnuSesion.Name = "mnuSesion";
            mnuSesion.Size = new Size(60, 20);
            mnuSesion.Text = "Sesión";
            // 
            // mnuCerrarSesion
            // 
            mnuCerrarSesion.Name = "mnuCerrarSesion";
            mnuCerrarSesion.Size = new Size(230, 22);
            mnuCerrarSesion.Text = "Cerrar sesión";
            mnuCerrarSesion.Click += MnuCerrarSesion_Click;
            // 
            // mnuSalir
            // 
            mnuSalir.Name = "mnuSalir";
            mnuSalir.Size = new Size(230, 22);
            mnuSalir.Text = "Salir";
            mnuSalir.Click += MnuSalir_Click;
            // 
            // stsEstado
            // 
            stsEstado.Items.AddRange(new ToolStripItem[] { lblUsuarioActual });
            stsEstado.Location = new Point(0, 678);
            stsEstado.Name = "stsEstado";
            stsEstado.Size = new Size(1100, 22);
            stsEstado.TabIndex = 1;
            stsEstado.Text = "statusStrip1";
            // 
            // lblUsuarioActual
            // 
            lblUsuarioActual.Name = "lblUsuarioActual";
            lblUsuarioActual.Size = new Size(50, 17);
            lblUsuarioActual.Text = "Usuario:";
            // 
            // FrmPrincipal
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1100, 700);
            Controls.Add(stsEstado);
            Controls.Add(mnuPrincipal);
            IsMdiContainer = true;
            MainMenuStrip = mnuPrincipal;
            Name = "FrmPrincipal";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Alquiler de Equipamiento Audiovisual";
            WindowState = FormWindowState.Maximized;
            mnuPrincipal.ResumeLayout(false);
            mnuPrincipal.PerformLayout();
            stsEstado.ResumeLayout(false);
            stsEstado.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private MenuStrip mnuPrincipal;
        private ToolStripMenuItem mnuClientes;
        private ToolStripMenuItem mnuEquipamiento;
        private ToolStripMenuItem mnuDepositos;
        private ToolStripMenuItem mnuCaracteristicas;
        private ToolStripMenuItem mnuTiposEquipamiento;
        private ToolStripMenuItem mnuUnidades;
        private ToolStripMenuItem mnuStock;
        private ToolStripMenuItem mnuMantenimientos;
        private ToolStripMenuItem mnuAlquileres;
        private ToolStripMenuItem mnuSolicitudes;
        private ToolStripMenuItem mnuContrataciones;
        private ToolStripMenuItem mnuMisSolicitudes;
        private ToolStripMenuItem mnuMisContrataciones;
        private ToolStripMenuItem mnuReportes;
        private ToolStripMenuItem mnuConfiguracion;
        private ToolStripMenuItem mnuTarifas;
        private ToolStripMenuItem mnuCatalogos;
        private ToolStripMenuItem mnuSesion;
        private ToolStripMenuItem mnuCerrarSesion;
        private ToolStripMenuItem mnuSalir;
        private StatusStrip stsEstado;
        private ToolStripStatusLabel lblUsuarioActual;
    }
}
