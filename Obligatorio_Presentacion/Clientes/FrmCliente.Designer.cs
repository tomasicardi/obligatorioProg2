namespace Obligatorio_Presentacion
{
    partial class FrmCliente
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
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
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            lblTipo = new Label();
            cboTipo = new ComboBox();
            lblNombre = new Label();
            txtNombre = new TextBox();
            lblTelefono = new Label();
            txtTelefono = new TextBox();
            lblEmail = new Label();
            txtEmail = new TextBox();
            lblDireccion = new Label();
            txtDireccion = new TextBox();
            lblDocumento = new Label();
            txtDocumento = new TextBox();
            lblTipoOrganizacion = new Label();
            txtTipoOrganizacion = new TextBox();
            grpAcceso = new GroupBox();
            lblUsuario = new Label();
            txtUsuario = new TextBox();
            lblContrasena = new Label();
            txtContrasena = new TextBox();
            lblRepetir = new Label();
            txtRepetir = new TextBox();
            btnGuardar = new Button();
            btnCancelar = new Button();
            grpAcceso.SuspendLayout();
            SuspendLayout();
            // 
            // lblTipo
            // 
            lblTipo.AutoSize = true;
            lblTipo.Location = new Point(23, 31);
            lblTipo.Name = "lblTipo";
            lblTipo.Size = new Size(111, 20);
            lblTipo.TabIndex = 0;
            lblTipo.Text = "Tipo de cliente:";
            // 
            // cboTipo
            // 
            cboTipo.DropDownStyle = ComboBoxStyle.DropDownList;
            cboTipo.Location = new Point(171, 27);
            cboTipo.Margin = new Padding(3, 4, 3, 4);
            cboTipo.Name = "cboTipo";
            cboTipo.Size = new Size(274, 28);
            cboTipo.TabIndex = 1;
            cboTipo.SelectedIndexChanged += CboTipo_SelectedIndexChanged;
            // 
            // lblNombre
            // 
            lblNombre.AutoSize = true;
            lblNombre.Location = new Point(23, 77);
            lblNombre.Name = "lblNombre";
            lblNombre.Size = new Size(67, 20);
            lblNombre.TabIndex = 2;
            lblNombre.Text = "Nombre:";
            // 
            // txtNombre
            // 
            txtNombre.Location = new Point(171, 73);
            txtNombre.Margin = new Padding(3, 4, 3, 4);
            txtNombre.MaxLength = 50;
            txtNombre.Name = "txtNombre";
            txtNombre.Size = new Size(274, 27);
            txtNombre.TabIndex = 3;
            // 
            // lblTelefono
            // 
            lblTelefono.AutoSize = true;
            lblTelefono.Location = new Point(23, 124);
            lblTelefono.Name = "lblTelefono";
            lblTelefono.Size = new Size(70, 20);
            lblTelefono.TabIndex = 4;
            lblTelefono.Text = "Teléfono:";
            // 
            // txtTelefono
            // 
            txtTelefono.Location = new Point(171, 120);
            txtTelefono.Margin = new Padding(3, 4, 3, 4);
            txtTelefono.MaxLength = 15;
            txtTelefono.Name = "txtTelefono";
            txtTelefono.Size = new Size(274, 27);
            txtTelefono.TabIndex = 5;
            // 
            // lblEmail
            // 
            lblEmail.AutoSize = true;
            lblEmail.Location = new Point(23, 171);
            lblEmail.Name = "lblEmail";
            lblEmail.Size = new Size(49, 20);
            lblEmail.TabIndex = 6;
            lblEmail.Text = "Email:";
            // 
            // txtEmail
            // 
            txtEmail.Location = new Point(171, 167);
            txtEmail.Margin = new Padding(3, 4, 3, 4);
            txtEmail.MaxLength = 50;
            txtEmail.Name = "txtEmail";
            txtEmail.Size = new Size(274, 27);
            txtEmail.TabIndex = 7;
            // 
            // lblDireccion
            // 
            lblDireccion.AutoSize = true;
            lblDireccion.Location = new Point(23, 217);
            lblDireccion.Name = "lblDireccion";
            lblDireccion.Size = new Size(75, 20);
            lblDireccion.TabIndex = 8;
            lblDireccion.Text = "Dirección:";
            // 
            // txtDireccion
            // 
            txtDireccion.Location = new Point(171, 213);
            txtDireccion.Margin = new Padding(3, 4, 3, 4);
            txtDireccion.MaxLength = 60;
            txtDireccion.Name = "txtDireccion";
            txtDireccion.Size = new Size(274, 27);
            txtDireccion.TabIndex = 9;
            // 
            // lblDocumento
            // 
            lblDocumento.AutoSize = true;
            lblDocumento.Location = new Point(23, 264);
            lblDocumento.Name = "lblDocumento";
            lblDocumento.Size = new Size(90, 20);
            lblDocumento.TabIndex = 10;
            lblDocumento.Text = "Documento:";
            // 
            // txtDocumento
            // 
            txtDocumento.Location = new Point(171, 260);
            txtDocumento.Margin = new Padding(3, 4, 3, 4);
            txtDocumento.MaxLength = 12;
            txtDocumento.Name = "txtDocumento";
            txtDocumento.Size = new Size(274, 27);
            txtDocumento.TabIndex = 11;
            // 
            // lblTipoOrganizacion
            // 
            lblTipoOrganizacion.AutoSize = true;
            lblTipoOrganizacion.Location = new Point(23, 311);
            lblTipoOrganizacion.Name = "lblTipoOrganizacion";
            lblTipoOrganizacion.Size = new Size(153, 20);
            lblTipoOrganizacion.TabIndex = 12;
            lblTipoOrganizacion.Text = "Tipo de organización:";
            // 
            // txtTipoOrganizacion
            // 
            txtTipoOrganizacion.Location = new Point(171, 307);
            txtTipoOrganizacion.Margin = new Padding(3, 4, 3, 4);
            txtTipoOrganizacion.MaxLength = 30;
            txtTipoOrganizacion.Name = "txtTipoOrganizacion";
            txtTipoOrganizacion.Size = new Size(274, 27);
            txtTipoOrganizacion.TabIndex = 13;
            // 
            // grpAcceso
            // 
            grpAcceso.Controls.Add(lblUsuario);
            grpAcceso.Controls.Add(txtUsuario);
            grpAcceso.Controls.Add(lblContrasena);
            grpAcceso.Controls.Add(txtContrasena);
            grpAcceso.Controls.Add(lblRepetir);
            grpAcceso.Controls.Add(txtRepetir);
            grpAcceso.Location = new Point(23, 342);
            grpAcceso.Margin = new Padding(3, 4, 3, 4);
            grpAcceso.Name = "grpAcceso";
            grpAcceso.Padding = new Padding(3, 4, 3, 4);
            grpAcceso.Size = new Size(423, 166);
            grpAcceso.TabIndex = 14;
            grpAcceso.TabStop = false;
            grpAcceso.Text = "Datos para ingresar al sistema";
            grpAcceso.Enter += grpAcceso_Enter;
            // 
            // lblUsuario
            // 
            lblUsuario.AutoSize = true;
            lblUsuario.Location = new Point(17, 37);
            lblUsuario.Name = "lblUsuario";
            lblUsuario.Size = new Size(62, 20);
            lblUsuario.TabIndex = 0;
            lblUsuario.Text = "Usuario:";
            // 
            // txtUsuario
            // 
            txtUsuario.Location = new Point(149, 33);
            txtUsuario.Margin = new Padding(3, 4, 3, 4);
            txtUsuario.MaxLength = 30;
            txtUsuario.Name = "txtUsuario";
            txtUsuario.Size = new Size(257, 27);
            txtUsuario.TabIndex = 1;
            // 
            // lblContrasena
            // 
            lblContrasena.AutoSize = true;
            lblContrasena.Location = new Point(17, 81);
            lblContrasena.Name = "lblContrasena";
            lblContrasena.Size = new Size(86, 20);
            lblContrasena.TabIndex = 2;
            lblContrasena.Text = "Contraseña:";
            // 
            // txtContrasena
            // 
            txtContrasena.Location = new Point(149, 77);
            txtContrasena.Margin = new Padding(3, 4, 3, 4);
            txtContrasena.MaxLength = 50;
            txtContrasena.Name = "txtContrasena";
            txtContrasena.Size = new Size(257, 27);
            txtContrasena.TabIndex = 3;
            txtContrasena.UseSystemPasswordChar = true;
            // 
            // lblRepetir
            // 
            lblRepetir.AutoSize = true;
            lblRepetir.Location = new Point(17, 125);
            lblRepetir.Name = "lblRepetir";
            lblRepetir.Size = new Size(136, 20);
            lblRepetir.TabIndex = 4;
            lblRepetir.Text = "Repetir contraseña:";
            // 
            // txtRepetir
            // 
            txtRepetir.Location = new Point(149, 121);
            txtRepetir.Margin = new Padding(3, 4, 3, 4);
            txtRepetir.MaxLength = 50;
            txtRepetir.Name = "txtRepetir";
            txtRepetir.Size = new Size(257, 27);
            txtRepetir.TabIndex = 5;
            txtRepetir.UseSystemPasswordChar = true;
            // 
            // btnGuardar
            // 
            btnGuardar.Location = new Point(452, 407);
            btnGuardar.Margin = new Padding(3, 4, 3, 4);
            btnGuardar.Name = "btnGuardar";
            btnGuardar.Size = new Size(114, 40);
            btnGuardar.TabIndex = 15;
            btnGuardar.Text = "Guardar";
            btnGuardar.UseVisualStyleBackColor = true;
            btnGuardar.Click += BtnGuardar_Click;
            // 
            // btnCancelar
            // 
            btnCancelar.Location = new Point(452, 455);
            btnCancelar.Margin = new Padding(3, 4, 3, 4);
            btnCancelar.Name = "btnCancelar";
            btnCancelar.Size = new Size(114, 40);
            btnCancelar.TabIndex = 16;
            btnCancelar.Text = "Cancelar";
            btnCancelar.UseVisualStyleBackColor = true;
            btnCancelar.Click += BtnCancelar_Click;
            // 
            // FrmCliente
            // 
            AcceptButton = btnGuardar;
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            CancelButton = btnCancelar;
            ClientSize = new Size(574, 508);
            Controls.Add(btnCancelar);
            Controls.Add(btnGuardar);
            Controls.Add(grpAcceso);
            Controls.Add(txtTipoOrganizacion);
            Controls.Add(lblTipoOrganizacion);
            Controls.Add(txtDocumento);
            Controls.Add(lblDocumento);
            Controls.Add(txtDireccion);
            Controls.Add(lblDireccion);
            Controls.Add(txtEmail);
            Controls.Add(lblEmail);
            Controls.Add(txtTelefono);
            Controls.Add(lblTelefono);
            Controls.Add(txtNombre);
            Controls.Add(lblNombre);
            Controls.Add(cboTipo);
            Controls.Add(lblTipo);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            Margin = new Padding(3, 4, 3, 4);
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "FrmCliente";
            StartPosition = FormStartPosition.CenterParent;
            Text = "Cliente";
            grpAcceso.ResumeLayout(false);
            grpAcceso.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblTipo;
        private ComboBox cboTipo;
        private Label lblNombre;
        private TextBox txtNombre;
        private Label lblTelefono;
        private TextBox txtTelefono;
        private Label lblEmail;
        private TextBox txtEmail;
        private Label lblDireccion;
        private TextBox txtDireccion;
        private Label lblDocumento;
        private TextBox txtDocumento;
        private Label lblTipoOrganizacion;
        private TextBox txtTipoOrganizacion;
        private GroupBox grpAcceso;
        private Label lblUsuario;
        private TextBox txtUsuario;
        private Label lblContrasena;
        private TextBox txtContrasena;
        private Label lblRepetir;
        private TextBox txtRepetir;
        private Button btnGuardar;
        private Button btnCancelar;
    }
}
