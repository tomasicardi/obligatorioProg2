namespace Obligatorio_Presentacion
{
    partial class FrmMantenimientos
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
            chkSoloAbiertos = new CheckBox();
            dgvMantenimientos = new DataGridView();
            grpNuevo = new GroupBox();
            lblUnidad = new Label();
            cboUnidad = new ComboBox();
            lblTipo = new Label();
            cboTipo = new ComboBox();
            lblFecha = new Label();
            dtpFecha = new DateTimePicker();
            lblMotivo = new Label();
            txtMotivo = new TextBox();
            btnRegistrar = new Button();
            grpFinalizar = new GroupBox();
            lblFin = new Label();
            dtpFin = new DateTimePicker();
            lblCosto = new Label();
            nudCosto = new NumericUpDown();
            lblTrabajo = new Label();
            txtTrabajo = new TextBox();
            lblResultado = new Label();
            txtResultado = new TextBox();
            chkOperativa = new CheckBox();
            btnFinalizar = new Button();
            ((System.ComponentModel.ISupportInitialize)dgvMantenimientos).BeginInit();
            grpNuevo.SuspendLayout();
            grpFinalizar.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)nudCosto).BeginInit();
            SuspendLayout();
            // 
            // chkSoloAbiertos
            // 
            chkSoloAbiertos.AutoSize = true;
            chkSoloAbiertos.Location = new Point(12, 12);
            chkSoloAbiertos.Name = "chkSoloAbiertos";
            chkSoloAbiertos.Size = new Size(258, 19);
            chkSoloAbiertos.TabIndex = 0;
            chkSoloAbiertos.Text = "Ver solo los mantenimientos abiertos";
            chkSoloAbiertos.CheckedChanged += ChkSoloAbiertos_CheckedChanged;
            // 
            // dgvMantenimientos
            // 
            dgvMantenimientos.AllowUserToAddRows = false;
            dgvMantenimientos.AllowUserToDeleteRows = false;
            dgvMantenimientos.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            dgvMantenimientos.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvMantenimientos.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvMantenimientos.Location = new Point(12, 40);
            dgvMantenimientos.MultiSelect = false;
            dgvMantenimientos.Name = "dgvMantenimientos";
            dgvMantenimientos.ReadOnly = true;
            dgvMantenimientos.RowHeadersVisible = false;
            dgvMantenimientos.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvMantenimientos.Size = new Size(620, 548);
            dgvMantenimientos.TabIndex = 1;
            // 
            // grpNuevo
            // 
            grpNuevo.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            grpNuevo.Controls.Add(lblUnidad);
            grpNuevo.Controls.Add(cboUnidad);
            grpNuevo.Controls.Add(lblTipo);
            grpNuevo.Controls.Add(cboTipo);
            grpNuevo.Controls.Add(lblFecha);
            grpNuevo.Controls.Add(dtpFecha);
            grpNuevo.Controls.Add(lblMotivo);
            grpNuevo.Controls.Add(txtMotivo);
            grpNuevo.Controls.Add(btnRegistrar);
            grpNuevo.Location = new Point(645, 12);
            grpNuevo.Name = "grpNuevo";
            grpNuevo.Size = new Size(343, 225);
            grpNuevo.TabIndex = 2;
            grpNuevo.TabStop = false;
            grpNuevo.Text = "Registrar mantenimiento";
            // 
            // lblUnidad
            // 
            lblUnidad.AutoSize = true;
            lblUnidad.Location = new Point(15, 25);
            lblUnidad.Name = "lblUnidad";
            lblUnidad.Size = new Size(48, 15);
            lblUnidad.TabIndex = 0;
            lblUnidad.Text = "Unidad:";
            // 
            // cboUnidad
            // 
            cboUnidad.DropDownStyle = ComboBoxStyle.DropDownList;
            cboUnidad.Location = new Point(15, 43);
            cboUnidad.Name = "cboUnidad";
            cboUnidad.Size = new Size(313, 23);
            cboUnidad.TabIndex = 1;
            // 
            // lblTipo
            // 
            lblTipo.AutoSize = true;
            lblTipo.Location = new Point(15, 73);
            lblTipo.Name = "lblTipo";
            lblTipo.Size = new Size(35, 15);
            lblTipo.TabIndex = 2;
            lblTipo.Text = "Tipo:";
            // 
            // cboTipo
            // 
            cboTipo.DropDownStyle = ComboBoxStyle.DropDownList;
            cboTipo.Location = new Point(15, 91);
            cboTipo.Name = "cboTipo";
            cboTipo.Size = new Size(150, 23);
            cboTipo.TabIndex = 3;
            // 
            // lblFecha
            // 
            lblFecha.AutoSize = true;
            lblFecha.Location = new Point(175, 73);
            lblFecha.Name = "lblFecha";
            lblFecha.Size = new Size(41, 15);
            lblFecha.TabIndex = 4;
            lblFecha.Text = "Fecha:";
            // 
            // dtpFecha
            // 
            dtpFecha.Format = DateTimePickerFormat.Short;
            dtpFecha.Location = new Point(175, 91);
            dtpFecha.Name = "dtpFecha";
            dtpFecha.Size = new Size(153, 23);
            dtpFecha.TabIndex = 5;
            // 
            // lblMotivo
            // 
            lblMotivo.AutoSize = true;
            lblMotivo.Location = new Point(15, 121);
            lblMotivo.Name = "lblMotivo";
            lblMotivo.Size = new Size(48, 15);
            lblMotivo.TabIndex = 6;
            lblMotivo.Text = "Motivo:";
            // 
            // txtMotivo
            // 
            txtMotivo.Location = new Point(15, 139);
            txtMotivo.MaxLength = 100;
            txtMotivo.Name = "txtMotivo";
            txtMotivo.Size = new Size(313, 23);
            txtMotivo.TabIndex = 7;
            // 
            // btnRegistrar
            // 
            btnRegistrar.Location = new Point(15, 178);
            btnRegistrar.Name = "btnRegistrar";
            btnRegistrar.Size = new Size(313, 30);
            btnRegistrar.TabIndex = 8;
            btnRegistrar.Text = "Registrar (la unidad pasa a En mantenimiento)";
            btnRegistrar.UseVisualStyleBackColor = true;
            btnRegistrar.Click += BtnRegistrar_Click;
            // 
            // grpFinalizar
            // 
            grpFinalizar.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            grpFinalizar.Controls.Add(lblFin);
            grpFinalizar.Controls.Add(dtpFin);
            grpFinalizar.Controls.Add(lblCosto);
            grpFinalizar.Controls.Add(nudCosto);
            grpFinalizar.Controls.Add(lblTrabajo);
            grpFinalizar.Controls.Add(txtTrabajo);
            grpFinalizar.Controls.Add(lblResultado);
            grpFinalizar.Controls.Add(txtResultado);
            grpFinalizar.Controls.Add(chkOperativa);
            grpFinalizar.Controls.Add(btnFinalizar);
            grpFinalizar.Location = new Point(645, 247);
            grpFinalizar.Name = "grpFinalizar";
            grpFinalizar.Size = new Size(343, 290);
            grpFinalizar.TabIndex = 3;
            grpFinalizar.TabStop = false;
            grpFinalizar.Text = "Finalizar el mantenimiento seleccionado";
            // 
            // lblFin
            // 
            lblFin.AutoSize = true;
            lblFin.Location = new Point(15, 25);
            lblFin.Name = "lblFin";
            lblFin.Size = new Size(85, 15);
            lblFin.TabIndex = 0;
            lblFin.Text = "Fecha de fin:";
            // 
            // dtpFin
            // 
            dtpFin.Format = DateTimePickerFormat.Short;
            dtpFin.Location = new Point(15, 43);
            dtpFin.Name = "dtpFin";
            dtpFin.Size = new Size(150, 23);
            dtpFin.TabIndex = 1;
            // 
            // lblCosto
            // 
            lblCosto.AutoSize = true;
            lblCosto.Location = new Point(175, 25);
            lblCosto.Name = "lblCosto";
            lblCosto.Size = new Size(67, 15);
            lblCosto.TabIndex = 2;
            lblCosto.Text = "Costo ($):";
            // 
            // nudCosto
            // 
            nudCosto.DecimalPlaces = 2;
            nudCosto.Location = new Point(175, 43);
            nudCosto.Maximum = new decimal(new int[] { 10000000, 0, 0, 0 });
            nudCosto.Minimum = new decimal(new int[] { 0, 0, 0, 0 });
            nudCosto.Name = "nudCosto";
            nudCosto.Size = new Size(153, 23);
            nudCosto.TabIndex = 3;
            nudCosto.ThousandsSeparator = true;
            // 
            // lblTrabajo
            // 
            lblTrabajo.AutoSize = true;
            lblTrabajo.Location = new Point(15, 73);
            lblTrabajo.Name = "lblTrabajo";
            lblTrabajo.Size = new Size(117, 15);
            lblTrabajo.TabIndex = 4;
            lblTrabajo.Text = "Trabajo realizado:";
            // 
            // txtTrabajo
            // 
            txtTrabajo.Location = new Point(15, 91);
            txtTrabajo.MaxLength = 200;
            txtTrabajo.Multiline = true;
            txtTrabajo.Name = "txtTrabajo";
            txtTrabajo.Size = new Size(313, 60);
            txtTrabajo.TabIndex = 5;
            // 
            // lblResultado
            // 
            lblResultado.AutoSize = true;
            lblResultado.Location = new Point(15, 160);
            lblResultado.Name = "lblResultado";
            lblResultado.Size = new Size(67, 15);
            lblResultado.TabIndex = 6;
            lblResultado.Text = "Resultado:";
            // 
            // txtResultado
            // 
            txtResultado.Location = new Point(15, 178);
            txtResultado.MaxLength = 100;
            txtResultado.Name = "txtResultado";
            txtResultado.Size = new Size(313, 23);
            txtResultado.TabIndex = 7;
            // 
            // chkOperativa
            // 
            chkOperativa.AutoSize = true;
            chkOperativa.CheckState = CheckState.Checked;
            chkOperativa.Checked = true;
            chkOperativa.Location = new Point(15, 212);
            chkOperativa.Name = "chkOperativa";
            chkOperativa.Size = new Size(329, 19);
            chkOperativa.TabIndex = 8;
            chkOperativa.Text = "La unidad quedó operativa (vuelve a Disponible)";
            // 
            // btnFinalizar
            // 
            btnFinalizar.Location = new Point(15, 243);
            btnFinalizar.Name = "btnFinalizar";
            btnFinalizar.Size = new Size(313, 30);
            btnFinalizar.TabIndex = 9;
            btnFinalizar.Text = "Finalizar mantenimiento";
            btnFinalizar.UseVisualStyleBackColor = true;
            btnFinalizar.Click += BtnFinalizar_Click;
            // 
            // FrmMantenimientos
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1000, 600);
            Controls.Add(grpFinalizar);
            Controls.Add(grpNuevo);
            Controls.Add(dgvMantenimientos);
            Controls.Add(chkSoloAbiertos);
            Name = "FrmMantenimientos";
            StartPosition = FormStartPosition.CenterParent;
            Text = "Mantenimientos";
            ((System.ComponentModel.ISupportInitialize)dgvMantenimientos).EndInit();
            grpNuevo.ResumeLayout(false);
            grpNuevo.PerformLayout();
            grpFinalizar.ResumeLayout(false);
            grpFinalizar.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)nudCosto).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private CheckBox chkSoloAbiertos;
        private DataGridView dgvMantenimientos;
        private GroupBox grpNuevo;
        private Label lblUnidad;
        private ComboBox cboUnidad;
        private Label lblTipo;
        private ComboBox cboTipo;
        private Label lblFecha;
        private DateTimePicker dtpFecha;
        private Label lblMotivo;
        private TextBox txtMotivo;
        private Button btnRegistrar;
        private GroupBox grpFinalizar;
        private Label lblFin;
        private DateTimePicker dtpFin;
        private Label lblCosto;
        private NumericUpDown nudCosto;
        private Label lblTrabajo;
        private TextBox txtTrabajo;
        private Label lblResultado;
        private TextBox txtResultado;
        private CheckBox chkOperativa;
        private Button btnFinalizar;
    }
}
