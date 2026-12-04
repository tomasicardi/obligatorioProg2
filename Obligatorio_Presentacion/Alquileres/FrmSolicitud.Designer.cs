namespace Obligatorio_Presentacion
{
    partial class FrmSolicitud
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
            lblCliente = new Label();
            cboCliente = new ComboBox();
            lblTipoEvento = new Label();
            cboTipoEvento = new ComboBox();
            lblFecha = new Label();
            dtpFechaEvento = new DateTimePicker();
            lblHorario = new Label();
            dtpHoraInicio = new DateTimePicker();
            lblA = new Label();
            dtpHoraFin = new DateTimePicker();
            lblUbicacion = new Label();
            txtUbicacion = new TextBox();
            lblAsistentes = new Label();
            nudAsistentes = new NumericUpDown();
            grpEquipamiento = new GroupBox();
            lblTipoEquipo = new Label();
            cboTipoEquipo = new ComboBox();
            lblCantidad = new Label();
            nudCantidad = new NumericUpDown();
            btnAgregar = new Button();
            btnQuitar = new Button();
            dgvItems = new DataGridView();
            btnVerificar = new Button();
            btnGuardar = new Button();
            btnCancelar = new Button();
            ((System.ComponentModel.ISupportInitialize)nudAsistentes).BeginInit();
            grpEquipamiento.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)nudCantidad).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dgvItems).BeginInit();
            SuspendLayout();
            // 
            // lblCliente
            // 
            lblCliente.AutoSize = true;
            lblCliente.Location = new Point(20, 20);
            lblCliente.Name = "lblCliente";
            lblCliente.Size = new Size(54, 15);
            lblCliente.TabIndex = 0;
            lblCliente.Text = "Cliente:";
            // 
            // cboCliente
            // 
            cboCliente.DropDownStyle = ComboBoxStyle.DropDownList;
            cboCliente.Location = new Point(150, 17);
            cboCliente.Name = "cboCliente";
            cboCliente.Size = new Size(300, 23);
            cboCliente.TabIndex = 1;
            // 
            // lblTipoEvento
            // 
            lblTipoEvento.AutoSize = true;
            lblTipoEvento.Location = new Point(20, 55);
            lblTipoEvento.Name = "lblTipoEvento";
            lblTipoEvento.Size = new Size(98, 15);
            lblTipoEvento.TabIndex = 2;
            lblTipoEvento.Text = "Tipo de evento:";
            // 
            // cboTipoEvento
            // 
            cboTipoEvento.DropDownStyle = ComboBoxStyle.DropDownList;
            cboTipoEvento.Location = new Point(150, 52);
            cboTipoEvento.Name = "cboTipoEvento";
            cboTipoEvento.Size = new Size(300, 23);
            cboTipoEvento.TabIndex = 3;
            // 
            // lblFecha
            // 
            lblFecha.AutoSize = true;
            lblFecha.Location = new Point(20, 90);
            lblFecha.Name = "lblFecha";
            lblFecha.Size = new Size(111, 15);
            lblFecha.TabIndex = 4;
            lblFecha.Text = "Fecha del evento:";
            // 
            // dtpFechaEvento
            // 
            dtpFechaEvento.Format = DateTimePickerFormat.Short;
            dtpFechaEvento.Location = new Point(150, 87);
            dtpFechaEvento.Name = "dtpFechaEvento";
            dtpFechaEvento.Size = new Size(150, 23);
            dtpFechaEvento.TabIndex = 5;
            // 
            // lblHorario
            // 
            lblHorario.AutoSize = true;
            lblHorario.Location = new Point(20, 125);
            lblHorario.Name = "lblHorario";
            lblHorario.Size = new Size(54, 15);
            lblHorario.TabIndex = 6;
            lblHorario.Text = "Horario:";
            // 
            // dtpHoraInicio
            // 
            dtpHoraInicio.Format = DateTimePickerFormat.Time;
            dtpHoraInicio.Location = new Point(150, 122);
            dtpHoraInicio.Name = "dtpHoraInicio";
            dtpHoraInicio.ShowUpDown = true;
            dtpHoraInicio.Size = new Size(100, 23);
            dtpHoraInicio.TabIndex = 7;
            // 
            // lblA
            // 
            lblA.AutoSize = true;
            lblA.Location = new Point(258, 125);
            lblA.Name = "lblA";
            lblA.Size = new Size(20, 15);
            lblA.TabIndex = 8;
            lblA.Text = "a";
            // 
            // dtpHoraFin
            // 
            dtpHoraFin.Format = DateTimePickerFormat.Time;
            dtpHoraFin.Location = new Point(275, 122);
            dtpHoraFin.Name = "dtpHoraFin";
            dtpHoraFin.ShowUpDown = true;
            dtpHoraFin.Size = new Size(100, 23);
            dtpHoraFin.TabIndex = 9;
            // 
            // lblUbicacion
            // 
            lblUbicacion.AutoSize = true;
            lblUbicacion.Location = new Point(20, 160);
            lblUbicacion.Name = "lblUbicacion";
            lblUbicacion.Size = new Size(67, 15);
            lblUbicacion.TabIndex = 10;
            lblUbicacion.Text = "Ubicación:";
            // 
            // txtUbicacion
            // 
            txtUbicacion.Location = new Point(150, 157);
            txtUbicacion.MaxLength = 60;
            txtUbicacion.Name = "txtUbicacion";
            txtUbicacion.Size = new Size(550, 23);
            txtUbicacion.TabIndex = 11;
            // 
            // lblAsistentes
            // 
            lblAsistentes.AutoSize = true;
            lblAsistentes.Location = new Point(20, 195);
            lblAsistentes.Name = "lblAsistentes";
            lblAsistentes.Size = new Size(136, 15);
            lblAsistentes.TabIndex = 12;
            lblAsistentes.Text = "Asistentes estimados:";
            // 
            // nudAsistentes
            // 
            nudAsistentes.Location = new Point(150, 192);
            nudAsistentes.Maximum = new decimal(new int[] { 100000, 0, 0, 0 });
            nudAsistentes.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            nudAsistentes.Name = "nudAsistentes";
            nudAsistentes.Size = new Size(100, 23);
            nudAsistentes.TabIndex = 13;
            nudAsistentes.Value = new decimal(new int[] { 1, 0, 0, 0 });
            // 
            // grpEquipamiento
            // 
            grpEquipamiento.Controls.Add(lblTipoEquipo);
            grpEquipamiento.Controls.Add(cboTipoEquipo);
            grpEquipamiento.Controls.Add(lblCantidad);
            grpEquipamiento.Controls.Add(nudCantidad);
            grpEquipamiento.Controls.Add(btnAgregar);
            grpEquipamiento.Controls.Add(btnQuitar);
            grpEquipamiento.Controls.Add(dgvItems);
            grpEquipamiento.Location = new Point(20, 230);
            grpEquipamiento.Name = "grpEquipamiento";
            grpEquipamiento.Size = new Size(680, 260);
            grpEquipamiento.TabIndex = 14;
            grpEquipamiento.TabStop = false;
            grpEquipamiento.Text = "Equipamiento solicitado";
            // 
            // lblTipoEquipo
            // 
            lblTipoEquipo.AutoSize = true;
            lblTipoEquipo.Location = new Point(15, 28);
            lblTipoEquipo.Name = "lblTipoEquipo";
            lblTipoEquipo.Size = new Size(35, 15);
            lblTipoEquipo.TabIndex = 0;
            lblTipoEquipo.Text = "Tipo:";
            // 
            // cboTipoEquipo
            // 
            cboTipoEquipo.DropDownStyle = ComboBoxStyle.DropDownList;
            cboTipoEquipo.Location = new Point(60, 25);
            cboTipoEquipo.Name = "cboTipoEquipo";
            cboTipoEquipo.Size = new Size(250, 23);
            cboTipoEquipo.TabIndex = 1;
            // 
            // lblCantidad
            // 
            lblCantidad.AutoSize = true;
            lblCantidad.Location = new Point(325, 28);
            lblCantidad.Name = "lblCantidad";
            lblCantidad.Size = new Size(60, 15);
            lblCantidad.TabIndex = 2;
            lblCantidad.Text = "Cantidad:";
            // 
            // nudCantidad
            // 
            nudCantidad.Location = new Point(390, 25);
            nudCantidad.Maximum = new decimal(new int[] { 10000, 0, 0, 0 });
            nudCantidad.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            nudCantidad.Name = "nudCantidad";
            nudCantidad.Size = new Size(80, 23);
            nudCantidad.TabIndex = 3;
            nudCantidad.Value = new decimal(new int[] { 1, 0, 0, 0 });
            // 
            // btnAgregar
            // 
            btnAgregar.Location = new Point(485, 24);
            btnAgregar.Name = "btnAgregar";
            btnAgregar.Size = new Size(90, 25);
            btnAgregar.TabIndex = 4;
            btnAgregar.Text = "Agregar";
            btnAgregar.UseVisualStyleBackColor = true;
            btnAgregar.Click += BtnAgregar_Click;
            // 
            // btnQuitar
            // 
            btnQuitar.Location = new Point(580, 24);
            btnQuitar.Name = "btnQuitar";
            btnQuitar.Size = new Size(85, 25);
            btnQuitar.TabIndex = 5;
            btnQuitar.Text = "Quitar";
            btnQuitar.UseVisualStyleBackColor = true;
            btnQuitar.Click += BtnQuitar_Click;
            // 
            // dgvItems
            // 
            dgvItems.AllowUserToAddRows = false;
            dgvItems.AllowUserToDeleteRows = false;
            dgvItems.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvItems.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvItems.Location = new Point(15, 60);
            dgvItems.MultiSelect = false;
            dgvItems.Name = "dgvItems";
            dgvItems.ReadOnly = true;
            dgvItems.RowHeadersVisible = false;
            dgvItems.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvItems.Size = new Size(650, 185);
            dgvItems.TabIndex = 6;
            // 
            // btnVerificar
            // 
            btnVerificar.Location = new Point(20, 505);
            btnVerificar.Name = "btnVerificar";
            btnVerificar.Size = new Size(200, 30);
            btnVerificar.TabIndex = 15;
            btnVerificar.Text = "Verificar disponibilidad";
            btnVerificar.UseVisualStyleBackColor = true;
            btnVerificar.Click += BtnVerificar_Click;
            // 
            // btnGuardar
            // 
            btnGuardar.Location = new Point(480, 505);
            btnGuardar.Name = "btnGuardar";
            btnGuardar.Size = new Size(105, 30);
            btnGuardar.TabIndex = 16;
            btnGuardar.Text = "Guardar";
            btnGuardar.UseVisualStyleBackColor = true;
            btnGuardar.Click += BtnGuardar_Click;
            // 
            // btnCancelar
            // 
            btnCancelar.Location = new Point(595, 505);
            btnCancelar.Name = "btnCancelar";
            btnCancelar.Size = new Size(105, 30);
            btnCancelar.TabIndex = 17;
            btnCancelar.Text = "Cancelar";
            btnCancelar.UseVisualStyleBackColor = true;
            btnCancelar.Click += BtnCancelar_Click;
            // 
            // FrmSolicitud
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            CancelButton = btnCancelar;
            ClientSize = new Size(720, 550);
            Controls.Add(btnCancelar);
            Controls.Add(btnGuardar);
            Controls.Add(btnVerificar);
            Controls.Add(grpEquipamiento);
            Controls.Add(nudAsistentes);
            Controls.Add(lblAsistentes);
            Controls.Add(txtUbicacion);
            Controls.Add(lblUbicacion);
            Controls.Add(dtpHoraFin);
            Controls.Add(lblA);
            Controls.Add(dtpHoraInicio);
            Controls.Add(lblHorario);
            Controls.Add(dtpFechaEvento);
            Controls.Add(lblFecha);
            Controls.Add(cboTipoEvento);
            Controls.Add(lblTipoEvento);
            Controls.Add(cboCliente);
            Controls.Add(lblCliente);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "FrmSolicitud";
            StartPosition = FormStartPosition.CenterParent;
            Text = "Solicitud de alquiler";
            ((System.ComponentModel.ISupportInitialize)nudAsistentes).EndInit();
            grpEquipamiento.ResumeLayout(false);
            grpEquipamiento.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)nudCantidad).EndInit();
            ((System.ComponentModel.ISupportInitialize)dgvItems).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblCliente;
        private ComboBox cboCliente;
        private Label lblTipoEvento;
        private ComboBox cboTipoEvento;
        private Label lblFecha;
        private DateTimePicker dtpFechaEvento;
        private Label lblHorario;
        private DateTimePicker dtpHoraInicio;
        private Label lblA;
        private DateTimePicker dtpHoraFin;
        private Label lblUbicacion;
        private TextBox txtUbicacion;
        private Label lblAsistentes;
        private NumericUpDown nudAsistentes;
        private GroupBox grpEquipamiento;
        private Label lblTipoEquipo;
        private ComboBox cboTipoEquipo;
        private Label lblCantidad;
        private NumericUpDown nudCantidad;
        private Button btnAgregar;
        private Button btnQuitar;
        private DataGridView dgvItems;
        private Button btnVerificar;
        private Button btnGuardar;
        private Button btnCancelar;
    }
}
