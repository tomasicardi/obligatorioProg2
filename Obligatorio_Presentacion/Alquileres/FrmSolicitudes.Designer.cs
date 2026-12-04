namespace Obligatorio_Presentacion
{
    partial class FrmSolicitudes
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
            lblEstado = new Label();
            cboEstado = new ComboBox();
            lblCliente = new Label();
            cboCliente = new ComboBox();
            btnBuscar = new Button();
            dgvSolicitudes = new DataGridView();
            btnNueva = new Button();
            btnModificar = new Button();
            btnAceptar = new Button();
            btnRechazar = new Button();
            btnCancelarSolicitud = new Button();
            ((System.ComponentModel.ISupportInitialize)dgvSolicitudes).BeginInit();
            SuspendLayout();
            // 
            // lblEstado
            // 
            lblEstado.AutoSize = true;
            lblEstado.Location = new Point(12, 15);
            lblEstado.Name = "lblEstado";
            lblEstado.Size = new Size(48, 15);
            lblEstado.TabIndex = 0;
            lblEstado.Text = "Estado:";
            // 
            // cboEstado
            // 
            cboEstado.DropDownStyle = ComboBoxStyle.DropDownList;
            cboEstado.Location = new Point(65, 12);
            cboEstado.Name = "cboEstado";
            cboEstado.Size = new Size(150, 23);
            cboEstado.TabIndex = 1;
            // 
            // lblCliente
            // 
            lblCliente.AutoSize = true;
            lblCliente.Location = new Point(230, 15);
            lblCliente.Name = "lblCliente";
            lblCliente.Size = new Size(54, 15);
            lblCliente.TabIndex = 2;
            lblCliente.Text = "Cliente:";
            // 
            // cboCliente
            // 
            cboCliente.DropDownStyle = ComboBoxStyle.DropDownList;
            cboCliente.Location = new Point(285, 12);
            cboCliente.Name = "cboCliente";
            cboCliente.Size = new Size(220, 23);
            cboCliente.TabIndex = 3;
            // 
            // btnBuscar
            // 
            btnBuscar.Location = new Point(515, 11);
            btnBuscar.Name = "btnBuscar";
            btnBuscar.Size = new Size(90, 25);
            btnBuscar.TabIndex = 4;
            btnBuscar.Text = "Buscar";
            btnBuscar.UseVisualStyleBackColor = true;
            btnBuscar.Click += BtnBuscar_Click;
            // 
            // dgvSolicitudes
            // 
            dgvSolicitudes.AllowUserToAddRows = false;
            dgvSolicitudes.AllowUserToDeleteRows = false;
            dgvSolicitudes.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            dgvSolicitudes.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvSolicitudes.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvSolicitudes.Location = new Point(12, 45);
            dgvSolicitudes.MultiSelect = false;
            dgvSolicitudes.Name = "dgvSolicitudes";
            dgvSolicitudes.ReadOnly = true;
            dgvSolicitudes.RowHeadersVisible = false;
            dgvSolicitudes.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvSolicitudes.Size = new Size(976, 450);
            dgvSolicitudes.TabIndex = 5;
            dgvSolicitudes.CellDoubleClick += DgvSolicitudes_CellDoubleClick;
            // 
            // btnNueva
            // 
            btnNueva.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            btnNueva.Location = new Point(12, 507);
            btnNueva.Name = "btnNueva";
            btnNueva.Size = new Size(120, 30);
            btnNueva.TabIndex = 6;
            btnNueva.Text = "Nueva";
            btnNueva.UseVisualStyleBackColor = true;
            btnNueva.Click += BtnNueva_Click;
            // 
            // btnModificar
            // 
            btnModificar.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            btnModificar.Location = new Point(138, 507);
            btnModificar.Name = "btnModificar";
            btnModificar.Size = new Size(120, 30);
            btnModificar.TabIndex = 7;
            btnModificar.Text = "Ver / Modificar";
            btnModificar.UseVisualStyleBackColor = true;
            btnModificar.Click += BtnModificar_Click;
            // 
            // btnAceptar
            // 
            btnAceptar.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            btnAceptar.Location = new Point(264, 507);
            btnAceptar.Name = "btnAceptar";
            btnAceptar.Size = new Size(120, 30);
            btnAceptar.TabIndex = 8;
            btnAceptar.Text = "Aceptar...";
            btnAceptar.UseVisualStyleBackColor = true;
            btnAceptar.Click += BtnAceptar_Click;
            // 
            // btnRechazar
            // 
            btnRechazar.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            btnRechazar.Location = new Point(390, 507);
            btnRechazar.Name = "btnRechazar";
            btnRechazar.Size = new Size(120, 30);
            btnRechazar.TabIndex = 9;
            btnRechazar.Text = "Rechazar";
            btnRechazar.UseVisualStyleBackColor = true;
            btnRechazar.Click += BtnRechazar_Click;
            // 
            // btnCancelarSolicitud
            // 
            btnCancelarSolicitud.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            btnCancelarSolicitud.Location = new Point(516, 507);
            btnCancelarSolicitud.Name = "btnCancelarSolicitud";
            btnCancelarSolicitud.Size = new Size(130, 30);
            btnCancelarSolicitud.TabIndex = 10;
            btnCancelarSolicitud.Text = "Cancelar solicitud";
            btnCancelarSolicitud.UseVisualStyleBackColor = true;
            btnCancelarSolicitud.Click += BtnCancelarSolicitud_Click;
            // 
            // FrmSolicitudes
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1000, 560);
            Controls.Add(btnCancelarSolicitud);
            Controls.Add(btnRechazar);
            Controls.Add(btnAceptar);
            Controls.Add(btnModificar);
            Controls.Add(btnNueva);
            Controls.Add(dgvSolicitudes);
            Controls.Add(btnBuscar);
            Controls.Add(cboCliente);
            Controls.Add(lblCliente);
            Controls.Add(cboEstado);
            Controls.Add(lblEstado);
            Name = "FrmSolicitudes";
            StartPosition = FormStartPosition.CenterParent;
            Text = "Solicitudes de alquiler";
            ((System.ComponentModel.ISupportInitialize)dgvSolicitudes).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblEstado;
        private ComboBox cboEstado;
        private Label lblCliente;
        private ComboBox cboCliente;
        private Button btnBuscar;
        private DataGridView dgvSolicitudes;
        private Button btnNueva;
        private Button btnModificar;
        private Button btnAceptar;
        private Button btnRechazar;
        private Button btnCancelarSolicitud;
    }
}
