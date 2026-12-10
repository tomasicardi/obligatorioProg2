namespace Obligatorio_Presentacion
{
    partial class FrmDevolucion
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
            lblFecha = new Label();
            dtpFecha = new DateTimePicker();
            lblModalidad = new Label();
            cboModalidad = new ComboBox();
            lblObservaciones = new Label();
            txtObservaciones = new TextBox();
            grpIncidencia = new GroupBox();
            lblEquipo = new Label();
            cboEquipo = new ComboBox();
            lblTipoIncidencia = new Label();
            cboTipoIncidencia = new ComboBox();
            lblCantidad = new Label();
            nudCantidad = new NumericUpDown();
            lblDescripcion = new Label();
            txtDescripcion = new TextBox();
            lblCargo = new Label();
            nudCargo = new NumericUpDown();
            lblConcepto = new Label();
            txtConcepto = new TextBox();
            btnAgregar = new Button();
            lblAyudaCargo = new Label();
            dgvIncidencias = new DataGridView();
            btnQuitar = new Button();
            btnRegistrar = new Button();
            btnCancelar = new Button();
            grpIncidencia.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)nudCantidad).BeginInit();
            ((System.ComponentModel.ISupportInitialize)nudCargo).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dgvIncidencias).BeginInit();
            SuspendLayout();
            // 
            // lblFecha
            // 
            lblFecha.AutoSize = true;
            lblFecha.Location = new Point(20, 20);
            lblFecha.Name = "lblFecha";
            lblFecha.Size = new Size(85, 15);
            lblFecha.TabIndex = 0;
            lblFecha.Text = "Fecha y hora:";
            // 
            // dtpFecha
            // 
            dtpFecha.CustomFormat = "dd/MM/yyyy HH:mm";
            dtpFecha.Format = DateTimePickerFormat.Custom;
            dtpFecha.Location = new Point(140, 17);
            dtpFecha.Name = "dtpFecha";
            dtpFecha.Size = new Size(180, 23);
            dtpFecha.TabIndex = 1;
            // 
            // lblModalidad
            // 
            lblModalidad.AutoSize = true;
            lblModalidad.Location = new Point(340, 20);
            lblModalidad.Name = "lblModalidad";
            lblModalidad.Size = new Size(67, 15);
            lblModalidad.TabIndex = 2;
            lblModalidad.Text = "Modalidad:";
            // 
            // cboModalidad
            // 
            cboModalidad.DropDownStyle = ComboBoxStyle.DropDownList;
            cboModalidad.Location = new Point(430, 17);
            cboModalidad.Name = "cboModalidad";
            cboModalidad.Size = new Size(310, 23);
            cboModalidad.TabIndex = 3;
            // 
            // lblObservaciones
            // 
            lblObservaciones.AutoSize = true;
            lblObservaciones.Location = new Point(20, 55);
            lblObservaciones.Name = "lblObservaciones";
            lblObservaciones.Size = new Size(92, 15);
            lblObservaciones.TabIndex = 4;
            lblObservaciones.Text = "Observaciones:";
            // 
            // txtObservaciones
            // 
            txtObservaciones.Location = new Point(140, 52);
            txtObservaciones.MaxLength = 200;
            txtObservaciones.Name = "txtObservaciones";
            txtObservaciones.Size = new Size(600, 23);
            txtObservaciones.TabIndex = 5;
            // 
            // grpIncidencia
            // 
            grpIncidencia.Controls.Add(lblEquipo);
            grpIncidencia.Controls.Add(cboEquipo);
            grpIncidencia.Controls.Add(lblTipoIncidencia);
            grpIncidencia.Controls.Add(cboTipoIncidencia);
            grpIncidencia.Controls.Add(lblCantidad);
            grpIncidencia.Controls.Add(nudCantidad);
            grpIncidencia.Controls.Add(lblDescripcion);
            grpIncidencia.Controls.Add(txtDescripcion);
            grpIncidencia.Controls.Add(lblCargo);
            grpIncidencia.Controls.Add(nudCargo);
            grpIncidencia.Controls.Add(lblConcepto);
            grpIncidencia.Controls.Add(txtConcepto);
            grpIncidencia.Controls.Add(btnAgregar);
            grpIncidencia.Controls.Add(lblAyudaCargo);
            grpIncidencia.Location = new Point(20, 90);
            grpIncidencia.Name = "grpIncidencia";
            grpIncidencia.Size = new Size(720, 175);
            grpIncidencia.TabIndex = 6;
            grpIncidencia.TabStop = false;
            grpIncidencia.Text = "Agregar incidencia (si todo volvió bien, no agregue ninguna)";
            // 
            // lblEquipo
            // 
            lblEquipo.AutoSize = true;
            lblEquipo.Location = new Point(15, 28);
            lblEquipo.Name = "lblEquipo";
            lblEquipo.Size = new Size(48, 15);
            lblEquipo.TabIndex = 0;
            lblEquipo.Text = "Equipo:";
            // 
            // cboEquipo
            // 
            cboEquipo.DropDownStyle = ComboBoxStyle.DropDownList;
            cboEquipo.Location = new Point(100, 25);
            cboEquipo.Name = "cboEquipo";
            cboEquipo.Size = new Size(300, 23);
            cboEquipo.TabIndex = 1;
            cboEquipo.SelectedIndexChanged += CboEquipo_SelectedIndexChanged;
            // 
            // lblTipoIncidencia
            // 
            lblTipoIncidencia.AutoSize = true;
            lblTipoIncidencia.Location = new Point(415, 28);
            lblTipoIncidencia.Name = "lblTipoIncidencia";
            lblTipoIncidencia.Size = new Size(35, 15);
            lblTipoIncidencia.TabIndex = 2;
            lblTipoIncidencia.Text = "Tipo:";
            // 
            // cboTipoIncidencia
            // 
            cboTipoIncidencia.DropDownStyle = ComboBoxStyle.DropDownList;
            cboTipoIncidencia.Location = new Point(460, 25);
            cboTipoIncidencia.Name = "cboTipoIncidencia";
            cboTipoIncidencia.Size = new Size(245, 23);
            cboTipoIncidencia.TabIndex = 3;
            // 
            // lblCantidad
            // 
            lblCantidad.AutoSize = true;
            lblCantidad.Location = new Point(15, 63);
            lblCantidad.Name = "lblCantidad";
            lblCantidad.Size = new Size(60, 15);
            lblCantidad.TabIndex = 4;
            lblCantidad.Text = "Cantidad:";
            // 
            // nudCantidad
            // 
            nudCantidad.Location = new Point(100, 60);
            nudCantidad.Maximum = new decimal(new int[] { 10000, 0, 0, 0 });
            nudCantidad.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            nudCantidad.Name = "nudCantidad";
            nudCantidad.Size = new Size(80, 23);
            nudCantidad.TabIndex = 5;
            nudCantidad.Value = new decimal(new int[] { 1, 0, 0, 0 });
            // 
            // lblDescripcion
            // 
            lblDescripcion.AutoSize = true;
            lblDescripcion.Location = new Point(195, 63);
            lblDescripcion.Name = "lblDescripcion";
            lblDescripcion.Size = new Size(79, 15);
            lblDescripcion.TabIndex = 6;
            lblDescripcion.Text = "Descripción:";
            // 
            // txtDescripcion
            // 
            txtDescripcion.Location = new Point(280, 60);
            txtDescripcion.MaxLength = 200;
            txtDescripcion.Name = "txtDescripcion";
            txtDescripcion.Size = new Size(425, 23);
            txtDescripcion.TabIndex = 7;
            // 
            // lblCargo
            // 
            lblCargo.AutoSize = true;
            lblCargo.Location = new Point(15, 98);
            lblCargo.Name = "lblCargo";
            lblCargo.Size = new Size(67, 15);
            lblCargo.TabIndex = 8;
            lblCargo.Text = "Cargo ($):";
            // 
            // nudCargo
            // 
            nudCargo.DecimalPlaces = 2;
            nudCargo.Location = new Point(100, 95);
            nudCargo.Maximum = new decimal(new int[] { 10000000, 0, 0, 0 });
            nudCargo.Minimum = new decimal(new int[] { 0, 0, 0, 0 });
            nudCargo.Name = "nudCargo";
            nudCargo.Size = new Size(120, 23);
            nudCargo.TabIndex = 9;
            nudCargo.ThousandsSeparator = true;
            // 
            // lblConcepto
            // 
            lblConcepto.AutoSize = true;
            lblConcepto.Location = new Point(235, 98);
            lblConcepto.Name = "lblConcepto";
            lblConcepto.Size = new Size(60, 15);
            lblConcepto.TabIndex = 10;
            lblConcepto.Text = "Concepto:";
            // 
            // txtConcepto
            // 
            txtConcepto.Location = new Point(305, 95);
            txtConcepto.MaxLength = 100;
            txtConcepto.Name = "txtConcepto";
            txtConcepto.Size = new Size(400, 23);
            txtConcepto.TabIndex = 11;
            // 
            // btnAgregar
            // 
            btnAgregar.Location = new Point(15, 133);
            btnAgregar.Name = "btnAgregar";
            btnAgregar.Size = new Size(150, 30);
            btnAgregar.TabIndex = 12;
            btnAgregar.Text = "Agregar incidencia";
            btnAgregar.UseVisualStyleBackColor = true;
            btnAgregar.Click += BtnAgregar_Click;
            // 
            // lblAyudaCargo
            // 
            lblAyudaCargo.AutoSize = true;
            lblAyudaCargo.Location = new Point(175, 141);
            lblAyudaCargo.Name = "lblAyudaCargo";
            lblAyudaCargo.Size = new Size(337, 15);
            lblAyudaCargo.TabIndex = 13;
            lblAyudaCargo.Text = "Cargo en 0 = la incidencia no genera cargo adicional.";
            // 
            // dgvIncidencias
            // 
            dgvIncidencias.AllowUserToAddRows = false;
            dgvIncidencias.AllowUserToDeleteRows = false;
            dgvIncidencias.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvIncidencias.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvIncidencias.Location = new Point(20, 275);
            dgvIncidencias.MultiSelect = false;
            dgvIncidencias.Name = "dgvIncidencias";
            dgvIncidencias.ReadOnly = true;
            dgvIncidencias.RowHeadersVisible = false;
            dgvIncidencias.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvIncidencias.Size = new Size(720, 220);
            dgvIncidencias.TabIndex = 7;
            // 
            // btnQuitar
            // 
            btnQuitar.Location = new Point(20, 505);
            btnQuitar.Name = "btnQuitar";
            btnQuitar.Size = new Size(150, 30);
            btnQuitar.TabIndex = 8;
            btnQuitar.Text = "Quitar incidencia";
            btnQuitar.UseVisualStyleBackColor = true;
            btnQuitar.Click += BtnQuitar_Click;
            // 
            // btnRegistrar
            // 
            btnRegistrar.Location = new Point(530, 505);
            btnRegistrar.Name = "btnRegistrar";
            btnRegistrar.Size = new Size(100, 30);
            btnRegistrar.TabIndex = 9;
            btnRegistrar.Text = "Registrar";
            btnRegistrar.UseVisualStyleBackColor = true;
            btnRegistrar.Click += BtnRegistrar_Click;
            // 
            // btnCancelar
            // 
            btnCancelar.Location = new Point(640, 505);
            btnCancelar.Name = "btnCancelar";
            btnCancelar.Size = new Size(100, 30);
            btnCancelar.TabIndex = 10;
            btnCancelar.Text = "Cancelar";
            btnCancelar.UseVisualStyleBackColor = true;
            btnCancelar.Click += BtnCancelar_Click;
            // 
            // FrmDevolucion
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            CancelButton = btnCancelar;
            ClientSize = new Size(760, 550);
            Controls.Add(btnCancelar);
            Controls.Add(btnRegistrar);
            Controls.Add(btnQuitar);
            Controls.Add(dgvIncidencias);
            Controls.Add(grpIncidencia);
            Controls.Add(txtObservaciones);
            Controls.Add(lblObservaciones);
            Controls.Add(cboModalidad);
            Controls.Add(lblModalidad);
            Controls.Add(dtpFecha);
            Controls.Add(lblFecha);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "FrmDevolucion";
            StartPosition = FormStartPosition.CenterParent;
            Text = "Registrar devolución";
            grpIncidencia.ResumeLayout(false);
            grpIncidencia.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)nudCantidad).EndInit();
            ((System.ComponentModel.ISupportInitialize)nudCargo).EndInit();
            ((System.ComponentModel.ISupportInitialize)dgvIncidencias).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblFecha;
        private DateTimePicker dtpFecha;
        private Label lblModalidad;
        private ComboBox cboModalidad;
        private Label lblObservaciones;
        private TextBox txtObservaciones;
        private GroupBox grpIncidencia;
        private Label lblEquipo;
        private ComboBox cboEquipo;
        private Label lblTipoIncidencia;
        private ComboBox cboTipoIncidencia;
        private Label lblCantidad;
        private NumericUpDown nudCantidad;
        private Label lblDescripcion;
        private TextBox txtDescripcion;
        private Label lblCargo;
        private NumericUpDown nudCargo;
        private Label lblConcepto;
        private TextBox txtConcepto;
        private Button btnAgregar;
        private Label lblAyudaCargo;
        private DataGridView dgvIncidencias;
        private Button btnQuitar;
        private Button btnRegistrar;
        private Button btnCancelar;
    }
}
